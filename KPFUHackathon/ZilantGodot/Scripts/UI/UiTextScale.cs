using Godot;
using ZilantGodot.Core;

namespace ZilantGodot.UI;

/// <summary>Применяет пользовательский масштаб ко всему тексту интерфейса, сохраняя исходные размеры заголовков.</summary>
public static class UiTextScale
{
    private static readonly StringName BaseSizeMeta = "_zilant_base_font_size";

    public static void ApplyTo(Node root)
    {
        ApplyRecursive(root);
    }

    private static void ApplyRecursive(Node node)
    {
        if (node is Label or Button or LineEdit or RichTextLabel)
        {
            var control = (Control)node;
            if (!control.HasMeta(BaseSizeMeta))
                control.SetMeta(BaseSizeMeta, control.GetThemeFontSize("font_size"));

            int baseSize = control.GetMeta(BaseSizeMeta).AsInt32();
            control.AddThemeFontSizeOverride("font_size", Mathf.Max(9, Mathf.RoundToInt(baseSize * GameSettings.TextScale)));
        }

        foreach (Node child in node.GetChildren())
            ApplyRecursive(child);
    }
}
