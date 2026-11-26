namespace ZilantGodot.Game;

/// <summary>Статистика прохождения для финального экрана.</summary>
public static class RunStats
{
    public static int Deaths { get; set; }
    public static double PlaySeconds { get; set; }

    public static void Reset()
    {
        Deaths = 0;
        PlaySeconds = 0;
    }

    public static string Format()
    {
        int total = (int)PlaySeconds;
        return $"Время: {total / 60:00}:{total % 60:00} · Падений: {Deaths}";
    }
}
