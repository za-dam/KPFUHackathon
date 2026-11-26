using Godot;

namespace ZilantGodot.UI;

/// <summary>Карточка научного открытия. Отображает название, учёного, формулировку, факт и источник.</summary>
public partial class DiscoveryCardOverlay : CanvasLayer
{
    private Control _root = null!;
    private Label _title = null!;
    private Label _scientist = null!;
    private Label _law = null!;
    private Label _fact = null!;
    private Label _source = null!;

    public override void _Ready()
    {
        AddToGroup("discovery_card_overlay");
        Layer = 36;
        ProcessMode = ProcessModeEnum.Always;
        _root = new ColorRect { Color = new Color(0.02f, 0.02f, 0.045f, 0.94f), Visible = false };
        _root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        AddChild(_root);

        var center = new CenterContainer();
        center.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        _root.AddChild(center);

        var card = new HBoxContainer { CustomMinimumSize = new Vector2(500, 250) };
        card.AddThemeConstantOverride("separation", 12);
        center.AddChild(card);

        var illustration = new TextureRect
        {
            Texture = GD.Load<Texture2D>("res://Assets/ui/discovery_card.png"),
            CustomMinimumSize = new Vector2(150, 220),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest
        };
        card.AddChild(illustration);

        var details = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        details.AddThemeConstantOverride("separation", 6);
        card.AddChild(details);

        _title = AddText(details, "ОТКРЫТИЕ", 20);
        _scientist = AddText(details, "Учёный", 15);
        _law = AddText(details, "Формулировка закона", 14);
        _fact = AddText(details, "Факт", 13);
        _source = AddText(details, "Источник", 11);

        var close = new Button { Text = "Продолжить" };
        close.Pressed += () =>
        {
            _root.Visible = false;
            GetTree().Paused = false;
        };
        details.AddChild(close);
    }

    public void ShowCard(string title, string scientist, string law, string fact, string source)
    {
        _title.Text = title;
        _scientist.Text = $"Учёный: {scientist}";
        _law.Text = $"Закон: {law}";
        _fact.Text = $"Факт: {fact}";
        _source.Text = $"Источник: {source}";
        UiTextScale.ApplyTo(_root);
        _root.Visible = true;
        GetTree().Paused = true;
    }

    private static Label AddText(VBoxContainer parent, string text, int size)
    {
        var label = new Label
        {
            Text = text,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        label.AddThemeFontSizeOverride("font_size", size);
        parent.AddChild(label);
        return label;
    }
}
