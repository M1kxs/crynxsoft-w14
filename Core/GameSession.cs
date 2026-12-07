using Crynxsoft.Camera;
using Crynxsoft.Effects;
using Crynxsoft.Entities;
using Crynxsoft.Physics;
using Crynxsoft.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Crynxsoft.Core;

/// <summary>Actual graphics-independent update gate and authoritative attempt reset.</summary>
public sealed class GameSession
{
    private KeyboardState _previousKeyboard;
    public Level Level { get; }
    public Player Player { get; }
    public Camera2D Camera { get; }
    public SpeedTrail Trails { get; } = new();
    public DroneContactSystem Contacts { get; }
    public GoalRelay Relay => Level.Relay;
    public GameState State { get; private set; } = GameState.Playing;
    public DefeatReason DefeatReason { get; private set; }
    public double ElapsedSeconds { get; private set; }
    public double? FinalSeconds { get; private set; }
    public int AttemptNumber { get; private set; } = Tuning.InitialAttemptNumber;
    public bool ShowObjectiveHint => State == GameState.Playing && ElapsedSeconds < Tuning.ObjectiveHintDuration;

    public GameSession(Level? level = null, KeyboardState initialKeyboard = default)
    {
        Level = level ?? new Level();
        _previousKeyboard = initialKeyboard;
        Player = new Player(Level.SpawnPosition, Level.Platforms, initialKeyboard);
        Camera = new Camera2D(Level.Bounds, Tuning.WindowWidth, Tuning.WindowHeight);
        Camera.Reset(Player.Center);
        Contacts = new DroneContactSystem(Level.Drones.Count);
    }

    public void Update(float seconds, KeyboardState keyboard)
    {
        if (!float.IsFinite(seconds) || seconds < 0f) throw new ArgumentOutOfRangeException(nameof(seconds));
        bool restart = keyboard.IsKeyDown(Keys.R) && _previousKeyboard.IsKeyUp(Keys.R);
        _previousKeyboard = keyboard; // Also synchronized during terminal updates.
        if (restart) { RestartLevel(keyboard); return; }
        if (State != GameState.Playing) return;

        Player.Update(seconds, keyboard, Level.Platforms, Level.Width, Level.SpawnPosition);
        Level.UpdateDrones(seconds);
        Contacts.Update(seconds, Player, Level.Drones);
        bool fallen = Player.Position.Y > Tuning.DefeatThresholdY;
        bool goalContact = Relay.HasContact(Player.ContactPath, new Vector2(Player.Width, Player.Height), seconds);
        // Present the resolved final update once, then freeze this view and all effects.
        Camera.Update(seconds, Player.Center, Player.Velocity.X, new Vector2(Player.Width, Player.Height));
        Trails.Update(seconds, Player);
        ElapsedSeconds += seconds;
        ResolveTerminalConditions(Contacts.HasContactThisUpdate, fallen, goalContact);
    }

    public bool ResolveTerminalConditions(bool droneContact, bool fallen, bool goalContact)
    {
        if (State != GameState.Playing) return false;
        if (droneContact || fallen)
        {
            State = GameState.Defeat;
            DefeatReason = droneContact ? DefeatReason.DroneContact : DefeatReason.FallenOutOfWorld;
        }
        else if (goalContact)
        {
            Relay.Activate();
            State = GameState.Victory;
        }
        else return false;
        FinalSeconds = ElapsedSeconds;
        return true;
    }

    public void RestartLevel(KeyboardState keyboard = default)
    {
        Player.Reset(Level.SpawnPosition, Level.Platforms, keyboard);
        Level.ResetDrones();
        Contacts.Reset();
        Relay.Reset();
        Camera.Reset(Player.Center);
        Trails.Clear();
        State = GameState.Playing;
        DefeatReason = DefeatReason.None;
        ElapsedSeconds = 0d;
        FinalSeconds = null;
        AttemptNumber = checked(AttemptNumber + 1);
        _previousKeyboard = keyboard;
    }
}
