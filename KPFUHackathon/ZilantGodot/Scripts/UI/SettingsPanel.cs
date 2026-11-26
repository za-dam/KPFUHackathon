using Godot;
using ZilantGodot.Core;
using ZilantGodot.Game;

namespace ZilantGodot.UI;

/// <summary>Переиспользуемая панель настроек для главного меню и паузы.</summary>
public partial class SettingsPanel : ScrollContainer
{
    public event Action? Closed;
    private VBoxContainer _content = null!;

    public override void _Ready() => Build();

    private void Build()
    {
        HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled;
        VerticalScrollMode = ScrollContainer.ScrollMode.Auto;
        _content = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        _content.AddThemeConstantOverride("separation", 8);
        AddChild(_content);
        _content.AddChild(new Label { Text = "НАСТРОЙКИ", HorizontalAlignment = HorizontalAlignment.Center });

        var subtitles = new CheckBox
        {
            Text = "Субтитры и телефонные реплики",
            ButtonPressed = SaveSystem.Data.SubtitlesEnabled
        };
        subtitles.Toggled += enabled =>
        {
            SaveSystem.Data.SubtitlesEnabled = enabled;
            SaveSystem.Save();
        };
        _content.AddChild(subtitles);

        var easyMode = new CheckBox
        {
            Text = "Пониженная сложность",
            ButtonPressed = SaveSystem.Data.EasyMode
        };
        easyMode.Toggled += enabled =>
        {
            SaveSystem.Data.EasyMode = enabled;
            SaveSystem.Save();
        };
        _content.AddChild(easyMode);

        _content.AddChild(new Label { Text = "Размер текста" });
        var sizeRow = new HBoxContainer();
        var sizeSlider = new HSlider
        {
            MinValue = 0.8,
            MaxValue = 1.6,
            Step = 0.05,
            Value = SaveSystem.Data.TextScale,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        var sizeValue = new Label { CustomMinimumSize = new Vector2(52, 0), HorizontalAlignment = HorizontalAlignment.Right };
        void RefreshSizeLabel(double value) => sizeValue.Text = $"{Mathf.RoundToInt((float)value * 100)}%";
        RefreshSizeLabel(sizeSlider.Value);
        sizeSlider.ValueChanged += value =>
        {
            SaveSystem.Data.TextScale = (float)value;
            SaveSystem.Save();
            RefreshSizeLabel(value);
            UiTextScale.ApplyTo(_content);
            UiTextScale.ApplyTo(GetTree().Root);
            SubtitleOverlay.SetTextScale();
        };
        sizeRow.AddChild(sizeSlider);
        sizeRow.AddChild(sizeValue);
        _content.AddChild(sizeRow);

        _content.AddChild(new Label { Text = "Управление" });
        AddRebind(GameAction.MoveLeft, "Влево");
        AddRebind(GameAction.MoveRight, "Вправо");
        AddRebind(GameAction.Jump, "Прыжок");
        AddRebind(GameAction.Interact, "Взаимодействие");
        AddRebind(GameAction.Pause, "Пауза");
        AddRebind(GameAction.GravitySwitch, "Переключить гравитацию");
        AddRebind(GameAction.Resonator1, "Резонатор — частота 1");
        AddRebind(GameAction.Resonator2, "Резонатор — частота 2");
        AddRebind(GameAction.Resonator3, "Резонатор — частота 3");

        var reset = new Button { Text = "Сбросить управление" };
        reset.Pressed += KeyBindings.ResetToDefaults;
        _content.AddChild(reset);

        var back = new Button { Text = "Назад" };
        back.Pressed += () =>
        {
            Visible = false;
            Closed?.Invoke();
        };
        _content.AddChild(back);

        UiTextScale.ApplyTo(_content);
    }

    private void AddRebind(GameAction action, string caption)
    {
        var button = new RebindButton
        {
            CustomMinimumSize = new Vector2(310, 28),
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        button.Configure(action, caption);
        _content.AddChild(button);
    }


}
