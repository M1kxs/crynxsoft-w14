using Crynxsoft.Core;
using Crynxsoft.Entities;
using Crynxsoft.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

if (args.Contains("--collision-only"))
{
    Environment.ExitCode = CollisionChecks.Run(args);
    return;
}

var ground = new Platform(new Rectangle(0, Tuning.GroundTop, Tuning.WindowWidth, Tuning.GroundHeight));
var platforms = new[] { ground };
var spawn = new Vector2(Tuning.PlayerSpawnX, Tuning.PlayerSpawnY);
var idle = new KeyboardState();
float step = 1f / Tuning.UpdatesPerSecond;
int passed = 0;

Player Spawn() => new(spawn, platforms);
void Check(bool condition, string name)
{
    if (!condition) throw new InvalidOperationException("FAIL: " + name);
    Console.WriteLine("PASS: " + name);
    passed++;
}
void Near(float actual, float expected, string name) => Check(MathF.Abs(actual - expected) < 0.02f, name);

var player = Spawn();
for (int i = 0; i < 600; i++) player.Update(step, idle, platforms, Tuning.WorldWidth, spawn);
Check(player.IsGrounded && player.Velocity.Y == 0f, "Ground remains stable for 600 updates");
Near(player.Position.Y, Tuning.PlayerSpawnY, "Standing position does not sink");

foreach (Keys key in new[] { Keys.A, Keys.Left, Keys.D, Keys.Right })
{
    player = Spawn();
    player.Update(step, new KeyboardState(key), platforms, Tuning.WorldWidth, spawn);
    int direction = key is Keys.A or Keys.Left ? -1 : 1;
    Near(player.Position.X, Tuning.PlayerSpawnX + direction * Tuning.PlayerMoveSpeed * step, key + " moves");
    float stoppedX = player.Position.X;
    player.Update(step, idle, platforms, Tuning.WorldWidth, spawn);
    Near(player.Position.X, stoppedX, key + " release stops movement");
}

foreach (var keys in new[] { new[] { Keys.A, Keys.D }, new[] { Keys.Left, Keys.Right }, new[] { Keys.A, Keys.Right } })
{
    player = Spawn();
    player.Update(step, new KeyboardState(keys), platforms, Tuning.WorldWidth, spawn);
    Near(player.Position.X, Tuning.PlayerSpawnX, "Opposite input cancels: " + string.Join("+", keys));
}

player = Spawn();
for (int i = 0; i < 600; i++) player.Update(step, new KeyboardState(Keys.A), platforms, Tuning.WorldWidth, spawn);
Near(player.Position.X, 0f, "Left boundary clamps");
for (int i = 0; i < 600; i++) player.Update(step, new KeyboardState(Keys.Right), platforms, Tuning.WorldWidth, spawn);
Near(player.Position.X, Tuning.WindowWidth - Tuning.PlayerWidth, "Right boundary clamps");

player = Spawn();
player.Update(step, new KeyboardState(Keys.Space), platforms, Tuning.WorldWidth, spawn);
Check(!player.IsGrounded && player.Velocity.Y < 0f, "Fresh Space jumps");
player.Update(step, idle, platforms, Tuning.WorldWidth, spawn);
float before = player.Velocity.Y;
player.Update(step, new KeyboardState(Keys.Space), platforms, Tuning.WorldWidth, spawn);
Near(player.Velocity.Y, before + Tuning.Gravity * step, "Fresh airborne Space does not double jump");
for (int i = 0; i < 300; i++) player.Update(step, new KeyboardState(Keys.Space), platforms, Tuning.WorldWidth, spawn);
Check(player.IsGrounded && player.Velocity.Y == 0f, "Held Space lands without automatic jumping");
Near(player.Position.Y, Tuning.PlayerSpawnY, "Landing corrects position");
player.Update(step, idle, platforms, Tuning.WorldWidth, spawn);
player.Update(step, new KeyboardState(Keys.Space), platforms, Tuning.WorldWidth, spawn);
Check(!player.IsGrounded && player.Velocity.Y < 0f, "Release and press permits next grounded jump");

player = new Player(Vector2.Zero, platforms);
player.Update(1f, idle, platforms, Tuning.WorldWidth, spawn);
Check(player.IsGrounded, "Large downward step crosses and lands on ground");
Near(player.Position.Y, Tuning.PlayerSpawnY, "Swept landing prevents tunnelling");
var deepGround = new Platform(new Rectangle(0, 100000, Tuning.WindowWidth, Tuning.GroundHeight));
var deepPlatforms = new[] { deepGround };
player = new Player(Vector2.Zero, deepPlatforms);
for (int i = 0; i < 40; i++) player.Update(step, idle, deepPlatforms, Tuning.WorldWidth, spawn);
Near(player.Velocity.Y, Tuning.MaxFallSpeed, "Fall velocity is capped");

var slow = Spawn();
var fast = Spawn();
for (int i = 0; i < 30; i++) slow.Update(1f / 30f, new KeyboardState(Keys.D), platforms, Tuning.WorldWidth, spawn);
for (int i = 0; i < 120; i++) fast.Update(1f / 120f, new KeyboardState(Keys.D), platforms, Tuning.WorldWidth, spawn);
Near(slow.Position.X, fast.Position.X, "Horizontal movement uses elapsed seconds");

Console.WriteLine($"All {passed} player physics checks passed.");

Environment.ExitCode = CollisionChecks.Run(args);
