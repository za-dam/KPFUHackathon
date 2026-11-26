using Godot;

namespace ZilantGodot.Core;

/// <summary>
/// Переходы между сценами. В Godot вместо Build Index используются пути к .tscn.
/// Индексы уровней остаются нулевыми: 0 = первый уровень, 1 = второй и т.д.
/// </summary>
public static class GameSession
{
    public static readonly string[] LevelScenes =
    {
        "res://Scenes/Levels/Level1.tscn",
        "res://Scenes/Levels/Level2.tscn",
        "res://Scenes/Levels/Level3.tscn"
    };

    public static bool StartFromCheckpoint { get; private set; }
    public static int CurrentLevel { get; private set; }
    public static int LevelCount => LevelScenes.Length;

    public static void SetCurrentLevel(int index)
    {
        CurrentLevel = Mathf.Clamp(index, 0, LevelCount - 1);
    }

    public static void LoadLevel(int levelIndex, bool fromCheckpoint)
    {
        if (levelIndex < 0 || levelIndex >= LevelCount)
        {
            GD.PushError($"Неизвестный индекс уровня: {levelIndex}");
            return;
        }

        CurrentLevel = levelIndex;
        StartFromCheckpoint = fromCheckpoint;

        if (!fromCheckpoint)
        {
            LevelProgress progress = SaveSystem.Data.GetLevel(levelIndex);
            progress.CheckpointIndex = -1;
            SaveSystem.Save();
        }

        SceneTree tree = (SceneTree)Engine.GetMainLoop();
        tree.Paused = false;
        Error error = tree.ChangeSceneToFile(LevelScenes[levelIndex]);
        if (error != Error.Ok)
            GD.PushError($"Не удалось открыть уровень {levelIndex + 1}: {error}");
    }

    public static void LoadMenu()
    {
        SceneTree tree = (SceneTree)Engine.GetMainLoop();
        tree.Paused = false;
        StartFromCheckpoint = false;
        tree.ChangeSceneToFile("res://Scenes/MainMenu.tscn");
    }

    public static void LoadNextLevelOrMenu()
    {
        int next = CurrentLevel + 1;
        if (next < LevelCount)
            LoadLevel(next, fromCheckpoint: false);
        else
            LoadMenu();
    }
}
