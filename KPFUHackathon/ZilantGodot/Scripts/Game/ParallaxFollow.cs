using Godot;

namespace ZilantGodot.Game;

/// <summary>
/// Горизонтальный параллакс: слой смещается вслед за камерой с долей Factor
/// (0 — движется вместе с миром, 1 — приклеен к экрану).
/// </summary>
public partial class ParallaxFollow : Node2D
{
    [Export] public float Factor { get; set; } = 0.5f;

    public override void _Process(double delta)
    {
        Camera2D? camera = GetViewport().GetCamera2D();
        if (camera == null)
            return;

        Vector2 center = camera.GetScreenCenterPosition();
        Position = new Vector2((center.X - 320f) * Factor, Position.Y);
    }
}
