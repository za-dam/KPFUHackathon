using Godot;

namespace ZilantGodot.Game;

/// <summary>
/// Единая точка воспроизведения SFX. Звуки и музыка лежат в res://Audio (синтезированы скриптом Audio/make_sfx.py);
/// если файл ещё не положен в папку, игра продолжит работать без звуковой ошибки.
/// </summary>
public partial class SfxManager : Node
{
    private static SfxManager? _instance;
    private readonly Dictionary<string, AudioStreamPlayer> _players = new();

    private static readonly Dictionary<string, string> Paths = new()
    {
        ["ui"] = "res://Audio/ui_click.wav",
        ["jump"] = "res://Audio/jump.wav",
        ["pickup"] = "res://Audio/pickup.wav",
        ["resonance"] = "res://Audio/resonance.wav",
        ["dragon"] = "res://Audio/dragon_wing.wav",
        ["death"] = "res://Audio/death.wav",
        ["discover"] = "res://Audio/discover.wav",
        ["step"] = "res://Audio/step.wav",
        ["land"] = "res://Audio/land.wav",
        ["checkpoint"] = "res://Audio/checkpoint.wav",
        ["denied"] = "res://Audio/denied.wav",
        ["gravity"] = "res://Audio/gravity.wav",
        ["portal"] = "res://Audio/portal.wav",
        ["zilant"] = "res://Audio/zilant.wav",
        ["pause"] = "res://Audio/pause.wav",
        ["finish"] = "res://Audio/finish.wav",
        ["stamp"] = "res://Audio/stamp.wav"
    };

    private static readonly Dictionary<string, float> Volumes = new()
    {
        ["dragon"] = -8f,
        ["step"] = -18f,
        ["land"] = -10f,
        ["zilant"] = -12f,
        ["pause"] = -6f
    };

    /// <summary>Фоновая музыка сцены (зацикливается). Пустая строка — без музыки.</summary>
    public string MusicPath { get; set; } = "res://Audio/music_menu.wav";

    public override void _Ready()
    {
        _instance = this;
        ProcessMode = ProcessModeEnum.Always;
        foreach ((string name, string path) in Paths)
        {
            if (!ResourceLoader.Exists(path))
                continue;

            var player = new AudioStreamPlayer
            {
                Name = $"Sfx_{name}",
                Stream = GD.Load<AudioStream>(path),
                VolumeDb = Volumes.TryGetValue(name, out float volume) ? volume : -3f
            };
            AddChild(player);
            _players[name] = player;
        }

        if (!string.IsNullOrEmpty(MusicPath) && ResourceLoader.Exists(MusicPath))
        {
            var music = new AudioStreamPlayer
            {
                Name = "Music",
                Stream = GD.Load<AudioStream>(MusicPath),
                VolumeDb = -13f
            };
            AddChild(music);
            music.Finished += () => music.Play();
            music.Play();
        }
    }

    public override void _ExitTree()
    {
        if (_instance == this)
            _instance = null;
    }

    public static void Play(string name)
    {
        if (_instance == null || !_instance._players.TryGetValue(name, out AudioStreamPlayer? player))
            return;
        player.Play();
    }

    public static void PlayUi() => Play("ui");
    public static void PlayJump() => Play("jump");
    public static void PlayPickup() => Play("pickup");
    public static void PlayResonance() => Play("resonance");
    public static void PlayDragon() => Play("dragon");
    public static void PlayDeath() => Play("death");
    public static void PlayDiscover() => Play("discover");
    public static void PlayStep() => Play("step");
    public static void PlayLand() => Play("land");
    public static void PlayCheckpoint() => Play("checkpoint");
    public static void PlayDenied() => Play("denied");
    public static void PlayGravity() => Play("gravity");
    public static void PlayPortal() => Play("portal");
    public static void PlayZilant() => Play("zilant");
    public static void PlayPause() => Play("pause");
    public static void PlayFinish() => Play("finish");
    public static void PlayStamp() => Play("stamp");
}
