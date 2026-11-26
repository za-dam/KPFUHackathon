using Godot;
using ZilantGodot.Core;
namespace ZilantGodot.UI;

/// <summary>Общий оверлей субтитров и телефонных реплик. Размер текста зависит от настройки TextScale.</summary>
public partial class SubtitleOverlay : CanvasLayer
{
    private static SubtitleOverlay? _instance;
    private PanelContainer _panel = null!;
    private Label _label = null!;
    private Godot.Timer _timer = null!;

    public override void _Ready()
    {
        _instance = this;
        AddToGroup("subtitle_overlay");
        Layer = 20;
        ProcessMode = ProcessModeEnum.Always;

        var root = new Control();
        root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        AddChild(root);

        _panel = new PanelContainer
        {
            Visible = false,
            AnchorLeft = 0.06f,
            AnchorRight = 0.94f,
            AnchorTop = 0.78f,
            AnchorBottom = 0.96f,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        var style = new StyleBoxFlat
        {
            BgColor = new Color(0.055f, 0.045f, 0.075f, 0.94f),
            BorderColor = new Color(0.8f, 0.67f, 0.42f),
            BorderWidthBottom = 2,
            BorderWidthTop = 2,
            BorderWidthLeft = 2,
            BorderWidthRight = 2,
            CornerRadiusTopLeft = 5,
            CornerRadiusTopRight = 5,
            CornerRadiusBottomLeft = 5,
            CornerRadiusBottomRight = 5,
            ContentMarginLeft = 12,
            ContentMarginRight = 12,
            ContentMarginTop = 7,
            ContentMarginBottom = 7
        };
        _panel.AddThemeStyleboxOverride("panel", style);
        root.AddChild(_panel);

        _label = new Label
        {
            Text = string.Empty,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Center,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        _panel.AddChild(_label);
        ApplyTextScale();

        _timer = new Godot.Timer { OneShot = true, WaitTime = 4.0 };
        _timer.Timeout += () => _panel.Visible = false;
        AddChild(_timer);
    }

    public void ShowSubtitle(string text, float duration = 4.0f)
    {
        if (!GameSettings.Subtitles || !IsInsideTree())
            return;

        _label.Text = text;
        ApplyTextScale();
        _panel.Visible = true;
        _timer.Start(Math.Max(0.5f, duration));
    }

    public static void ShowGlobal(string text, float duration = 4.0f)
    {
        if (_instance != null && GodotObject.IsInstanceValid(_instance))
            _instance.ShowSubtitle(text, duration);
    }

    public static void SetTextScale()
    {
        if (_instance != null && GodotObject.IsInstanceValid(_instance))
            _instance.ApplyTextScale();
    }

    private void ApplyTextScale()
    {
        if (_label == null)
            return;

        UiTextScale.ApplyTo(_label);
    }

    public override void _ExitTree()
    {
        if (_instance == this)
            _instance = null;
    }
}
