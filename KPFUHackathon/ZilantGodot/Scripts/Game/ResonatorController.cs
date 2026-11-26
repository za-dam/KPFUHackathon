using Godot;
using ZilantGodot.Core;
using ZilantGodot.UI;

namespace ZilantGodot.Game;

/// <summary>Управление резонатором клавишами 1, 2, 3. Доступно после получения предмета в конце уровня 2.</summary>
public partial class ResonatorController : Node
{
    [Export] public bool RequireResonatorItem { get; set; } = true;

    public override void _Ready()
    {
        bool lawUnlocked = SaveSystem.Data.UnlockedLaws.Contains("electron_paramagnetic_resonance");
        ResonatorSystem.SetUnlocked(lawUnlocked && SaveSystem.Data.HasResonator);
    }

    public override void _Process(double delta)
    {
        if (!ResonatorSystem.IsUnlocked || (RequireResonatorItem && !SaveSystem.Data.HasResonator))
            return;

        if (KeyBindings.GetKeyDown(GameAction.Resonator1)) SetFrequency(1);
        if (KeyBindings.GetKeyDown(GameAction.Resonator2)) SetFrequency(2);
        if (KeyBindings.GetKeyDown(GameAction.Resonator3)) SetFrequency(3);
    }

    private static void SetFrequency(int frequency)
    {
        ResonatorSystem.SetFrequency(frequency);
        SfxManager.PlayResonance();
        SubtitleOverlay.ShowGlobal($"Резонатор: частота {frequency}", 1.25f);
    }
}
