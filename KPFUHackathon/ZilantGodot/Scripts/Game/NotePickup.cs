using Godot;
using ZilantGodot.Core;
using ZilantGodot.UI;

namespace ZilantGodot.Game;

/// <summary>Собираемый научный факт. Факт записывается в сохранение и отображается в субтитрах.</summary>
public partial class NotePickup : Area2D
{
    [Export] public string FactId { get; set; } = "fact_01";
    [Export] public string Speaker { get; set; } = "Запись";
    [Export(PropertyHint.MultilineText)] public string Text { get; set; } = "Научная заметка.";

    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
        if (SaveSystem.Data.CollectedFacts.Contains(FactId))
            QueueFree();
    }

    private void OnBodyEntered(Node2D body)
    {
        if (!body.IsInGroup("player"))
            return;

        if (!SaveSystem.Data.CollectedFacts.Contains(FactId))
        {
            SaveSystem.Data.CollectedFacts.Add(FactId);
            SaveSystem.Save();
            SfxManager.PlayPickup();
            SubtitleOverlay.ShowGlobal($"{Speaker}: {Text}", 5.0f);
        }

        QueueFree();
    }
}
