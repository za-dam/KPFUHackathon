using Godot;
using ZilantGodot.UI;

namespace ZilantGodot.Game;

/// <summary>Однократно запускает звук взмаха крыльев при приближении к Зиланту.</summary>
public partial class DragonSoundTrigger : Area2D
{
    private bool _played;

    public override void _Ready() => BodyEntered += OnBodyEntered;

    private void OnBodyEntered(Node2D body)
    {
        if (_played || !body.IsInGroup("player"))
            return;

        _played = true;
        SfxManager.PlayDragon();
        ZilantCompanion.Say("Слышишь, как шумят мои крылья? Город снова дышит. Осталось подняться по лестнице и получить зачёт!", 5.0f);
    }
}
