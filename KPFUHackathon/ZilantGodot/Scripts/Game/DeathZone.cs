using Godot;

namespace ZilantGodot.Game;

/// <summary>Опциональная зона смерти под уровнем или рядом с ловушками.</summary>
public partial class DeathZone : Area2D
{
    public override void _Ready() => BodyEntered += OnBodyEntered;

    private void OnBodyEntered(Node2D body)
    {
        if (body is PlayerController player)
            player.Die();
    }
}
