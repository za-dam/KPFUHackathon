namespace ZilantGodot.Core;

/// <summary>Короткий доступ к пользовательским настройкам.</summary>
public static class GameSettings
{
    public static bool Subtitles => SaveSystem.Data.SubtitlesEnabled;
    public static bool EasyMode => SaveSystem.Data.EasyMode;
    public static float TextScale => SaveSystem.Data.TextScale;
}
