using Godot;
using ZilantGodot.UI;

namespace ZilantGodot.Game;

/// <summary>Телефонный звонок без NPC: игрок входит в область, после чего показывается реплика-субтитр.</summary>
public partial class PhoneCallTrigger : Area2D
{
    [Export] public string Speaker { get; set; } = "Телефон";
    [Export(PropertyHint.MultilineText)] public string Dialogue { get; set; } = "Проверка связи. Ты меня слышишь?";
    [Export] public float Duration { get; set; } = 5.0f;

    private bool _played;

    public override void _Ready() => BodyEntered += OnBodyEntered;

    private void OnBodyEntered(Node2D body)
    {
        if (_played || !body.IsInGroup("player"))
            return;

        _played = true;
        if (Speaker == "Зилант")
            SfxManager.PlayZilant();
        SubtitleOverlay.ShowGlobal($"{Speaker}: {Dialogue}", Duration);
    }
}
