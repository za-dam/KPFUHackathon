using Godot;
using ZilantGodot.Core;

namespace ZilantGodot.Game;

/// <summary>Базовое управление платформером: ходьба, прыжок, анимации, масштаб гравитации.</summary>
public partial class PlayerController : CharacterBody2D
{
    [Export] public float MoveSpeed { get; set; } = 155f;
    [Export] public float JumpVelocity { get; set; } = 335f;
    [Export] public int CameraLimitRight { get; set; } = 2560;
    [Export] public int CameraLimitBottom { get; set; } = 360;
    /// <summary>Автобег в стиле Geometry Dash (уровень 2): герой бежит вправо сам, игрок только прыгает.</summary>
    [Export] public bool AutoRun { get; set; }
    /// <summary>После этой координаты X автобег выключается и управление снова обычное.</summary>
    [Export] public float AutoRunStopX { get; set; } = float.MaxValue;
    /// <summary>Уровень 1: камера двигается только вверх; выпал за нижний край экрана — смерть.</summary>
    [Export] public bool CameraOnlyUp { get; set; }

    public event Action? InteractPressed;

    private AnimatedSprite2D _sprite = null!;
    private float _gravity = 980f;
    private bool _dying;
    private Camera2D _camera = null!;
    private float _cameraTargetY = float.NaN;
    private bool _wasOnFloor = true;
    private float _airTime;
    private float _stepTimer;

    public override void _Ready()
    {
        AddToGroup("player");
        CollisionLayer = 1;
        CollisionMask = 1;

        var collision = new CollisionShape2D
        {
            Name = "BodyCollision",
            Shape = new RectangleShape2D { Size = new Vector2(18, 56) },
            Position = new Vector2(0, 4)
        };
        AddChild(collision);

        _sprite = new AnimatedSprite2D
        {
            Name = "AnimatedSprite2D",
            SpriteFrames = BuildSpriteFrames(),
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
            Position = new Vector2(0, 0)
        };
        AddChild(_sprite);
        _sprite.Play("idle");

        var camera = new Camera2D
        {
            Name = "Camera2D",
            PositionSmoothingEnabled = true,
            PositionSmoothingSpeed = 5.0f,
            LimitLeft = 0,
            LimitRight = CameraLimitRight,
            LimitTop = 0,
            LimitBottom = CameraLimitBottom
        };
        if (CameraOnlyUp)
            camera.TopLevel = true;
        AddChild(camera);
        camera.MakeCurrent();
        _camera = camera;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_dying)
            return;

        float dt = (float)delta;
        float direction = Input.GetAxis("move_left", "move_right");
        if (AutoRun && GlobalPosition.X < AutoRunStopX)
            direction = 1f;
        float speed = MoveSpeed + (GameSettings.EasyMode ? 15f : 0f);

        Velocity = new Vector2(direction * speed, Velocity.Y);

        if (!IsOnFloor())
            Velocity = new Vector2(Velocity.X, Velocity.Y + _gravity * GravityService.Multiplier * dt);
        else if (Velocity.Y > 0)
            Velocity = new Vector2(Velocity.X, 0);

        if (KeyBindings.GetKeyDown(GameAction.Jump) && IsOnFloor())
        {
            float jump = JumpVelocity + (GameSettings.EasyMode ? 20f : 0f);
            Velocity = new Vector2(Velocity.X, -jump);
            SfxManager.PlayJump();
        }

        if (KeyBindings.GetKeyDown(GameAction.Interact))
            InteractPressed?.Invoke();

        MoveAndSlide();
        UpdateAnimation(direction);
        UpdateFootSounds(dt);
        UpdateRisingCamera();
    }

    private void UpdateFootSounds(float dt)
    {
        bool onFloor = IsOnFloor();
        if (!onFloor)
        {
            _airTime += dt;
        }
        else
        {
            if (!_wasOnFloor && _airTime > 0.12f)
                SfxManager.PlayLand();
            _airTime = 0f;

            if (Mathf.Abs(Velocity.X) > 5f)
            {
                _stepTimer -= dt;
                if (_stepTimer <= 0f)
                {
                    SfxManager.PlayStep();
                    _stepTimer = 0.27f;
                }
            }
            else
            {
                _stepTimer = 0f;
            }
        }
        _wasOnFloor = onFloor;
    }

    private void UpdateRisingCamera()
    {
        if (!CameraOnlyUp || _dying)
            return;

        if (float.IsNaN(_cameraTargetY))
        {
            SnapCamera();
            return;
        }

        _cameraTargetY = Mathf.Min(_cameraTargetY, GlobalPosition.Y);
        _camera.GlobalPosition = new Vector2(GlobalPosition.X, _cameraTargetY);

        float screenBottom = _camera.GetScreenCenterPosition().Y + 180f;
        if (GlobalPosition.Y - 30f > screenBottom)
            Die();
    }

    private void SnapCamera()
    {
        _cameraTargetY = GlobalPosition.Y;
        _camera.GlobalPosition = new Vector2(GlobalPosition.X, _cameraTargetY);
        _camera.ResetSmoothing();
    }

    public void Die()
    {
        if (_dying)
            return;

        _dying = true;
        RunStats.Deaths++;
        SfxManager.PlayDeath();
        Velocity = Vector2.Zero;
        _sprite.Play("death");
        GetTree().CreateTimer(0.45).Timeout += () =>
        {
            if (!GodotObject.IsInstanceValid(this))
                return;
            _dying = false;
            _sprite.Play("idle");
            CheckpointManager.Instance?.Respawn();
            if (CameraOnlyUp)
                SnapCamera();
        };
    }

    private void UpdateAnimation(float direction)
    {
        if (Mathf.Abs(direction) > 0.01f)
            _sprite.FlipH = direction < 0;

        string animation;
        if (!IsOnFloor())
            animation = Velocity.Y < 0 ? "jump" : "fall";
        else
            animation = Mathf.Abs(Velocity.X) > 5f ? "run" : "idle";

        if (_sprite.Animation != animation)
            _sprite.Play(animation);
    }

    private static SpriteFrames BuildSpriteFrames()
    {
        var frames = new SpriteFrames();
        if (frames.HasAnimation("default"))
            frames.RemoveAnimation("default");

        frames.AddAnimation("idle");
        frames.AddFrame("idle", GD.Load<Texture2D>("res://Assets/character/hero_idle_0.png"));
        frames.AddFrame("idle", GD.Load<Texture2D>("res://Assets/character/hero_idle_1.png"));
        frames.SetAnimationSpeed("idle", 2.5f);
        frames.SetAnimationLoop("idle", true);

        frames.AddAnimation("run");
        for (int i = 0; i < 6; i++)
            frames.AddFrame("run", GD.Load<Texture2D>($"res://Assets/character/hero_run_{i}.png"));
        frames.SetAnimationSpeed("run", 10f);
        frames.SetAnimationLoop("run", true);

        frames.AddAnimation("jump");
        frames.AddFrame("jump", GD.Load<Texture2D>("res://Assets/character/hero_jump.png"));
        frames.SetAnimationSpeed("jump", 1f);
        frames.SetAnimationLoop("jump", false);

        frames.AddAnimation("fall");
        frames.AddFrame("fall", GD.Load<Texture2D>("res://Assets/character/hero_fall.png"));
        frames.SetAnimationSpeed("fall", 1f);
        frames.SetAnimationLoop("fall", false);

        frames.AddAnimation("death");
        for (int i = 0; i < 3; i++)
            frames.AddFrame("death", GD.Load<Texture2D>($"res://Assets/character/hero_death_{i}.png"));
        frames.SetAnimationSpeed("death", 7f);
        frames.SetAnimationLoop("death", false);

        return frames;
    }
}
