using Godot;

namespace ZilantGodot.Game;

/// <summary>Триггер чекпоинта. Положите его в сцену как Area2D и задайте CollisionShape2D.</summary>
public partial class Checkpoint : Area2D
{
    public static readonly List<Checkpoint> All = new();

    [Export] public int Id { get; set; }
    [Export] public Node2D? SpawnPoint { get; set; }
    /// <summary>Гравитация после возрождения: 0 — не менять, 1 — земная, 2 — лунная (порталы уровня 2).</summary>
    [Export] public int RespawnGravity { get; set; }

    public Vector2 SpawnPosition => SpawnPoint?.GlobalPosition ?? GlobalPosition;
    public event Action<Checkpoint>? Reached;

    public override void _Ready()
    {
        All.Add(this);
        BodyEntered += OnBodyEntered;
    }

    public override void _ExitTree()
    {
        All.Remove(this);
    }

    public static Checkpoint? FindById(int id) => All.FirstOrDefault(item => item.Id == id);

    private void OnBodyEntered(Node2D body)
    {
        if (body.IsInGroup("player"))
            CheckpointManager.Instance?.Reach(this);
    }

    internal void NotifyReached()
    {
        SfxManager.PlayCheckpoint();
        var sprite = GetNodeOrNull<Sprite2D>("Sprite2D");
        if (sprite != null)
            sprite.Texture = GD.Load<Texture2D>("res://Assets/props/checkpoint_on.png");
        Reached?.Invoke(this);
    }
}
