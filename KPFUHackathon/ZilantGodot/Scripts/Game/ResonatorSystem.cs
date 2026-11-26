namespace ZilantGodot.Game;

/// <summary>Состояние резонатора. До открытия ЭПР ни одна из частотных платформ не имеет коллизии.</summary>
public static class ResonatorSystem
{
    public static int ActiveFrequency { get; private set; }
    public static bool IsUnlocked { get; private set; }
    public static event Action<int>? FrequencyChanged;

    public static void SetUnlocked(bool unlocked)
    {
        IsUnlocked = unlocked;
        ActiveFrequency = unlocked ? 1 : 0;
        FrequencyChanged?.Invoke(ActiveFrequency);
    }

    public static void SetFrequency(int frequency)
    {
        if (!IsUnlocked || frequency < 1 || frequency > 3 || frequency == ActiveFrequency)
            return;

        ActiveFrequency = frequency;
        FrequencyChanged?.Invoke(ActiveFrequency);
    }
}
