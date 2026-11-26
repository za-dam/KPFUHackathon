using Godot;
using ZilantGodot.Core;
using ZilantGodot.UI;

namespace ZilantGodot.Game;

/// <summary>
/// Сборка трёх уровней из спрайтов кодом.
/// Уровень 1 — подъём к куполу обсерватории (камера только вверх), уровень 2 — автобег по главному зданию КФУ
/// с порталами гравитации, уровень 3 — Казанка и Кремль с двумя путями и резонансными платформами.
/// Зилант сопровождает героя на всех уровнях.
/// </summary>
public partial class PrototypeLevel : Node2D
{
    [Export] public int LevelIndex { get; set; }

    // Размеры уровней
    private const float L1Height = 2400f;
    private const float L2Width = 5700f;
    private const float L3Width = 4300f;

    private float _worldWidth = 640f;
    private float _worldHeight = 360f;
    private Marker2D? _levelStartMarker;
    private string _zilantIntro = string.Empty;
    private string[] _zilantHints = Array.Empty<string>();

    public override void _Ready()
    {
        KeyBindings.Initialize();
        GameSession.SetCurrentLevel(LevelIndex);

        if (LevelIndex == 0 && !GameSession.StartFromCheckpoint)
            RunStats.Reset();

        if (LevelIndex == 0)
            BuildObservatory();
        else if (LevelIndex == 1)
            BuildKfu();
        else
            BuildKazanka();

        AddCommonSystems();
    }

    public override void _Process(double delta)
    {
        RunStats.PlaySeconds += delta;
    }

    // =====================================================================
    // УРОВЕНЬ 1 — Обсерватория Энгельгардта: подъём к куполу
    // =====================================================================
    private void BuildObservatory()
    {
        _worldWidth = 640f;
        _worldHeight = L1Height;
        GravityService.SetMoon();

        var backdrop = new VerticalBackdrop
        {
            Name = "Backdrop",
            Texture = GD.Load<Texture2D>("res://Assets/backgrounds/bg_level1_observatory_640x640.png"),
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
            LevelHeight = L1Height,
            Position = new Vector2(320, L1Height - 320),
            ZIndex = -100
        };
        AddChild(backdrop);

        CreatePlayer(new Vector2(96, L1Height - 70), moveSpeed: 150f, jumpVelocity: 240f, cameraOnlyUp: true);

        // Каменные стены по бокам с окнами
        AddSideWalls(L1Height);

        // Пол и зачётка на старте (широкий триггер — пропустить нельзя)
        AddFloor(new Vector2(320, L1Height - 18), 640, "wood");
        AddNote("zachetka", "Зачётка", "Зачётная книжка у тебя. Без неё зачёт не поставят!",
            new Vector2(176, L1Height - 52), "res://Assets/items/zachetka.png", new Vector2(28, 320));
        AddSpikes(new Vector2(512, L1Height - 44), 2);

        // Подъём: (x, верх платформы, тип, покачивание)
        float b = L1Height;
        AddJunk(300, b - 150, "book", true, 0.0f);
        AddJunk(450, b - 270, "crate", false, 0f);
        AddJunk(250, b - 390, "book", true, 1.0f);
        AddLedge(528, b - 390, 96);
        // Чекпоинт 0 — левый уступ
        AddLedge(144, b - 510, 160);
        AddCheckpoint(0, new Vector2(144, b - 510 - 34));

        AddJunk(330, b - 630, "globe", true, 0.5f);
        AddJunk(480, b - 630, "chair", false, 0f);
        AddJunk(200, b - 750, "book", true, 2.0f);        // центр — быстрее
        AddLedge(528, b - 750, 96);                         // у стены — надёжнее
        AddJunk(380, b - 870, "telescope", true, 1.4f);
        AddNote("l1_fact_newton", "Запись из журнала",
            "Сила притяжения зависит от масс тел и расстояния между ними.",
            new Vector2(380, b - 870 - 50));
        // Чекпоинт 1 — правый уступ
        AddLedge(496, b - 990, 160);
        AddCheckpoint(1, new Vector2(496, b - 990 - 34));

        AddJunk(300, b - 1110, "book", true, 0.3f);
        AddLedge(112, b - 1110, 96);
        AddJunk(180, b - 1230, "crate", false, 0f);
        AddJunk(430, b - 1230, "bookshelf", false, 0f);
        AddSpikes(new Vector2(430, b - 1230 - 8), 1);
        AddJunk(320, b - 1350, "book", true, 2.6f, fast: true);
        // Чекпоинт 2 — левый уступ
        AddLedge(144, b - 1470, 160);
        AddCheckpoint(2, new Vector2(144, b - 1470 - 34));

        AddJunk(300, b - 1590, "chair", false, 0f);
        AddJunk(470, b - 1590, "book", true, 0.8f);
        AddJunk(200, b - 1710, "globe", true, 1.7f);
        AddJunk(420, b - 1710, "telescope", true, 0.2f);
        AddNote("l1_fact_moon", "Записка астронома",
            "На поверхности Луны ускорение свободного падения примерно 1,62 м/с² — около одной шестой земного.",
            new Vector2(420, b - 1710 - 50));
        AddJunk(320, b - 1830, "book", true, 1.1f, fast: true);
        // Чекпоинт 3 — правый уступ под галереей
        AddLedge(496, b - 1950, 160);
        AddCheckpoint(3, new Vector2(496, b - 1950 - 34));
        AddJunk(480, b - 2070, "book", true, 0.6f);

        // Галерея под куполом: дверь закона и выход
        float galleryTop = b - 2190;
        AddFloor(new Vector2(232, galleryTop + 18), 336, "stone");
        AddLawDoor(
            "newton_gravitation",
            new Vector2(270, galleryTop - 46),
            "Выбери верную формулировку закона всемирного тяготения.",
            new[]
            {
                "Сила притяжения не зависит от расстояния между телами.",
                "Сила притяжения пропорциональна произведению масс и обратно пропорциональна квадрату расстояния.",
                "Гравитация действует только на тела с одинаковой массой."
            },
            1,
            new[] { "l1_fact_newton", "l1_fact_moon" },
            "Закон всемирного тяготения",
            "Исаак Ньютон",
            "F = G · m₁m₂ / r²",
            "У поверхности Луны ускорение свободного падения приблизительно 1,62 м/с².",
            "NASA Moon Fact Sheet: https://nssdc.gsfc.nasa.gov/planetary/factsheet/moonfact.html; Newton, Principia (1687)");
        AddExitDoor(new Vector2(110, galleryTop - 46), "newton_gravitation", "zachetka",
            "Без зачётки дальше не пущу! Она лежала внизу, на старте.");

        // Падающий мусор (сломанная гравитация роняет вещи с полок)
        AddFalling("falling_book", 300, b - 1000, 650, 0.0f, 1.6f);
        AddFalling("glass_shards", 420, b - 1400, 700, 1.1f, 1.8f);
        AddFalling("gear", 250, b - 1900, 600, 0.5f, 1.4f);
        AddFalling("telescope_debris", 360, b - 2300, 700, 2.0f, 2.0f);
        AddFalling("falling_book", 200, b - 650, 400, 0.8f, 1.2f);
        AddFalling("glass_shards", 470, b - 2350, 500, 0.3f, 1.5f);

        AddZilantLine("Видишь купол? Нам туда. Записки лежат на центральных предметах, у стен путь надёжнее.",
            new Vector2(320, b - 540), new Vector2(512, 40));
        AddZilantLine("Осторожно, сверху сыплются вещи! Выжди момент и прыгай.",
            new Vector2(320, b - 1020), new Vector2(512, 40));
        AddZilantLine("Почти у купола! Вспомни обе записки, прежде чем отвечать у двери.",
            new Vector2(320, b - 1990), new Vector2(512, 40));

        AddBackgroundDust(new Vector2(320, L1Height / 2f));

        _zilantIntro = "Я Зилант, хранитель Казани. Законы сломались: в обсерватории всё падает, как на Луне! " +
                       "A/D — идти, пробел — прыгать. Возьми зачётку и лезь к куполу. Вниз не падай — камера не вернётся.";
        _zilantHints = new[]
        {
            "Лунная гравитация: прыжок высокий и медленный. Отталкивайся раньше, чем кажется.",
            "Предметы качаются. Прыгай, когда платформа идёт к тебе.",
            "Падающий мусор летит по одним и тем же линиям. Подожди, пока он пролетит."
        };
    }

    // =====================================================================
    // УРОВЕНЬ 2 — Главное здание КФУ: автобег с порталами гравитации
    // =====================================================================
    private void BuildKfu()
    {
        _worldWidth = L2Width;
        _worldHeight = 360f;
        GravityService.SetEarth();

        AddParallaxLayer("res://Assets/backgrounds/bg_level2_kfu_main_building_640x360.png", 0.7f, -100, 1f);
        AddParallaxLayer("res://Assets/backgrounds/parallax_level2_columns_640x360.png", 0.35f, -95, 0.85f);

        var player = CreatePlayer(new Vector2(80, 290), moveSpeed: 170f, jumpVelocity: 420f);
        player.AutoRun = true;
        player.AutoRunStopX = 4880f;

        // Потолок коридора (в лунных зонах герой упирается в него головой)
        AddFloor(new Vector2(L2Width / 2f, 8), (int)L2Width, "stone");

        // Пол с разрывами
        AddFloorSpan(0, 1150);
        AddFloorSpan(1260, 3420);
        AddFloorSpan(3530, 4040);
        AddFloorSpan(4380, 5240);
        AddFloorSpan(5460, L2Width);
        AddDeathZone(new Vector2(L2Width / 2f, 430), (int)L2Width);

        // --- Земная секция 1
        AddCheckpoint(0, new Vector2(90, 290), respawnGravity: 1);
        AddSpikes(new Vector2(480, 318), 1);
        AddSpikes(new Vector2(720, 318), 2);
        AddSpikes(new Vector2(950, 318), 1);
        AddJunk(1080, 294, "crate", false, 0f);
        AddNote("l2_fact_mass", "Конспект по физике",
            "Ускорение свободного падения у поверхности небесного тела определяется его массой и радиусом: g = GM/R².",
            new Vector2(1320, 296), tallTrigger: true);

        // --- Лунная секция 1: длинное поле шипов
        AddPortal(1420, moon: true);
        AddCheckpoint(1, new Vector2(1470, 290), respawnGravity: 2);
        AddSpikes(new Vector2(1700, 318), 11);
        AddSpikes(new Vector2(2300, 318), 1);
        AddZilantLine("Синий портал — лунная гравитация! Прыгай у самого края шипов: полёт будет долгим.", new Vector2(1440, 290));

        // --- Земная секция 2: ритм шипов и обходной верхний путь
        AddPortal(2480, moon: false);
        AddCheckpoint(2, new Vector2(2530, 290), respawnGravity: 1);
        AddJunk(2860, 294, "crate", false, 0f);
        // Верхний путь — сплошной ряд книг; нижний — одиночные шипы, через них прыжок «упирается» в книги
        for (int i = 0; i < 5; i++)
            AddStaticPlatform(new Vector2(2962 + 64 * i, 222), new Vector2(64, 16), "res://Assets/platforms/book_big.png");
        AddSpikes(new Vector2(3000, 318), 1);
        AddSpikes(new Vector2(3140, 318), 1);
        AddZilantLine("Видишь книги наверху? Запрыгни с ящика — верхний путь идёт над шипами.", new Vector2(2700, 290));
        AddNote("l2_fact_moon", "Заметка на полях",
            "На Луне g примерно в 6 раз меньше земного. Переключение режимов в игре — условная модель изменения поля.",
            new Vector2(3700, 296), tallTrigger: true);
        AddJunk(3800, 294, "crate", false, 0f);
        AddJunk(3864, 294, "crate", false, 0f);
        AddJunk(3864, 262, "crate", false, 0f);

        // --- Лунная секция 2: большая пропасть
        AddPortal(3920, moon: true);
        AddCheckpoint(3, new Vector2(3970, 290), respawnGravity: 2);
        AddZilantLine("Впереди провал! На Луне его можно перелететь — прыгай с самого края.", new Vector2(3940, 290));

        // --- Возврат земной гравитации и конец автобега
        AddPortal(4600, moon: false);
        AddCheckpoint(4, new Vector2(4700, 290), respawnGravity: 1);
        AddZilantLine("Уф, коридор кончился, дальше идём сами. Лаборатория Завойского рядом — сначала ответь у двери.",
            new Vector2(4890, 290));

        // --- Лаборатория: дверь закона, разрыв на переключатель Q, резонатор
        AddLawDoor(
            "surface_gravity",
            new Vector2(5080, 280),
            "От чего зависит ускорение свободного падения у поверхности планеты?",
            new[]
            {
                "Только от температуры поверхности.",
                "От массы тела и радиуса небесного тела.",
                "Только от скорости вращения планеты."
            },
            1,
            new[] { "l2_fact_mass", "l2_fact_moon" },
            "Ускорение свободного падения",
            "Исаак Ньютон (классическая механика)",
            "g = GM / R²",
            "Значение g зависит от массы небесного тела и расстояния до его центра.",
            "https://nssdc.gsfc.nasa.gov/planetary/factsheet/moonfact.html; NASA Earth Fact Sheet: https://nssdc.gsfc.nasa.gov/planetary/factsheet/earthfact.html");
        AddZilantLine("Теперь Q переключает гравитацию. На Земле этот разрыв не перепрыгнуть — включи Луну!",
            new Vector2(5180, 290));
        AddResonatorPickup(new Vector2(5560, 292));
        AddLevelFinish(new Vector2(5650, 292), "surface_gravity");

        AddBackgroundDust(new Vector2(320, 180));

        _zilantIntro = "Главное здание КФУ! Коридоры сами несут тебя вперёд — только прыгай. " +
                       "Синий портал включает лунную гравитацию, красный — земную.";
        _zilantHints = new[]
        {
            "На Земле прыжок короткий: отталкивайся прямо перед шипами.",
            "В лунной зоне полёт долгий. Прыгай у самого края и не бойся потолка.",
            "Не успеваешь? В настройках есть пониженная сложность."
        };
    }

    // =====================================================================
    // УРОВЕНЬ 3 — Казанка и Кремль: два пути и резонансные мосты
    // =====================================================================
    private void BuildKazanka()
    {
        _worldWidth = L3Width;
        _worldHeight = 360f;
        GravityService.SetEarth();

        AddParallaxLayer("res://Assets/backgrounds/bg_level3_kazanka_kremlin_640x360.png", 0.75f, -100, 1f);

        CreatePlayer(new Vector2(72, 290), moveSpeed: 180f, jumpVelocity: 400f);

        // Вода Казанки внизу всего уровня — падение смертельно
        AddWater(L3Width);

        // --- Старт на набережной: записки и дверь ЭПР
        AddFloorSpan(0, 430);
        AddNote("l3_fact_epr", "Лабораторная запись",
            "В магнитном поле неспаренные электронные спины резонансно поглощают электромагнитное излучение подходящей частоты.",
            new Vector2(130, 296));
        AddNote("l3_fact_zavoisky", "Архив КФУ",
            "Евгений Завойский открыл электронный парамагнитный резонанс в Казани в 1944 году.",
            new Vector2(210, 296));
        AddLawDoor(
            "electron_paramagnetic_resonance",
            new Vector2(340, 280),
            "Какое описание соответствует электронному парамагнитному резонансу?",
            new[]
            {
                "Резонансное поглощение энергии электромагнитного поля неспаренными электронными спинами в магнитном поле.",
                "Изменение гравитационного поля с помощью звуковых волн.",
                "Самопроизвольное превращение одного химического элемента в другой."
            },
            0,
            new[] { "l3_fact_epr", "l3_fact_zavoisky" },
            "Электронный парамагнитный резонанс",
            "Евгений Завойский",
            "Резонансное поглощение энергии электромагнитного поля неспаренными электронными спинами в магнитном поле.",
            "Открытие было сделано в Казани в 1944 году.",
            "KFU: https://eng.kpfu.ru/bez-rubriki/scientific-regiment-yevgeny-zavoisky-discovers-electron-paramagnetic-resonance/");

        // --- Секция A: первый резонансный мост
        int[] seqA = { 1, 1, 2, 2, 3, 1, 2 };
        for (int i = 0; i < seqA.Length; i++)
        {
            bool moving = i == 2 || i == 4 || i == 6;
            AddResonancePlatform(seqA[i], new Vector2(520 + i * 140, i % 2 == 0 ? 284 : 268),
                moving ? new Vector2(0, 22) : Vector2.Zero, i * 0.9f);
        }

        // --- Остров 1 и развилка
        AddFloorSpan(1440, 1640);
        AddCheckpoint(0, new Vector2(1500, 290));
        AddZilantLine("Развилка! Верхом по мосту короче, но сыплются кирпичи. Внизу — платформы у самой воды, частоту менять часто.",
            new Vector2(1520, 290));

        // Верхний путь: ступени и мост
        AddFloor(new Vector2(1680, 268), 64, "stone");   // ступень 1 (верх 250), за краем острова
        AddFloor(new Vector2(1590, 208), 64, "stone");   // ступень 2 (верх 190), над островом
        foreach (var (from, to) in new[] { (1700f, 1840f), (1920f, 2060f), (2140f, 2280f), (2360f, 2640f) })
            AddFloor(new Vector2((from + to) / 2f, 148), (int)(to - from), "stone");   // мост (верх 130)
        AddFalling("falling_brick", 1880, -40, 420, 0.0f, 1.3f, speed: 170f);
        AddFalling("falling_brick", 2100, -40, 420, 0.7f, 1.3f, speed: 170f);
        AddFalling("falling_brick", 2320, -40, 420, 1.4f, 1.3f, speed: 170f);
        AddFalling("falling_brick", 2500, -40, 420, 0.4f, 1.1f, speed: 170f);

        // Нижний путь: платформы у воды, двигаются по горизонтали
        int[] seqB = { 2, 3, 1, 2, 3, 1, 2, 3 };
        for (int i = 0; i < seqB.Length; i++)
        {
            bool moving = i % 3 == 1;
            AddResonancePlatform(seqB[i], new Vector2(1760 + i * 125, 324),
                moving ? new Vector2(26, 0) : Vector2.Zero, i * 1.3f);
        }

        // --- Остров 2
        AddFloorSpan(2650, 2900);
        AddCheckpoint(1, new Vector2(2760, 290));
        AddZilantLine("Последний мост: частоты чередуются. Переключай 1-2-3 прямо в прыжке, до приземления!",
            new Vector2(2780, 290));

        // --- Секция C: смена частоты в прыжке
        int[] seqC = { 1, 2, 3, 1, 2, 3, 1 };
        for (int i = 0; i < seqC.Length; i++)
        {
            bool moving = i % 2 == 1;
            AddResonancePlatform(seqC[i], new Vector2(2990 + i * 140, 280),
                moving ? new Vector2(0, 20) : Vector2.Zero, i * 0.7f);
        }
        AddFalling("falling_brick", 3200, -40, 360, 0.2f, 1.6f, speed: 160f);
        AddFalling("falling_brick", 3480, -40, 360, 1.0f, 1.6f, speed: 160f);

        // --- Финиш у Кремля
        AddFloorSpan(3900, L3Width);
        AddCheckpoint(2, new Vector2(3960, 290));
        AddDragonSoundTrigger(new Vector2(4050, 260));
        AddLevelFinish(new Vector2(4250, 292), "electron_paramagnetic_resonance");

        AddBackgroundDust(new Vector2(320, 180));

        _zilantIntro = "Мы у Казанки! Видишь Кремль и башню Сююмбике? Мосты держатся только на своей частоте. " +
                       "Сначала собери записки о Завойском и ответь у двери — тогда резонатор заработает.";
        _zilantHints = new[]
        {
            "Цвет платформы = частота: 1 — красная, 2 — зелёная, 3 — синяя.",
            "Переключай частоту в прыжке, а не стоя на платформе — иначе она исчезнет под ногами.",
            "Кирпичи падают по очереди. Пробегай сразу после того, как один упал."
        };
    }

    // =====================================================================
    // Общие системы
    // =====================================================================
    private void AddCommonSystems()
    {
        var manager = new CheckpointManager
        {
            Name = "CheckpointManager",
            PlayerPath = new NodePath("../Player"),
            LevelStart = _levelStartMarker
        };
        AddChild(manager);

        AddChild(new SfxManager { MusicPath = $"res://Audio/music_level{LevelIndex + 1}.wav" });
        AddChild(new SubtitleOverlay());
        AddChild(new LawQuestionOverlay());
        AddChild(new DiscoveryCardOverlay());
        AddChild(new PauseMenuController());
        if (LevelIndex == GameSession.LevelCount - 1)
            AddChild(new FinalEndingOverlay());

        if (LevelIndex == 0)
        {
            AddChild(new GravityController { StartInMoonMode = true, AllowToggle = false });
        }
        else if (LevelIndex == 1)
        {
            AddChild(new GravityController { StartInMoonMode = false, AllowToggle = true });
        }
        else
        {
            AddChild(new GravityController { StartInMoonMode = false, AllowToggle = false });
            AddChild(new ResonatorController());
        }

        // Зилант добавляется последним: менеджер чекпоинтов и субтитры уже готовы.
        AddChild(new ZilantCompanion
        {
            Name = "ZilantCompanion",
            IntroLine = _zilantIntro,
            DeathHints = _zilantHints
        });
    }

    // =====================================================================
    // Строительные блоки
    // =====================================================================
    private void AddParallaxLayer(string path, float factor, int zIndex, float alpha)
    {
        var layer = new ParallaxFollow { Name = "Parallax_" + zIndex, Factor = factor, ZIndex = zIndex };
        Texture2D texture = GD.Load<Texture2D>(path);
        float span = (_worldWidth - 640f) * (1f - factor) + 640f;
        int count = Mathf.CeilToInt(span / 640f) + 1;
        for (int i = 0; i < count; i++)
        {
            layer.AddChild(new Sprite2D
            {
                Texture = texture,
                Position = new Vector2(320 + 640 * i, 180),
                TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
                Modulate = new Color(1, 1, 1, alpha)
            });
        }
        AddChild(layer);
    }

    private void AddBackgroundDust(Vector2 position)
    {
        if (LevelIndex == 0)
        {
            // На вертикальном уровне пыль просто висит в мире на нескольких высотах.
            for (int i = 0; i < 6; i++)
            {
                AddChild(new Sprite2D
                {
                    Texture = GD.Load<Texture2D>("res://Assets/backgrounds/parallax_dust_640x360.png"),
                    Position = new Vector2(320, 180 + i * 400),
                    TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
                    Modulate = new Color(1, 1, 1, 0.45f),
                    ZIndex = -90
                });
            }
            return;
        }

        var dust = new ParallaxFollow { Name = "Dust", Factor = 1f, ZIndex = -90 };
        dust.AddChild(new Sprite2D
        {
            Texture = GD.Load<Texture2D>("res://Assets/backgrounds/parallax_dust_640x360.png"),
            Position = position,
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
            Modulate = new Color(1, 1, 1, 0.5f)
        });
        AddChild(dust);
    }

    private PlayerController CreatePlayer(Vector2 position, float moveSpeed = 155f, float jumpVelocity = 335f,
        bool cameraOnlyUp = false)
    {
        var player = new PlayerController
        {
            Name = "Player",
            MoveSpeed = moveSpeed,
            JumpVelocity = jumpVelocity,
            CameraLimitRight = (int)_worldWidth,
            CameraLimitBottom = (int)_worldHeight,
            CameraOnlyUp = cameraOnlyUp,
            Position = position,
            ZIndex = 10
        };
        AddChild(player);

        _levelStartMarker = new Marker2D { Name = "LevelStart", Position = position };
        AddChild(_levelStartMarker);
        return player;
    }

    /// <summary>Пол от x0 до x1 с верхней кромкой на y = 326.</summary>
    private void AddFloorSpan(float x0, float x1)
    {
        AddFloor(new Vector2((x0 + x1) / 2f, 344), (int)(x1 - x0), "stone");
    }

    private void AddFloor(Vector2 center, int width, string material)
    {
        var floor = new StaticBody2D { Position = center, CollisionLayer = 1, CollisionMask = 1, ZIndex = 3 };
        floor.AddChild(new CollisionShape2D
        {
            Shape = new RectangleShape2D { Size = new Vector2(width, 36) }
        });
        AddChild(floor);

        string prefix = material == "wood" ? "res://Assets/tiles/floor_wood_" : "res://Assets/tiles/floor_stone_";
        Texture2D mid = GD.Load<Texture2D>(prefix + "mid.png");
        Texture2D left = GD.Load<Texture2D>(prefix + "left.png");
        Texture2D right = GD.Load<Texture2D>(prefix + "right.png");
        int count = Mathf.Max(1, Mathf.CeilToInt(width / 32f));
        for (int i = 0; i < count; i++)
        {
            Texture2D tile = count >= 3 && i == 0 ? left : count >= 3 && i == count - 1 ? right : mid;
            floor.AddChild(new Sprite2D
            {
                Texture = tile,
                Position = new Vector2(-width / 2f + 16 + 32 * i, -2),
                TextureFilter = CanvasItem.TextureFilterEnum.Nearest
            });
        }
    }

    /// <summary>Каменный уступ у стены на уровне 1. top — верхняя кромка.</summary>
    private void AddLedge(float centerX, float top, int width)
    {
        AddFloor(new Vector2(centerX, top + 18), width, "stone");
    }

    private void AddSideWalls(float height)
    {
        foreach (float wallX in new[] { 32f, 608f })
        {
            var wall = new StaticBody2D { Position = new Vector2(wallX, height / 2f), CollisionLayer = 1, CollisionMask = 1, ZIndex = 2 };
            wall.AddChild(new CollisionShape2D { Shape = new RectangleShape2D { Size = new Vector2(64, height) } });
            AddChild(wall);

            int rows = Mathf.CeilToInt(height / 32f);
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < 2; c++)
                {
                    int variant = (r * 7 + c * 3 + (int)wallX) % 11 == 0 ? 1 : (r % 17 == 5 ? 2 : 0);
                    AddChild(new Sprite2D
                    {
                        Texture = GD.Load<Texture2D>($"res://Assets/tiles/wall_stone_{variant}.png"),
                        Position = new Vector2(wallX - 16 + 32 * c, 16 + 32 * r),
                        TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
                        ZIndex = 2
                    });
                }
            }

            // Окна поверх стены
            for (float y = 260; y < height - 200; y += 380)
            {
                bool big = ((int)y / 380) % 2 == 0;
                AddChild(new Sprite2D
                {
                    Texture = GD.Load<Texture2D>(big
                        ? "res://Assets/tiles/window_2x2_stone.png"
                        : "res://Assets/tiles/window_2x1_stone.png"),
                    Position = new Vector2(wallX, y),
                    TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
                    ZIndex = 3
                });
            }
        }
    }

    /// <summary>Летающий предмет обсерватории. topY — верхняя кромка, по которой стоит герой.</summary>
    private void AddJunk(float x, float topY, string kind, bool sway, float phase, bool fast = false)
    {
        (string path, Vector2 size) = kind switch
        {
            "book" => ("res://Assets/platforms/book_big.png", new Vector2(64, 16)),
            "crate" => ("res://Assets/platforms/crate.png", new Vector2(32, 32)),
            "chair" => ("res://Assets/platforms/chair.png", new Vector2(28, 32)),
            "globe" => ("res://Assets/platforms/globe.png", new Vector2(28, 30)),
            "bookshelf" => ("res://Assets/platforms/bookshelf.png", new Vector2(64, 32)),
            "telescope" => ("res://Assets/platforms/telescope_part.png", new Vector2(60, 24)),
            _ => ("res://Assets/platforms/book_big.png", new Vector2(64, 16))
        };
        Vector2 center = new(x, topY + size.Y / 2f);

        if (!sway)
        {
            AddStaticPlatform(center, size, path);
            return;
        }

        AddChild(new SwayingPlatform
        {
            Name = $"Junk_{kind}_{(int)x}_{(int)topY}",
            TexturePath = path,
            BodySize = size,
            Position = center,
            Amplitude = fast ? new Vector2(46, 6) : new Vector2(18, 7),
            Speed = fast ? 1.6f : 1.0f,
            Phase = phase,
            Tilt = kind == "book" ? 0.05f : 0f
        });
    }

    private void AddStaticPlatform(Vector2 position, Vector2 size, string texturePath)
    {
        var platform = new StaticBody2D
        {
            Position = position,
            CollisionLayer = 1,
            CollisionMask = 1,
            ZIndex = 4
        };
        platform.AddChild(new CollisionShape2D { Shape = new RectangleShape2D { Size = size } });
        platform.AddChild(new Sprite2D
        {
            Texture = GD.Load<Texture2D>(texturePath),
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest
        });
        AddChild(platform);
    }

    /// <summary>Ряд шипов. position — центр первого шипа (спрайт 32×16).</summary>
    private void AddSpikes(Vector2 position, int count)
    {
        var zone = new DeathZone
        {
            Name = $"Spikes_{(int)position.X}_{(int)position.Y}",
            Position = position + new Vector2((count - 1) * 16f, 0),
            CollisionLayer = 0,
            CollisionMask = 1,
            Monitoring = true,
            ZIndex = 5
        };
        zone.AddChild(new CollisionShape2D
        {
            Shape = new RectangleShape2D { Size = new Vector2(count * 32 - 10, 10) },
            Position = new Vector2(0, 3)
        });
        Texture2D texture = GD.Load<Texture2D>("res://Assets/hazards/spikes.png");
        for (int i = 0; i < count; i++)
        {
            zone.AddChild(new Sprite2D
            {
                Texture = texture,
                Position = new Vector2(-(count - 1) * 16f + 32 * i, 0),
                TextureFilter = CanvasItem.TextureFilterEnum.Nearest
            });
        }
        AddChild(zone);
    }

    private void AddFalling(string sprite, float x, float startY, float distance, float delay, float pause, float speed = 130f)
    {
        Vector2 hitbox = sprite switch
        {
            "gear" => new Vector2(22, 22),
            "telescope_debris" => new Vector2(22, 22),
            "glass_shards" => new Vector2(26, 12),
            "falling_brick" => new Vector2(26, 10),
            _ => new Vector2(26, 10)
        };
        AddChild(new FallingHazard
        {
            Name = $"Falling_{sprite}_{(int)x}_{(int)startY}",
            TexturePath = $"res://Assets/hazards/{sprite}.png",
            Position = new Vector2(x, startY),
            FallDistance = distance,
            Delay = delay,
            Pause = pause,
            Speed = speed,
            HitboxSize = hitbox,
            Spin = sprite == "gear" ? 4f : 2f
        });
    }

    private void AddPortal(float x, bool moon)
    {
        AddChild(new GravityPortal
        {
            Name = $"Portal_{(moon ? "Moon" : "Earth")}_{(int)x}",
            Moon = moon,
            Position = new Vector2(x, 278)
        });
    }

    private void AddWater(float width)
    {
        var frames = new SpriteFrames();
        if (frames.HasAnimation("default"))
            frames.RemoveAnimation("default");
        frames.AddAnimation("wave");
        for (int i = 0; i < 3; i++)
            frames.AddFrame("wave", GD.Load<Texture2D>($"res://Assets/tiles/water_{i}.png"));
        frames.SetAnimationSpeed("wave", 3f);
        frames.SetAnimationLoop("wave", true);

        int count = Mathf.CeilToInt(width / 32f);
        for (int i = 0; i < count; i++)
        {
            var tile = new AnimatedSprite2D
            {
                SpriteFrames = frames,
                Animation = "wave",
                Position = new Vector2(16 + 32 * i, 348),
                TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
                ZIndex = 1
            };
            AddChild(tile);
            tile.Play("wave");
        }

        AddDeathZone(new Vector2(width / 2f, 352), (int)width);
    }

    private void AddCheckpoint(int id, Vector2 position, int respawnGravity = 0)
    {
        var checkpoint = new Checkpoint
        {
            Name = $"Checkpoint_{id}",
            Id = id,
            Position = position,
            RespawnGravity = respawnGravity,
            CollisionLayer = 0,
            CollisionMask = 1,
            Monitoring = true
        };
        checkpoint.AddChild(new CollisionShape2D
        {
            Shape = new RectangleShape2D { Size = new Vector2(34, 54) },
            Position = new Vector2(0, -8)
        });
        checkpoint.AddChild(new Sprite2D
        {
            Name = "Sprite2D",
            Texture = GD.Load<Texture2D>("res://Assets/props/checkpoint_off.png"),
            Position = new Vector2(0, 18),
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest
        });
        AddChild(checkpoint);
    }

    private void AddNote(string factId, string speaker, string text, Vector2 position,
        string texturePath = "res://Assets/items/note.png", Vector2? triggerSize = null, bool tallTrigger = false)
    {
        var note = new NotePickup
        {
            Name = $"Note_{factId}",
            FactId = factId,
            Speaker = speaker,
            Text = text,
            Position = position,
            CollisionLayer = 0,
            CollisionMask = 1,
            Monitoring = true,
            ZIndex = 6
        };

        Shape2D shape;
        if (triggerSize.HasValue)
            shape = new RectangleShape2D { Size = triggerSize.Value };
        else if (tallTrigger)
            shape = new RectangleShape2D { Size = new Vector2(30, 260) };
        else
            shape = new CircleShape2D { Radius = 22 };
        note.AddChild(new CollisionShape2D { Shape = shape });

        note.AddChild(new Sprite2D
        {
            Texture = GD.Load<Texture2D>(texturePath),
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest
        });
        AddChild(note);
    }

    /// <summary>Реплика Зиланта при входе героя в область.</summary>
    private void AddZilantLine(string dialogue, Vector2 position, Vector2? size = null)
    {
        var call = new PhoneCallTrigger
        {
            Speaker = "Зилант",
            Dialogue = dialogue,
            Duration = 5.5f,
            Position = position,
            CollisionLayer = 0,
            CollisionMask = 1,
            Monitoring = true
        };
        call.AddChild(new CollisionShape2D { Shape = new RectangleShape2D { Size = size ?? new Vector2(40, 300) } });
        AddChild(call);
    }

    private void AddLawDoor(
        string lawId,
        Vector2 position,
        string prompt,
        string[] answers,
        int correctIndex,
        string[] requiredFacts,
        string title,
        string scientist,
        string lawText,
        string fact,
        string source)
    {
        var door = new LawDoor
        {
            Name = $"LawDoor_{lawId}",
            LawId = lawId,
            Position = position,
            Prompt = prompt,
            Answers = ToGodotArray(answers),
            CorrectAnswerIndex = correctIndex,
            RequiredFactIds = ToGodotArray(requiredFacts),
            DiscoveryTitle = title,
            Scientist = scientist,
            LawText = lawText,
            ScientificFact = fact,
            SourceReference = source,
            CollisionLayer = 0,
            CollisionMask = 1,
            Monitoring = true,
            ZIndex = 5
        };
        door.AddChild(new CollisionShape2D { Shape = new RectangleShape2D { Size = new Vector2(64, 92) } });
        door.AddChild(new Sprite2D
        {
            Texture = GD.Load<Texture2D>("res://Assets/props/door_closed.png"),
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest
        });
        door.AddChild(new Sprite2D
        {
            Texture = GD.Load<Texture2D>("res://Assets/ui/prompt_press_E.png"),
            Position = new Vector2(0, -62),
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest
        });
        AddChild(door);
    }

    /// <summary>Открытая дверь выхода с уровня (уровень 1): требует закон и зачётку.</summary>
    private void AddExitDoor(Vector2 position, string requiredLawId, string requiredFactId, string missingMessage)
    {
        AddChild(new Sprite2D
        {
            Texture = GD.Load<Texture2D>("res://Assets/props/door_open.png"),
            Position = position,
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
            ZIndex = 5
        });
        var finish = new LevelFinish
        {
            Name = "LevelFinish",
            RequiredLawId = requiredLawId,
            RequiredFactId = requiredFactId,
            MissingFactMessage = missingMessage,
            Position = position,
            CollisionLayer = 0,
            CollisionMask = 1,
            Monitoring = true
        };
        finish.AddChild(new CollisionShape2D { Shape = new RectangleShape2D { Size = new Vector2(32, 92) } });
        AddChild(finish);
    }

    private void AddResonatorPickup(Vector2 position)
    {
        var pickup = new ResonatorPickup
        {
            Name = "ResonatorPickup",
            Position = position,
            CollisionLayer = 0,
            CollisionMask = 1,
            Monitoring = true,
            ZIndex = 6
        };
        pickup.AddChild(new CollisionShape2D { Shape = new CircleShape2D { Radius = 28 } });
        pickup.AddChild(new Sprite2D
        {
            Texture = GD.Load<Texture2D>("res://Assets/platforms/telescope_part.png"),
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest
        });
        AddChild(pickup);
    }

    private void AddDragonSoundTrigger(Vector2 position)
    {
        var trigger = new DragonSoundTrigger
        {
            Name = "DragonSoundTrigger",
            Position = position,
            CollisionLayer = 0,
            CollisionMask = 1,
            Monitoring = true
        };
        trigger.AddChild(new CollisionShape2D { Shape = new CircleShape2D { Radius = 130 } });
        AddChild(trigger);
    }

    private void AddLevelFinish(Vector2 position, string requiredLawId)
    {
        AddChild(new Sprite2D
        {
            Texture = GD.Load<Texture2D>("res://Assets/props/door_open.png"),
            Position = position + new Vector2(0, -14),
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
            ZIndex = 5
        });
        var finish = new LevelFinish
        {
            Name = "LevelFinish",
            RequiredLawId = requiredLawId,
            Position = position,
            CollisionLayer = 0,
            CollisionMask = 1,
            Monitoring = true
        };
        finish.AddChild(new CollisionShape2D { Shape = new RectangleShape2D { Size = new Vector2(32, 100) } });
        AddChild(finish);
    }

    private void AddDeathZone(Vector2 position, int width)
    {
        var zone = new DeathZone
        {
            Name = $"DeathZone_{(int)position.X}_{(int)position.Y}",
            Position = position,
            CollisionLayer = 0,
            CollisionMask = 1,
            Monitoring = true
        };
        zone.AddChild(new CollisionShape2D
        {
            Shape = new RectangleShape2D { Size = new Vector2(width, 30) }
        });
        AddChild(zone);
    }

    private void AddResonancePlatform(int frequency, Vector2 position, Vector2 amplitude, float phase)
    {
        var platform = new ResonancePlatform
        {
            Name = $"ResonancePlatform_{frequency}_{(int)position.X}_{(int)position.Y}",
            Frequency = frequency,
            Position = position,
            Amplitude = amplitude,
            MoveSpeed = 1.2f,
            Phase = phase,
            ZIndex = 4
        };
        AddChild(platform);
    }

    private static Godot.Collections.Array<string> ToGodotArray(IEnumerable<string> values)
    {
        var result = new Godot.Collections.Array<string>();
        foreach (string value in values)
            result.Add(value);
        return result;
    }
}
