using Godot;
using ZilantGodot.Core;
using ZilantGodot.UI;

namespace ZilantGodot.Game;

/// <summary>Получение устройства в конце второго уровня. После подбора частоты доступны на третьем.</summary>
public partial class ResonatorPickup : Area2D
{
    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
        if (SaveSystem.Data.HasResonator)
            QueueFree();
    }

    private void OnBodyEntered(Node2D body)
    {
        if (!body.IsInGroup("player"))
            return;

        SaveSystem.Data.HasResonator = true;
        SaveSystem.Save();
        SfxManager.PlayPickup();
        SubtitleOverlay.ShowGlobal("Получен резонатор. На следующем участке можно настраивать частоты клавишами 1, 2 и 3.", 5.0f);
        QueueFree();
    }
}
