using Godot;
using ZilantGodot.Core;
using ZilantGodot.Game;

namespace ZilantGodot.UI;

/// <summary>
/// Меню строится из Control-элементов поверх фонового спрайта. Все панели создаются кодом,
/// поэтому их можно быстро переставить в редакторе, не меняя логику сохранений.
/// </summary>
public partial class MainMenuController : Control
{
	private Control _content = null!;
	private SettingsPanel? _settings;

	public override void _Ready()
	{
		KeyBindings.Initialize();
		AddChild(new SfxManager());
		BuildBackground();
		ShowHome();
	}

	private void BuildBackground()
	{
		var background = new TextureRect
		{
			Texture = GD.Load<Texture2D>("res://Assets/backgrounds/bg_menu_observatory_exterior_640x360.png"),
			ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
			StretchMode = TextureRect.StretchModeEnum.KeepAspectCovered,
			TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
			MouseFilter = Control.MouseFilterEnum.Ignore
		};
		background.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
		AddChild(background);

		var tint = new ColorRect
		{
			Color = new Color(0.04f, 0.03f, 0.07f, 0.47f),
			MouseFilter = Control.MouseFilterEnum.Ignore
		};
		tint.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
		AddChild(tint);

		_content = new Control { Name = "MenuContent" };
		_content.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
		AddChild(_content);
	}

	private void ShowHome()
	{
		ClearContent();
		VBoxContainer box = CreateCenteredBox(360);
		var brand = new HBoxContainer { Alignment = BoxContainer.AlignmentMode.Center };
		brand.AddChild(new TextureRect
		{
			Texture = GD.Load<Texture2D>("res://Assets/ui/zachetka_icon_hud.png"),
			CustomMinimumSize = new Vector2(32, 32),
			ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
			StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
			TextureFilter = CanvasItem.TextureFilterEnum.Nearest
		});
		var gameTitle = new Label
		{
			Text = "ЗИЛАНТ И СЛОМАННЫЕ ЗАКОНЫ",
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center,
			AutowrapMode = TextServer.AutowrapMode.WordSmart,
			Modulate = new Color(1f, 0.91f, 0.72f)
		};
		gameTitle.AddThemeFontSizeOverride("font_size", 23);
		brand.AddChild(gameTitle);
		box.AddChild(brand);
		box.AddChild(new Label
		{
			Text = "Научное приключение в Казани",
			HorizontalAlignment = HorizontalAlignment.Center,
			Modulate = new Color(1f, 0.9f, 0.72f)
		});

		AddMenuButton(box, "Начать игру", () => PlayLevel(0));
		AddMenuButton(box, "Выбор уровня", ShowLevels);
		AddMenuButton(box, "Настройки", ShowSettings);

		var extra = MakeButton("Экстра — научные данные", ShowExtra);
		bool unlocked = SaveSystem.Data.GameCompleted;
		extra.Disabled = !unlocked;
		box.AddChild(extra);

		AddMenuButton(box, "Об игре", ShowAbout);
		AddMenuButton(box, "Выход", () => GetTree().Quit());
		UiTextScale.ApplyTo(box);
		AnimateContent();
	}

	private void ShowLevels()
	{
		ClearContent();
		VBoxContainer box = CreateCenteredBox(420);
		AddTitle(box, "ВЫБОР УРОВНЯ", 22);

		string[] names =
		{
			"1. Обсерватория Энгельгардта — лунная гравитация",
			"2. Главное здание КФУ — переключение гравитации",
			"3. Казанка и Кремль — резонанс Завойского"
		};

		for (int i = 0; i < GameSession.LevelCount; i++)
		{
			int captured = i;
			LevelProgress progress = SaveSystem.Data.GetLevel(i);
			string status = progress.Completed ? "  ✓ пройден" : progress.CheckpointIndex >= 0 ? "  • есть чекпоинт" : string.Empty;
			Button levelButton = MakeButton(names[i] + status, () => PlayLevel(captured));
			bool available = i != 2 || SaveSystem.Data.HasResonator;
			levelButton.Disabled = !available;
			if (!available)
				levelButton.TooltipText = "Сначала получи резонатор на втором уровне.";
			box.AddChild(levelButton);
		}

		AddMenuButton(box, "Назад", ShowHome);
		UiTextScale.ApplyTo(box);
		AnimateContent();
	}

	private void ShowSettings()
	{
		ClearContent();
		var center = new CenterContainer();
		center.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
		_content.AddChild(center);

		_settings = new SettingsPanel
		{
			CustomMinimumSize = new Vector2(370, 320),
			SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
		};
		_settings.Closed += ShowHome;
		center.AddChild(_settings);
		UiTextScale.ApplyTo(_settings);
		AnimateContent();
	}

	private void ShowExtra()
	{
		if (!SaveSystem.Data.GameCompleted)
			return;

		ClearContent();
		VBoxContainer box = CreateCenteredBox(520);
		AddTitle(box, "ЭКСТРА: НАУЧНЫЕ ОТКРЫТИЯ", 21);
		AddFact(box, "01 · Исаак Ньютон", "Закон всемирного тяготения: два тела притягиваются с силой, пропорциональной произведению их масс и обратно пропорциональной квадрату расстояния. Источник: И. Ньютон, Philosophiae Naturalis Principia Mathematica (1687).");
		AddFact(box, "02 · Ускорение свободного падения", "У поверхности Земли g ≈ 9,81 м/с², у поверхности Луны g ≈ 1,62 м/с². В игре это различие задаёт высоту и длительность прыжка. Источники NASA: Earth Fact Sheet — https://nssdc.gsfc.nasa.gov/planetary/factsheet/earthfact.html; Moon Fact Sheet — https://nssdc.gsfc.nasa.gov/planetary/factsheet/moonfact.html");
		AddFact(box, "03 · Евгений Завойский", "Электронный парамагнитный резонанс (ЭПР) связан с резонансным поглощением электромагнитного излучения неспаренными электронными спинами в магнитном поле. Завойский наблюдал сигнал 21 января 1944 года в Казани. В игре частотные платформы — художественная модель, а не реальное действие ЭПР. Источник: КФУ — https://eng.kpfu.ru/bez-rubriki/scientific-regiment-yevgeny-zavoisky-discovers-electron-paramagnetic-resonance/");
		AddMenuButton(box, "Назад", ShowHome);
		UiTextScale.ApplyTo(box);
		AnimateContent();
	}

	private void ShowAbout()
	{
		ClearContent();
		VBoxContainer box = CreateCenteredBox(470);
		AddTitle(box, "ОБ ИГРЕ", 22);
		AddFact(box, "Зилант и сломанные законы", "2D-платформер о восстановлении физических законов в узнаваемых местах Казани. Научные сведения собраны в карточках открытий и во вкладке «Экстра».");
		AddFact(box, "Управление", "A / D — движение; Space — прыжок; E — взаимодействие; Q — смена гравитации на втором уровне; 1 / 2 / 3 — частоты резонатора на третьем уровне; Esc — пауза.");
		AddFact(box, "Где правда, а где вымысел", "Научные факты в записках и карточках — настоящие, с источниками во вкладке «Экстра». Художественный вымысел: «поломка» законов в Казани, говорящий Зилант, порталы гравитации и управление платформами через резонатор.");
		AddFact(box, "Авторы", "Бакулина Екатерина — капитан, гейм-дизайн, визуальный стиль\nНасибуллин Амир — звук, гейм-дизайн, визуальный стиль\nЗамалиев Данияр — программирование, тестирование\nМурадымов Фархад — программирование");
		AddFact(box, "Графика, звук и ИИ", "Графика, звуки и музыка сгенерированы с помощью ИИ (Claude) кодом по стилю и заданию команды. Полный список ИИ-инструментов и того, что ими сделано, — в README.");
		AddFact(box, "Источники", "• NASA Moon Fact Sheet — nssdc.gsfc.nasa.gov/planetary/factsheet/moonfact.html\n• NASA Earth Fact Sheet — nssdc.gsfc.nasa.gov/planetary/factsheet/earthfact.html\n• И. Ньютон, «Математические начала натуральной философии» (1687)\n• КФУ: Е. К. Завойский и открытие ЭПР — eng.kpfu.ru\n• Большая российская энциклопедия: «Завойский Евгений Константинович» — bigenc.ru\n• Газета КФУ: «Астрономической обсерватории им. В. П. Энгельгардта — 120 лет» — newspaper.kpfu.ru");
		AddFact(box, "Сделано на", "Godot Engine 4.3 (MIT), C#. Плагин command-terminal — 20milliliter, MIT.");
		AddMenuButton(box, "Назад", ShowHome);
		UiTextScale.ApplyTo(box);
		AnimateContent();
	}

	private void PlayLevel(int index)
	{
		LevelProgress progress = SaveSystem.Data.GetLevel(index);
		bool hasCheckpoint = !progress.Completed && progress.CheckpointIndex >= 0;
		if (!hasCheckpoint)
		{
			GameSession.LoadLevel(index, fromCheckpoint: false);
			return;
		}

		ShowCheckpointPrompt(index);
	}

	private void ShowCheckpointPrompt(int index)
	{
		ClearContent();
		VBoxContainer box = CreateCenteredBox(390);
		AddTitle(box, $"УРОВЕНЬ {index + 1}", 22);
		box.AddChild(new Label
		{
			Text = "Найдено сохранение на чекпоинте. Как продолжить?",
			HorizontalAlignment = HorizontalAlignment.Center,
			AutowrapMode = TextServer.AutowrapMode.WordSmart
		});
		AddMenuButton(box, "Продолжить с чекпоинта", () => GameSession.LoadLevel(index, fromCheckpoint: true));
		AddMenuButton(box, "Начать сначала", () => GameSession.LoadLevel(index, fromCheckpoint: false));
		AddMenuButton(box, "Отмена", ShowLevels);
		UiTextScale.ApplyTo(box);
		AnimateContent();
	}

	private VBoxContainer CreateCenteredBox(float width)
	{
		var center = new CenterContainer();
		center.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
		_content.AddChild(center);

		var scroll = new ScrollContainer
		{
			CustomMinimumSize = new Vector2(Mathf.Min(width, 600), 330),
			SizeFlagsHorizontal = Control.SizeFlags.ShrinkCenter,
			HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
			VerticalScrollMode = ScrollContainer.ScrollMode.Auto
		};
		center.AddChild(scroll);

		var box = new VBoxContainer
		{
			CustomMinimumSize = new Vector2(width, 0),
			SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
		};
		box.AddThemeConstantOverride("separation", 8);
		scroll.AddChild(box);
		return box;
	}

	private static void AddTitle(VBoxContainer parent, string text, int fontSize)
	{
		var title = new Label
		{
			Text = text,
			HorizontalAlignment = HorizontalAlignment.Center,
			AutowrapMode = TextServer.AutowrapMode.WordSmart,
			Modulate = new Color(1f, 0.91f, 0.72f)
		};
		title.AddThemeFontSizeOverride("font_size", fontSize);
		parent.AddChild(title);
	}

	private static void AddFact(VBoxContainer parent, string title, string text)
	{
		var heading = new Label
		{
			Text = title,
			Modulate = new Color(1f, 0.88f, 0.62f),
			AutowrapMode = TextServer.AutowrapMode.WordSmart
		};
		parent.AddChild(heading);
		parent.AddChild(new Label
		{
			Text = text,
			AutowrapMode = TextServer.AutowrapMode.WordSmart,
			SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
		});
	}

	private void AddMenuButton(VBoxContainer parent, string text, Action action)
	{
		Button button = MakeButton(text, action);
		parent.AddChild(button);
	}

	private static Button MakeButton(string text, Action action)
	{
		var button = new Button
		{
			Text = text,
			CustomMinimumSize = new Vector2(0, 34),
			SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
			FocusMode = Control.FocusModeEnum.All
		};
		// 9-slice стиль использует приложенный спрайт диалоговой рамки, поэтому кнопки меню тоже собраны из ассетов.
		var normal = new StyleBoxTexture
		{
			Texture = GD.Load<Texture2D>("res://Assets/ui/dialog_box_9slice.png"),
			TextureMarginLeft = 8,
			TextureMarginRight = 8,
			TextureMarginTop = 8,
			TextureMarginBottom = 8,
			ContentMarginLeft = 10,
			ContentMarginRight = 10,
			ContentMarginTop = 5,
			ContentMarginBottom = 5,
			ModulateColor = new Color(0.88f, 0.86f, 1f, 0.98f)
		};
		var hover = (StyleBoxTexture)normal.Duplicate();
		hover.ModulateColor = new Color(1f, 0.94f, 0.75f, 1f);
		if (text.StartsWith("Экстра", StringComparison.Ordinal))
			button.Icon = GD.Load<Texture2D>("res://Assets/ui/zachetka_icon_hud.png");
		button.AddThemeStyleboxOverride("normal", normal);
		button.AddThemeStyleboxOverride("hover", hover);
		button.AddThemeStyleboxOverride("pressed", hover);
		button.Pressed += SfxManager.PlayUi;
		button.Pressed += action;
		return button;
	}



	private void AnimateContent()
	{
		_content.Modulate = new Color(1, 1, 1, 0);
		Tween tween = CreateTween();
		tween.TweenProperty(_content, "modulate:a", 1.0f, 0.28f);
	}

	private void ClearContent()
	{
		foreach (Node child in _content.GetChildren())
		{
			_content.RemoveChild(child);
			child.QueueFree();
		}
	}
}
