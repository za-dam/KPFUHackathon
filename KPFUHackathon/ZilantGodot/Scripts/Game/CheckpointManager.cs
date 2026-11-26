using Godot;
using ZilantGodot.Core;
using ZilantGodot.UI;

namespace ZilantGodot.Game;

/// <summary>Один менеджер на уровень: загружает позицию сохранённого чекпоинта, респавнит и завершает уровень.</summary>
public partial class CheckpointManager : Node
{
    public static CheckpointManager? Instance { get; private set; }

    [Export] public NodePath PlayerPath { get; set; } = new("../Player");
    [Export] public Node2D? LevelStart { get; set; }

    public event Action? PlayerRespawned;

    private CharacterBody2D? _player;
    private Vector2 _startPosition;
    private Checkpoint? _current;

    public override void _Ready()
    {
        Instance = this;
        _player = !PlayerPath.IsEmpty
            ? GetNodeOrNull<CharacterBody2D>(PlayerPath)
            : GetTree().GetFirstNodeInGroup("player") as CharacterBody2D;

        _player ??= GetTree().GetFirstNodeInGroup("player") as CharacterBody2D;
        if (_player == null)
        {
            GD.PushError("CheckpointManager: игрок не найден в группе 'player'.");
            return;
        }

        _startPosition = LevelStart?.GlobalPosition ?? _player.GlobalPosition;

        LevelProgress progress = SaveSystem.Data.GetLevel(GameSession.CurrentLevel);
        if (GameSession.StartFromCheckpoint && progress.CheckpointIndex >= 0)
        {
            Checkpoint? checkpoint = Checkpoint.FindById(progress.CheckpointIndex);
            if (checkpoint != null)
            {
                _current = checkpoint;
                checkpoint.NotifyReached();
                MovePlayer(checkpoint.SpawnPosition);
            }
            else
            {
                GD.PushWarning($"Чекпоинт с id {progress.CheckpointIndex} не найден в этой сцене.");
            }
        }
    }

    public override void _ExitTree()
    {
        if (Instance == this)
            Instance = null;
    }

    public void Reach(Checkpoint checkpoint)
    {
        if (_current == checkpoint)
            return;

        _current = checkpoint;
        checkpoint.NotifyReached();

        LevelProgress progress = SaveSystem.Data.GetLevel(GameSession.CurrentLevel);
        if (!progress.Completed)
        {
            progress.CheckpointIndex = checkpoint.Id;
            SaveSystem.Save();
        }
    }

    public void Respawn()
    {
        MovePlayer(_current?.SpawnPosition ?? _startPosition);
        if (_current != null)
        {
            if (_current.RespawnGravity == 1)
                GravityService.SetEarth();
            else if (_current.RespawnGravity == 2)
                GravityService.SetMoon();
        }
        PlayerRespawned?.Invoke();
    }

    public void CompleteLevel()
    {
        LevelProgress progress = SaveSystem.Data.GetLevel(GameSession.CurrentLevel);
        progress.Completed = true;
        progress.CheckpointIndex = -1;

        // Резонатор выдаётся после завершения второго уровня (индекс 1).
        if (GameSession.CurrentLevel == 1)
            SaveSystem.Data.HasResonator = true;

        bool allCompleted = Enumerable.Range(0, GameSession.LevelCount)
            .All(index => SaveSystem.Data.GetLevel(index).Completed);
        if (allCompleted)
            SaveSystem.Data.GameCompleted = true;

        SaveSystem.Save();

        if (GameSession.CurrentLevel >= GameSession.LevelCount - 1)
        {
            var ending = GetTree().GetFirstNodeInGroup("final_ending_overlay") as FinalEndingOverlay;
            if (ending != null)
            {
                ending.ShowEnding();
                return;
            }
        }

        GameSession.LoadNextLevelOrMenu();
    }

    private void MovePlayer(Vector2 position)
    {
        if (_player == null || !GodotObject.IsInstanceValid(_player))
            return;

        _player.GlobalPosition = position;
        _player.Velocity = Vector2.Zero;
    }
}
