using System.Text.Json;
using System.Text.Json.Serialization;
using Godot;

namespace ZilantGodot.Core;

/// <summary>Централизованная загрузка и запись прогресса в user://save.json.</summary>
public static class SaveSystem
{
    private static SaveData? _data;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.Never
    };

    private static string SavePath => ProjectSettings.GlobalizePath("user://save.json");

    public static SaveData Data
    {
        get
        {
            if (_data == null)
                Load();
            return _data!;
        }
    }

    public static void Load()
    {
        _data = null;
        try
        {
            if (File.Exists(SavePath))
            {
                string json = File.ReadAllText(SavePath);
                _data = JsonSerializer.Deserialize<SaveData>(json, JsonOptions);
            }
        }
        catch (Exception exception)
        {
            GD.PushWarning($"Не удалось прочитать сохранение: {exception.Message}");
        }

        _data ??= new SaveData();
        _data.TextScale = Mathf.Clamp(_data.TextScale, 0.8f, 1.6f);
    }

    public static void Save()
    {
        try
        {
            string? directory = Path.GetDirectoryName(SavePath);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            string json = JsonSerializer.Serialize(Data, JsonOptions);
            string tempPath = SavePath + ".tmp";
            File.WriteAllText(tempPath, json);
            File.Copy(tempPath, SavePath, overwrite: true);
            File.Delete(tempPath);
        }
        catch (Exception exception)
        {
            GD.PushError($"Не удалось сохранить игру: {exception.Message}");
        }
    }

    public static void DeleteAll()
    {
        _data = new SaveData();
        try
        {
            if (File.Exists(SavePath))
                File.Delete(SavePath);
        }
        catch (Exception exception)
        {
            GD.PushWarning($"Не удалось удалить сохранение: {exception.Message}");
        }

        KeyBindings.ApplyToInputMap();
    }
}
