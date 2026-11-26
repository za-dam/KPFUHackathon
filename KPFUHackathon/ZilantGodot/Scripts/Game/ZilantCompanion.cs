using Godot;
using ZilantGodot.UI;

namespace ZilantGodot.Game;

/// <summary>
/// Зилант — проводник и хранитель Казани. Летит рядом с героем, говорит вступление уровня,
/// подсказывает после серии падений и при неверном ответе у двери закона.
/// </summary>
public partial class ZilantCompanion : Node2D
{
    public static ZilantCompanion? Instance { get; private set; }

    public string IntroLine { get; set; } = string.Empty;
    public string[] DeathHints { get; set; } = Array.Empty<string>();

    private static readonly Vector2 FollowOffset = new(-52f, -76f);

    private AnimatedSprite2D _sprite = null!;
    private Node2D? _player;
    private float _time;
    private int _deaths;
    private int _hintIndex;
    private int _wrongAnswers;

    public override void _Ready()
    {
        Instance = this;
        ZIndex = 11;

        var frames = new SpriteFrames();
        if (frames.HasAnimation("default"))
            frames.RemoveAnimation("default");
        frames.AddAnimation("fly");
        frames.AddFrame("fly", GD.Load<Texture2D>("res://Assets/character/zilant_0.png"));
        frames.AddFrame("fly", GD.Load<Texture2D>("res://Assets/character/zilant_1.png"));
        frames.SetAnimationSpeed("fly", 4f);
        frames.SetAnimationLoop("fly", true);

        _sprite = new AnimatedSprite2D
        {
            Name = "ZilantSprite",
            SpriteFrames = frames,
            Animation = "fly",
            Scale = new Vector2(0.8f, 0.8f),
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest
        };
        AddChild(_sprite);
        _sprite.Play("fly");

        _player = GetTree().GetFirstNodeInGroup("player") as Node2D;
        if (_player != null)
            GlobalPosition = _player.GlobalPosition + FollowOffset;

        if (CheckpointManager.Instance != null)
            CheckpointManager.Instance.PlayerRespawned += OnPlayerRespawned;

        if (!string.IsNullOrWhiteSpace(IntroLine))
        {
            string line = IntroLine;
            GetTree().CreateTimer(0.8).Timeout += () =>
            {
                if (GodotObject.IsInstanceValid(this))
                    Say(line, 8f);
            };
        }
    }

    public override void _ExitTree()
    {
        if (CheckpointManager.Instance != null)
            CheckpointManager.Instance.PlayerRespawned -= OnPlayerRespawned;
        if (Instance == this)
            Instance = null;
    }

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        _time += dt;

        if (_player == null || !GodotObject.IsInstanceValid(_player))
        {
            _player = GetTree().GetFirstNodeInGroup("player") as Node2D;
            if (_player == null)
                return;
        }

        Vector2 target = _player.GlobalPosition + FollowOffset + new Vector2(0f, Mathf.Sin(_time * 2.2f) * 6f);
        GlobalPosition = GlobalPosition.Lerp(target, Mathf.Clamp(dt * 3.5f, 0f, 1f));
        _sprite.FlipH = _player.GlobalPosition.X < GlobalPosition.X - 4f;
    }

    /// <summary>Реплика Зиланта в субтитрах.</summary>
    public static void Say(string text, float duration = 5f)
    {
        SfxManager.PlayZilant();
        SubtitleOverlay.ShowGlobal($"Зилант: {text}", duration);
    }

    /// <summary>Вызывается дверью закона при неверном ответе.</summary>
    public static void OnWrongAnswer()
    {
        int count = 1;
        if (Instance != null)
        {
            Instance._wrongAnswers++;
            count = Instance._wrongAnswers;
        }

        Say(count == 1
                ? "Не торопись. Перечитай записки: верная формулировка согласуется с каждой из них."
                : "Подсказка: отбрось варианты, которые противоречат хотя бы одной записке. Остаётся один.",
            5.5f);
    }

    private void OnPlayerRespawned()
    {
        _deaths++;
        if (_player != null && GodotObject.IsInstanceValid(_player))
            GlobalPosition = _player.GlobalPosition + FollowOffset;

        if (DeathHints.Length > 0 && _deaths % 3 == 0)
        {
            Say(DeathHints[_hintIndex % DeathHints.Length], 5.5f);
            _hintIndex++;
        }
    }
}
