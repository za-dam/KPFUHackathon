namespace ZilantGodot.Game;

/// <summary>Состояние гравитации. Лунное ускорение — примерно 1,62/9,81 от земного.</summary>
public static class GravityService
{
    public const float EarthGravity = 1.0f;
    public const float MoonGravity = 1.62f / 9.81f;

    public static float Multiplier { get; private set; } = EarthGravity;
    public static bool IsMoonMode => Multiplier < 0.5f;
    public static bool ToggleUnlocked { get; private set; }
    public static event Action<float>? Changed;

    public static void SetEarth() => Set(EarthGravity);
    public static void SetMoon() => Set(MoonGravity);

    public static void Toggle()
    {
        if (ToggleUnlocked)
            Set(IsMoonMode ? EarthGravity : MoonGravity);
    }

    public static void UnlockToggle() => ToggleUnlocked = true;
    public static void LockToggle() => ToggleUnlocked = false;

    public static void Set(float multiplier)
    {
        Multiplier = Math.Clamp(multiplier, 0.05f, 2.0f);
        Changed?.Invoke(Multiplier);
    }
}
