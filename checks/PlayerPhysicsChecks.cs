using Crynxsoft.Core;
using Crynxsoft.Entities;
using Crynxsoft.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

if (args.Length == 2 && args[0] == "--record-demo") { GameplayDemoRunner.Run(args[1]); return; }
if (args.Length == 2 && args[0] == "--capture-native") { NativeReviewRunner.Run(args[1]); return; }
if (args.Length == 2 && args[0] == "--capture-alignment") { NativeReviewRunner.Run(args[1], true); return; }
if (args.Contains("--presentation-only")) { Environment.ExitCode = PresentationChecks.Run(); return; }
if (args.Contains("--blackout-only")) { Environment.ExitCode = BlackoutChecks.Run(args); return; }
if (args.Contains("--session-only")) { Environment.ExitCode = SessionChecks.Run(args); return; }
if (args.Contains("--drone-only")) { Environment.ExitCode = PatrolDroneChecks.Run(args); return; }
if (args.Contains("--contact-only")) { Environment.ExitCode = DroneContactChecks.Run(args); return; }
if (args.Contains("--camera-only")) { Environment.ExitCode = CameraChecks.Run(args); return; }
if (args.Contains("--world-only")) { Environment.ExitCode = WorldTraversalChecks.Run(args); return; }
if (args.Contains("--collision-only")) { Environment.ExitCode = CollisionChecks.Run(args); return; }
if (args.Contains("--speedster-only")) { Environment.ExitCode = SpeedsterChecks.Run(args); return; }

const int FixtureWorldWidth = 1280;
const int FixtureGroundTop = 640;
var platforms = new[] { new Platform(new Rectangle(0, FixtureGroundTop, FixtureWorldWidth, 80)) };
var spawn = new Vector2(120, 576);
var idle = new KeyboardState();
float step = 1f / Tuning.UpdatesPerSecond;
int passed = 0;
Player Spawn() => new(spawn, platforms);
void Update(Player p, KeyboardState keys) => p.Update(step, keys, platforms, FixtureWorldWidth, spawn);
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
Near(player.Position.Y, spawn.Y, "Standing position does not sink");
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
Near(player.Position.X, FixtureWorldWidth - Tuning.PlayerWidth, "Right boundary clamps");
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
player.Update(1f, idle, platforms, FixtureWorldWidth, spawn);
Check(player.IsGrounded, "Large downward step crosses and lands on ground");
Near(player.Position.Y, spawn.Y, "Swept landing prevents tunnelling");
var deepPlatforms = new[] { new Platform(new Rectangle(0, 100000, FixtureWorldWidth, 80)) };
player = new Player(Vector2.Zero, deepPlatforms);
for (int i = 0; i < 40; i++) player.Update(step, idle, deepPlatforms, FixtureWorldWidth, spawn);
Near(player.Velocity.Y, Tuning.MaxFallSpeed, "Fall velocity is capped");
var slow = Spawn();
var fast = Spawn();
for (int i = 0; i < 30; i++) slow.Update(1f / 30f, new KeyboardState(Keys.D), platforms, FixtureWorldWidth, spawn);
for (int i = 0; i < 120; i++) fast.Update(1f / 120f, new KeyboardState(Keys.D), platforms, FixtureWorldWidth, spawn);
Near(slow.Position.X, fast.Position.X, "Acceleration distance is consistent across update rates");
Console.WriteLine($"All {passed} player regression checks passed.");
int collisionResult = CollisionChecks.Run(args);
int movementResult = SpeedsterChecks.Run(args);
int cameraResult = CameraChecks.Run(args);
int worldResult = WorldTraversalChecks.Run(args);
int droneResult = PatrolDroneChecks.Run(args);
int contactResult = DroneContactChecks.Run(args);
int sessionResult = SessionChecks.Run(args);
int blackoutResult = BlackoutChecks.Run(args);
int presentationResult = PresentationChecks.Run();
Environment.ExitCode = collisionResult == 0 && movementResult == 0 && cameraResult == 0 && worldResult == 0
    && droneResult == 0 && contactResult == 0 && sessionResult == 0 && blackoutResult == 0 && presentationResult == 0 ? 0 : 1;
