using Godot;

namespace ZilantGodot.Game;

/// <summary>Платформа физически существует только при совпадении частоты с активным резонатором.</summary>
public partial class ResonancePlatform : AnimatableBody2D
{
    [Export(PropertyHint.Range, "1,3,1")] public int Frequency { get; set; } = 1;
    /// <summary>Амплитуда движения (0 — платформа неподвижна).</summary>
    [Export] public Vector2 Amplitude { get; set; } = Vector2.Zero;
    [Export] public float MoveSpeed { get; set; } = 1.2f;
    [Export] public float Phase { get; set; }

    private Vector2 _origin;
    private float _t;

    private Sprite2D _sprite = null!;
    private CollisionShape2D _collision = null!;

    public override void _Ready()
    {
        CollisionLayer = 1;
        CollisionMask = 1;
        SyncToPhysics = true;
        _origin = Position;
        _t = Phase;

        _sprite = new Sprite2D
        {
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
            Texture = GD.Load<Texture2D>($"res://Assets/platforms/resonance_{Frequency}_ghost.png")
        };
        AddChild(_sprite);

        _collision = new CollisionShape2D
        {
            Shape = new RectangleShape2D { Size = new Vector2(64, 16) }
        };
        AddChild(_collision);

        ResonatorSystem.FrequencyChanged += OnFrequencyChanged;
        UpdateState(ResonatorSystem.ActiveFrequency);
    }

    public override void _PhysicsProcess(double delta)
    {
        if (Amplitude == Vector2.Zero)
            return;

        _t += (float)delta * MoveSpeed;
        Position = _origin + new Vector2(Amplitude.X * Mathf.Sin(_t), Amplitude.Y * Mathf.Sin(_t));
    }

    public override void _ExitTree()
    {
        ResonatorSystem.FrequencyChanged -= OnFrequencyChanged;
    }

    private void OnFrequencyChanged(int frequency) => UpdateState(frequency);

    private void UpdateState(int activeFrequency)
    {
        bool isActive = activeFrequency == Frequency;
        if (_collision != null)
            _collision.SetDeferred("disabled", !isActive);

        if (_sprite != null)
        {
            string state = isActive ? "solid" : "ghost";
            _sprite.Texture = GD.Load<Texture2D>($"res://Assets/platforms/resonance_{Frequency}_{state}.png");
            _sprite.Modulate = isActive ? Colors.White : new Color(1, 1, 1, 0.72f);
        }
    }
}
