using Godot;
using ZilantGodot.Core;
using ZilantGodot.UI;

namespace ZilantGodot.Game;

/// <summary>
/// Интерактивная дверь-проверка закона. Войдите в область и нажмите E.
/// Требуемые факты должны быть собраны до ответа.
/// </summary>
public partial class LawDoor : Area2D
{
    [Export] public string LawId { get; set; } = "law_01";
    [Export] public string Prompt { get; set; } = "Какая формулировка соответствует собранным уликам?";
    [Export] public Godot.Collections.Array<string> Answers { get; set; } = new()
    {
        "Формулировка A",
        "Формулировка B",
        "Формулировка C"
    };
    [Export] public int CorrectAnswerIndex { get; set; }
    [Export] public Godot.Collections.Array<string> RequiredFactIds { get; set; } = new();
    [Export] public string DiscoveryTitle { get; set; } = "Открытие";
    [Export] public string Scientist { get; set; } = "Учёный";
    [Export] public string LawText { get; set; } = "Формулировка научного закона.";
    [Export] public string ScientificFact { get; set; } = "Проверенный факт.";
    [Export] public string SourceReference { get; set; } = "Ссылка на источник";

    private PlayerController? _player;
    private bool _solved;

    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
        BodyExited += OnBodyExited;
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body is PlayerController player)
        {
            _player = player;
            _player.InteractPressed += TryOpen;
            SubtitleOverlay.ShowGlobal("Нажми E, чтобы проверить формулировку закона", 3.0f);
        }
    }

    public override void _ExitTree()
    {
        if (_player != null && GodotObject.IsInstanceValid(_player))
            _player.InteractPressed -= TryOpen;
    }

    private void OnBodyExited(Node2D body)
    {
        if (body is PlayerController player && _player == player)
        {
            _player.InteractPressed -= TryOpen;
            _player = null;
        }
    }

    private void TryOpen()
    {
        if (_solved)
            return;

        string[] missing = RequiredFactIds
            .Where(fact => !SaveSystem.Data.CollectedFacts.Contains(fact))
            .ToArray();

        if (missing.Length > 0)
        {
            SfxManager.PlayDenied();
            ZilantCompanion.Say($"Рано! Не хватает записок: {missing.Length}. Они разбросаны по уровню.", 3.5f);
            return;
        }

        var overlay = GetTree().GetFirstNodeInGroup("law_question_overlay") as LawQuestionOverlay;
        if (overlay == null)
        {
            GD.PushWarning("LawDoor: в уровень не добавлен LawQuestionOverlay.");
            return;
        }

        overlay.ShowQuestion(Prompt, Answers.ToArray(), OnAnswer);
    }

    private void OnAnswer(int selected)
    {
        if (selected != CorrectAnswerIndex)
        {
            SfxManager.PlayDenied();
            ZilantCompanion.OnWrongAnswer();
            return;
        }

        _solved = true;
        SfxManager.PlayDiscover();
        if (!SaveSystem.Data.UnlockedLaws.Contains(LawId))
            SaveSystem.Data.UnlockedLaws.Add(LawId);
        SaveSystem.Save();

        if (LawId == "surface_gravity")
            GravityService.UnlockToggle();
        else if (LawId == "electron_paramagnetic_resonance")
            ResonatorSystem.SetUnlocked(SaveSystem.Data.HasResonator);

        var card = GetTree().GetFirstNodeInGroup("discovery_card_overlay") as DiscoveryCardOverlay;
        card?.ShowCard(DiscoveryTitle, Scientist, LawText, ScientificFact, SourceReference);

        ZilantCompanion.Say("Закон восстановлен! Пространство стабилизируется.", 3.5f);
        QueueFree();
    }
}
