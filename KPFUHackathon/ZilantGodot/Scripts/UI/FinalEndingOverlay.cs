using Godot;
using ZilantGodot.Core;
using ZilantGodot.Game;

namespace ZilantGodot.UI;

/// <summary>Финальный экран после третьего испытания. Вызывается менеджером завершения уровня.</summary>
public partial class FinalEndingOverlay : CanvasLayer
{
    private Control _root = null!;
    private Label _stats = null!;

    public override void _Ready()
    {
        AddToGroup("final_ending_overlay");
        ProcessMode = ProcessModeEnum.Always;
        Layer = 45;

        _root = new Control { Visible = false };
        _root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        AddChild(_root);

        var background = new TextureRect
        {
            Texture = GD.Load<Texture2D>("res://Assets/backgrounds/bg_final_kfu_staircase_640x360.png"),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCovered,
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        background.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        _root.AddChild(background);

        var shade = new ColorRect
        {
            Color = new Color(0.025f, 0.02f, 0.055f, 0.78f),
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        shade.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        _root.AddChild(shade);

        var center = new CenterContainer();
        center.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        _root.AddChild(center);

        var panel = new PanelContainer { CustomMinimumSize = new Vector2(510, 0) };
        var style = new StyleBoxTexture
        {
            Texture = GD.Load<Texture2D>("res://Assets/ui/dialog_box_9slice.png"),
            TextureMarginLeft = 8,
            TextureMarginRight = 8,
            TextureMarginTop = 8,
            TextureMarginBottom = 8,
            ContentMarginLeft = 18,
            ContentMarginRight = 18,
            ContentMarginTop = 14,
            ContentMarginBottom = 14
        };
        panel.AddThemeStyleboxOverride("panel", style);
        center.AddChild(panel);

        var content = new VBoxContainer();
        content.AddThemeConstantOverride("separation", 10);
        panel.AddChild(content);

        var top = new HBoxContainer { Alignment = BoxContainer.AlignmentMode.Center };
        top.AddThemeConstantOverride("separation", 16);
        content.AddChild(top);

        top.AddChild(new TextureRect
        {
            Texture = GD.Load<Texture2D>("res://Assets/character/examiner.png"),
            CustomMinimumSize = new Vector2(48, 96),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest
        });
        top.AddChild(new TextureRect
        {
            Texture = GD.Load<Texture2D>("res://Assets/ui/stamp_zachteno.png"),
            CustomMinimumSize = new Vector2(150, 64),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter
        });
        top.AddChild(new TextureRect
        {
            Texture = GD.Load<Texture2D>("res://Assets/character/zilant_0.png"),
            CustomMinimumSize = new Vector2(80, 80),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest
        });

        var title = new Label
        {
            Text = "ЗАКОНЫ ВОССТАНОВЛЕНЫ",
            HorizontalAlignment = HorizontalAlignment.Center,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        title.AddThemeFontSizeOverride("font_size", 22);
        content.AddChild(title);

        content.AddChild(new Label
        {
            Text = "Ты поднялся по парадной лестнице главного здания КФУ. Экзаменатор листает зачётку: закон всемирного тяготения, ускорение свободного падения, электронный парамагнитный резонанс — всё на месте. «Зачтено!»\n\nЗилант взмывает над Кремлём: в Казани снова действуют законы природы. В меню открылась вкладка «Экстра».",
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            HorizontalAlignment = HorizontalAlignment.Center
        });

        _stats = new Label
        {
            Text = string.Empty,
            HorizontalAlignment = HorizontalAlignment.Center
        };
        content.AddChild(_stats);

        var button = new Button
        {
            Text = "В главное меню",
            CustomMinimumSize = new Vector2(0, 38),
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        button.Pressed += () =>
        {
            GetTree().Paused = false;
            GameSession.LoadMenu();
        };
        content.AddChild(button);
        UiTextScale.ApplyTo(_root);
    }

    public void ShowEnding()
    {
        if (_root == null)
            return;

        _stats.Text = RunStats.Format();
        SfxManager.PlayStamp();
        _root.Visible = true;
        GetTree().Paused = true;
    }
}
