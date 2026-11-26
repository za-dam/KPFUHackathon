using Godot;

namespace ZilantGodot.Game;

/// <summary>
/// Предмет, зависший из-за сломанной гравитации: плавно покачивается и переносит стоящего на нём героя.
/// AnimatableBody2D двигается в физическом кадре, поэтому CharacterBody2D едет вместе с ним.
/// </summary>
public partial class SwayingPlatform : AnimatableBody2D
{
    [Export] public string TexturePath { get; set; } = string.Empty;
    [Export] public Vector2 BodySize { get; set; } = new(64, 16);
    [Export] public Vector2 Amplitude { get; set; } = new(0, 6);
    [Export] public float Speed { get; set; } = 1.2f;
    [Export] public float Phase { get; set; }
    [Export] public float Tilt { get; set; }

    private Vector2 _origin;
    private float _t;
    private Sprite2D? _sprite;

    public override void _Ready()
    {
        CollisionLayer = 1;
        CollisionMask = 1;
        SyncToPhysics = true;
        ZIndex = 4;

        _origin = Position;
        _t = Phase;

        AddChild(new CollisionShape2D { Shape = new RectangleShape2D { Size = BodySize } });
        if (!string.IsNullOrEmpty(TexturePath))
        {
            _sprite = new Sprite2D
            {
                Texture = GD.Load<Texture2D>(TexturePath),
                TextureFilter = CanvasItem.TextureFilterEnum.Nearest
            };
            AddChild(_sprite);
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        _t += (float)delta * Speed;
        Position = _origin + new Vector2(Amplitude.X * Mathf.Sin(_t), Amplitude.Y * Mathf.Sin(_t * 1.3f));
        if (_sprite != null && Tilt != 0f)
            _sprite.Rotation = Tilt * Mathf.Sin(_t * 0.7f);
    }
}
