using Godot;

namespace ZilantGodot.Game;

/// <summary>
/// Вертикальный фон уровня 1: квадратная картинка 640×640 медленно «прокручивается» за подъёмом —
/// внизу видны полки, наверху купол с Луной.
/// </summary>
public partial class VerticalBackdrop : Sprite2D
{
    [Export] public float LevelHeight { get; set; } = 2400f;

    public override void _Process(double delta)
    {
        Camera2D? camera = GetViewport().GetCamera2D();
        if (camera == null || Texture == null)
            return;

        Vector2 center = camera.GetScreenCenterPosition();
        float textureHeight = Texture.GetHeight();
        float screenTop = center.Y - 180f;
        float t = Mathf.Clamp(screenTop / Mathf.Max(1f, LevelHeight - 360f), 0f, 1f);
        float top = screenTop - t * (textureHeight - 360f);
        Position = new Vector2(center.X, top + textureHeight / 2f);
    }
}
