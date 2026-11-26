using Godot;
using ZilantGodot.Core;

namespace ZilantGodot.Game;

/// <summary>
/// Падающий мусор (книги, осколки, шестерни, кирпичи). Падает с постоянной скоростью,
/// убивает героя при касании, затем через паузу снова появляется наверху.
/// </summary>
public partial class FallingHazard : Area2D
{
    [Export] public string TexturePath { get; set; } = "res://Assets/hazards/falling_book.png";
    [Export] public float FallDistance { get; set; } = 600f;
    [Export] public float Speed { get; set; } = 140f;
    [Export] public float Delay { get; set; }
    [Export] public float Pause { get; set; } = 1.2f;
    [Export] public Vector2 HitboxSize { get; set; } = new(24, 12);
    [Export] public float Spin { get; set; } = 2.5f;

    private Vector2 _start;
    private float _wait;
    private Sprite2D _sprite = null!;

    public override void _Ready()
    {
        CollisionLayer = 0;
        CollisionMask = 1;
        Monitoring = true;
        ZIndex = 9;

        _start = Position;
        _wait = Delay;

        _sprite = new Sprite2D
        {
            Texture = GD.Load<Texture2D>(TexturePath),
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest
        };
        AddChild(_sprite);
        AddChild(new CollisionShape2D { Shape = new RectangleShape2D { Size = HitboxSize } });

        Visible = _wait <= 0f;
        BodyEntered += OnBodyEntered;
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        if (_wait > 0f)
        {
            _wait -= dt;
            if (_wait <= 0f)
            {
                Position = _start;
                Visible = true;
            }
            return;
        }

        float speed = Speed * (GameSettings.EasyMode ? 0.75f : 1f);
        Position += new Vector2(0f, speed * dt);
        _sprite.Rotation += Spin * dt;

        if (Position.Y - _start.Y > FallDistance)
        {
            Visible = false;
            Position = _start;
            _wait = Pause;
        }
    }

    private void OnBodyEntered(Node2D body)
    {
        if (Visible && body is PlayerController player)
            player.Die();
    }
}
