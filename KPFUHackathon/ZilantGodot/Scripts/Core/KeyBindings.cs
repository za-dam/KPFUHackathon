using Godot;

namespace ZilantGodot.Core;

/// <summary>Переназначение клавиш через Godot InputMap. При конфликте клавиши действия меняются местами.</summary>
public static class KeyBindings
{
    public static event Action? Changed;

    private static readonly Dictionary<GameAction, Key> Defaults = new()
    {
        [GameAction.MoveLeft] = Key.A,
        [GameAction.MoveRight] = Key.D,
        [GameAction.Jump] = Key.Space,
        [GameAction.Interact] = Key.E,
        [GameAction.Pause] = Key.Escape,
        [GameAction.GravitySwitch] = Key.Q,
        [GameAction.Resonator1] = Key.Key1,
        [GameAction.Resonator2] = Key.Key2,
        [GameAction.Resonator3] = Key.Key3
    };

    private static readonly Dictionary<GameAction, string> ActionNames = new()
    {
        [GameAction.MoveLeft] = "move_left",
        [GameAction.MoveRight] = "move_right",
        [GameAction.Jump] = "jump",
        [GameAction.Interact] = "interact",
        [GameAction.Pause] = "pause",
        [GameAction.GravitySwitch] = "gravity_switch",
        [GameAction.Resonator1] = "resonator_1",
        [GameAction.Resonator2] = "resonator_2",
        [GameAction.Resonator3] = "resonator_3"
    };

    public static void Initialize()
    {
        SaveSystem.Load();
        ApplyToInputMap();
    }

    public static string GetActionName(GameAction action) => ActionNames[action];

    public static Key Get(GameAction action)
    {
        foreach (BindingEntry entry in SaveSystem.Data.Bindings)
        {
            if (entry.Action == action.ToString() && Enum.TryParse(entry.Key, out Key parsed))
                return parsed;
        }

        return Defaults[action];
    }

    public static string GetDisplayName(GameAction action) => Get(action).ToString();

    public static bool GetKey(GameAction action) => Input.IsActionPressed(GetActionName(action));
    public static bool GetKeyDown(GameAction action) => Input.IsActionJustPressed(GetActionName(action));
    public static bool GetKeyUp(GameAction action) => Input.IsActionJustReleased(GetActionName(action));

    public static float GetAxis(GameAction negative, GameAction positive)
        => (GetKey(positive) ? 1f : 0f) - (GetKey(negative) ? 1f : 0f);

    public static void Set(GameAction action, Key key)
    {
        if (key == Key.None)
            return;

        Key oldKey = Get(action);
        foreach (GameAction other in Enum.GetValues<GameAction>())
        {
            if (other == action)
                continue;

            if (Get(other) == key)
            {
                SetRaw(other, oldKey);
                break;
            }
        }

        SetRaw(action, key);
        SaveSystem.Save();
        ApplyToInputMap();
        Changed?.Invoke();
    }

    public static void ResetToDefaults()
    {
        SaveSystem.Data.Bindings.Clear();
        SaveSystem.Save();
        ApplyToInputMap();
        Changed?.Invoke();
    }

    private static void SetRaw(GameAction action, Key key)
    {
        BindingEntry? entry = SaveSystem.Data.Bindings.FirstOrDefault(item => item.Action == action.ToString());
        if (entry == null)
        {
            SaveSystem.Data.Bindings.Add(new BindingEntry
            {
                Action = action.ToString(),
                Key = key.ToString()
            });
        }
        else
        {
            entry.Key = key.ToString();
        }
    }

    public static void ApplyToInputMap()
    {
        foreach (GameAction action in Enum.GetValues<GameAction>())
        {
            string actionName = GetActionName(action);
            if (!InputMap.HasAction(actionName))
                InputMap.AddAction(actionName);

            InputMap.ActionEraseEvents(actionName);
            InputMap.ActionAddEvent(actionName, new InputEventKey { PhysicalKeycode = Get(action) });
        }
    }
}
