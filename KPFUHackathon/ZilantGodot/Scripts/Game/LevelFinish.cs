using Godot;
using ZilantGodot.Core;
using ZilantGodot.UI;

namespace ZilantGodot.Game;

/// <summary>Area2D в конце уровня. При касании игроком вызывает завершение уровня.</summary>
public partial class LevelFinish : Area2D
{
    [Export] public string RequiredLawId { get; set; } = string.Empty;
    /// <summary>Дополнительный обязательный предмет (например, «zachetka» на уровне 1).</summary>
    [Export] public string RequiredFactId { get; set; } = string.Empty;
    [Export] public string MissingFactMessage { get; set; } = "Чего-то не хватает.";
    private bool _finished;

    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
    }

    private void OnBodyEntered(Node2D body)
    {
        if (_finished || !body.IsInGroup("player"))
            return;

        if (!string.IsNullOrWhiteSpace(RequiredLawId) && !SaveSystem.Data.UnlockedLaws.Contains(RequiredLawId))
        {
            SfxManager.PlayDenied();
            SubtitleOverlay.ShowGlobal("Проход закрыт. Сначала восстанови научный закон у двери.", 3.0f);
            return;
        }

        if (!string.IsNullOrWhiteSpace(RequiredFactId) && !SaveSystem.Data.CollectedFacts.Contains(RequiredFactId))
        {
            SfxManager.PlayDenied();
            ZilantCompanion.Say(MissingFactMessage, 3.5f);
            return;
        }

        _finished = true;
        SfxManager.PlayFinish();
        CheckpointManager.Instance?.CompleteLevel();
    }
}
