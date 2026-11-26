using Godot;
using ZilantGodot.Core;
using ZilantGodot.UI;

namespace ZilantGodot.Game;

/// <summary>Добавляется в сцену уровня. На первом уровне фиксирует лунную гравитацию, на втором разрешает переключение.</summary>
public partial class GravityController : Node
{
    [Export] public bool StartInMoonMode { get; set; } = true;
    [Export] public bool AllowToggle { get; set; }

    public override void _Ready()
    {
        GravityService.LockToggle();
        if (StartInMoonMode)
            GravityService.SetMoon();
        else
            GravityService.SetEarth();

        if (AllowToggle && SaveSystem.Data.UnlockedLaws.Contains("surface_gravity"))
            GravityService.UnlockToggle();
    }

    public override void _Process(double delta)
    {
        if (AllowToggle && GravityService.ToggleUnlocked && KeyBindings.GetKeyDown(GameAction.GravitySwitch))
        {
            GravityService.Toggle();
            SfxManager.PlayGravity();
            SubtitleOverlay.ShowGlobal(
                GravityService.IsMoonMode ? "Гравитация: лунная" : "Гравитация: земная",
                1.5f);
        }
    }
}
