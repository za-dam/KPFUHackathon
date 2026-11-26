namespace ZilantGodot.Core;

public sealed class LevelProgress
{
    public int LevelIndex { get; set; }
    public bool Completed { get; set; }
    /// <summary>-1 означает, что на уровне ещё нет активированного чекпоинта.</summary>
    public int CheckpointIndex { get; set; } = -1;
}

public sealed class BindingEntry
{
    public string Action { get; set; } = string.Empty;
    /// <summary>Имя значения Godot.Key, например A, Space или Escape.</summary>
    public string Key { get; set; } = string.Empty;
}

public sealed class SaveData
{
    public bool GameCompleted { get; set; }
    public bool SubtitlesEnabled { get; set; } = true;
    public bool EasyMode { get; set; }
    /// <summary>Множитель размера шрифта интерфейса и субтитров.</summary>
    public float TextScale { get; set; } = 1.0f;
    public bool HasResonator { get; set; }
    public List<LevelProgress> Levels { get; set; } = new();
    public List<BindingEntry> Bindings { get; set; } = new();
    public List<string> CollectedFacts { get; set; } = new();
    public List<string> UnlockedLaws { get; set; } = new();

    public LevelProgress GetLevel(int index)
    {
        var progress = Levels.FirstOrDefault(item => item.LevelIndex == index);
        if (progress != null)
            return progress;

        progress = new LevelProgress { LevelIndex = index };
        Levels.Add(progress);
        return progress;
    }
}
