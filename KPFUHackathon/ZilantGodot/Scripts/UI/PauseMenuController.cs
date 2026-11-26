using Godot;
using ZilantGodot.Core;
using ZilantGodot.Game;

namespace ZilantGodot.UI;

/// <summary>Пауза уровня с быстрым доступом к настройкам и выходу в меню.</summary>
public partial class PauseMenuController : CanvasLayer
{
    private Control _panel = null!;
    private SettingsPanel? _settings;
    private VBoxContainer? _actions;
    private bool _opened;

    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;
        Layer = 30;
        Build();
        _panel.Visible = false;
    }

    public override void _Process(double delta)
    {
        if (KeyBindings.GetKeyDown(GameAction.Pause))
        {
            if (_opened)
                Resume();
            else
                Open();
        }
    }

    private void Build()
    {
        _panel = new ColorRect
        {
            Color = new Color(0.025f, 0.02f, 0.045f, 0.88f)
        };
        _panel.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        AddChild(_panel);

        var center = new CenterContainer();
        center.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        _panel.AddChild(center);

        var box = new VBoxContainer { CustomMinimumSize = new Vector2(340, 0) };
        box.AddThemeConstantOverride("separation", 9);
        center.AddChild(box);

        var title = new Label { Text = "ПАУЗА", HorizontalAlignment = HorizontalAlignment.Center };
        title.AddThemeFontSizeOverride("font_size", 24);
        box.AddChild(title);

        _actions = new VBoxContainer();
        _actions.AddThemeConstantOverride("separation", 8);
        _actions.AddChild(MakeButton("Продолжить", Resume));
        _actions.AddChild(MakeButton("С последнего чекпоинта", RestartFromCheckpoint));
        _actions.AddChild(MakeButton("Начать уровень заново", RestartLevel));
        _actions.AddChild(MakeButton("Настройки", ShowSettings));
        _actions.AddChild(MakeButton("В главное меню", GameSession.LoadMenu));
        box.AddChild(_actions);

        _settings = new SettingsPanel { Visible = false, CustomMinimumSize = new Vector2(360, 290) };
        _settings.Closed += () =>
        {
            _settings.Visible = false;
            if (_actions != null) _actions.Visible = true;
        };
        box.AddChild(_settings);
        UiTextScale.ApplyTo(_panel);
    }

    private void Open()
    {
        SfxManager.PlayPause();
        _opened = true;
        _panel.Visible = true;
        GetTree().Paused = true;
    }

    private void Resume()
    {
        SfxManager.PlayPause();
        _opened = false;
        _panel.Visible = false;
        if (_settings != null)
            _settings.Visible = false;
        if (_actions != null)
            _actions.Visible = true;
        GetTree().Paused = false;
    }

    private static void RestartFromCheckpoint()
    {
        GameSession.LoadLevel(GameSession.CurrentLevel, fromCheckpoint: true);
    }

    private static void RestartLevel()
    {
        GameSession.LoadLevel(GameSession.CurrentLevel, fromCheckpoint: false);
    }

    private void ShowSettings()
    {
        if (_settings != null)
            _settings.Visible = true;
        if (_actions != null)
            _actions.Visible = false;
    }

    private static Button MakeButton(string text, Action action)
    {
        var button = new Button
        {
            Text = text,
            CustomMinimumSize = new Vector2(0, 36),
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        button.Pressed += SfxManager.PlayUi;
        button.Pressed += action;
        return button;
    }
}
