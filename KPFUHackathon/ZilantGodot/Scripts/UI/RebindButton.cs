using Godot;
using ZilantGodot.Core;

namespace ZilantGodot.UI;

/// <summary>Кнопка переназначения: нажать кнопку в настройках, затем нажать новую клавишу; Escape отменяет ввод.</summary>
public partial class RebindButton : Button
{
    private GameAction _action;
    private string _caption = "Действие";
    private bool _waiting;

    public void Configure(GameAction action, string caption)
    {
        _action = action;
        _caption = caption;
    }

    public override void _Ready()
    {
        Pressed += BeginRebind;
        KeyBindings.Changed += Refresh;
        Refresh();
    }

    public override void _ExitTree()
    {
        KeyBindings.Changed -= Refresh;
    }

    public override void _Input(InputEvent @event)
    {
        if (!_waiting || @event is not InputEventKey keyEvent || !keyEvent.Pressed || keyEvent.Echo)
            return;

        Key key = keyEvent.PhysicalKeycode != Key.None ? keyEvent.PhysicalKeycode : keyEvent.Keycode;
        _waiting = false;

        if (key != Key.Escape && key != Key.None)
            KeyBindings.Set(_action, key);

        Refresh();
        GetViewport().SetInputAsHandled();
    }

    private void BeginRebind()
    {
        _waiting = true;
        Text = $"{_caption}: нажмите клавишу...";
        GetViewport().SetInputAsHandled();
    }

    private void Refresh()
    {
        Text = _waiting ? $"{_caption}: нажмите клавишу..." : $"{_caption}: {KeyBindings.GetDisplayName(_action)}";
    }
}
