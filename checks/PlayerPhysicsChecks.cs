using Crynxsoft.Core;
using Crynxsoft.Entities;
using Crynxsoft.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

if (args.Contains("--collision-only")) { Environment.ExitCode = CollisionChecks.Run(args); return; }
if (args.Contains("--speedster-only")) { Environment.ExitCode = SpeedsterChecks.Run(args); return; }

var platforms = new[] { new Platform(new Rectangle(0, Tuning.GroundTop, Tuning.WorldWidth, Tuning.GroundHeight)) };
var spawn = new Vector2(Tuning.PlayerSpawnX, Tuning.PlayerSpawnY);
var idle = new KeyboardState();
float step = 1f / Tuning.UpdatesPerSecond;
int passed = 0;
Player Spawn() => new(spawn, platforms);
void Update(Player p, KeyboardState keys) => p.Update(step, keys, platforms, Tuning.WorldWidth, spawn);
void Check(bool condition, string name)
{
    if (!condition) throw new InvalidOperationException("FAIL: " + name);
    Console.WriteLine("PASS: " + name);
    passed++;
}
void Near(float actual, float expected, string name) => Check(MathF.Abs(actual - expected) < 0.02f, name);

var player = Spawn();
for (int i = 0; i < 600; i++) Update(player, idle);
Check(player.IsGrounded && player.Velocity.Y == 0f, "Ground remains stable for 600 updates");
Near(player.Position.Y, Tuning.PlayerSpawnY, "Standing position does not sink");
foreach (Keys key in new[] { Keys.A, Keys.Left, Keys.D, Keys.Right })
{
    player = Spawn();
    Update(player, new KeyboardState(key));
    int direction = key is Keys.A or Keys.Left ? -1 : 1;
    Check((player.Position.X - spawn.X) * direction > 0 && player.Velocity.X * direction > 0,
        key + " begins movement in intended direction");
    Update(player, idle);
    Near(player.Velocity.X, 0, key + " release brakes a small initial velocity to rest");
}
foreach (var keys in new[] { new[] { Keys.A, Keys.D }, new[] { Keys.Left, Keys.Right }, new[] { Keys.A, Keys.Right } })
{
    player = Spawn();
    Update(player, new KeyboardState(keys));
    Near(player.Position.X, spawn.X, "Opposite input cancels: " + string.Join("+", keys));
}
player = Spawn();
for (int i = 0; i < 600; i++) Update(player, new KeyboardState(Keys.A));
Near(player.Position.X, 0, "Left boundary clamps");
for (int i = 0; i < 600; i++) Update(player, new KeyboardState(Keys.Right));
Near(player.Position.X, Tuning.WorldWidth - Tuning.PlayerWidth, "Right boundary clamps");
player = Spawn();
Update(player, new KeyboardState(Keys.Space));
Check(!player.IsGrounded && player.Velocity.Y < 0, "Fresh Space jumps");
Update(player, idle);
float before = player.Velocity.Y;
Update(player, new KeyboardState(Keys.Space));
Near(player.Velocity.Y, before + Tuning.Gravity * step, "Fresh airborne Space does not double jump");
for (int i = 0; i < 300; i++) Update(player, new KeyboardState(Keys.Space));
Check(player.IsGrounded && player.Velocity.Y == 0, "Held Space lands without automatic jumping");
Near(player.Position.Y, spawn.Y, "Landing corrects position");
Update(player, idle);
Update(player, new KeyboardState(Keys.Space));
Check(!player.IsGrounded && player.Velocity.Y < 0, "Release and press permits next grounded jump");
player = new Player(Vector2.Zero, platforms);
player.Update(1f, idle, platforms, Tuning.WorldWidth, spawn);
Check(player.IsGrounded, "Large downward step crosses and lands on ground");
Near(player.Position.Y, spawn.Y, "Swept landing prevents tunnelling");
var deepPlatforms = new[] { new Platform(new Rectangle(0, 100000, Tuning.WorldWidth, 80)) };
player = new Player(Vector2.Zero, deepPlatforms);
for (int i = 0; i < 40; i++) player.Update(step, idle, deepPlatforms, Tuning.WorldWidth, spawn);
Near(player.Velocity.Y, Tuning.MaxFallSpeed, "Fall velocity is capped");
var slow = Spawn();
var fast = Spawn();
for (int i = 0; i < 30; i++) slow.Update(1f / 30f, new KeyboardState(Keys.D), platforms, Tuning.WorldWidth, spawn);
for (int i = 0; i < 120; i++) fast.Update(1f / 120f, new KeyboardState(Keys.D), platforms, Tuning.WorldWidth, spawn);
Near(slow.Position.X, fast.Position.X, "Acceleration distance is consistent across update rates");
Console.WriteLine($"All {passed} player regression checks passed.");
int collisionResult = CollisionChecks.Run(args);
int movementResult = SpeedsterChecks.Run(args);
Environment.ExitCode = collisionResult == 0 && movementResult == 0 ? 0 : 1;
