Спрайты «Зилант и сломанные законы» — стиль чиби-пиксель-арт (по референсу команды)
ВНИМАНИЕ: сделаны ИИ (Claude, генерация кодом). Указать в README проекта в разделе
«ИИ-инструменты». Бонус Б-10 (100% своя графика) с ними не засчитают.

ИМПОРТ В UNITY (выделить все PNG -> Inspector):
  Texture Type = Sprite (2D and UI), Pixels Per Unit = 32,
  Filter Mode = Point (no filter), Compression = None.
  Фоны тоже PPU = 32 (они уже увеличены x2: 640x360 = 20x11.25 юнитов).

СЕТКА 32x32. Герой 32x64 (2x1 тайла). Окна 64x64 и 64x32.
  Внешние 2 px окна — цвет стены, поэтому окно встаёт в стену вплотную.
  Стекло полупрозрачное — сквозь него виден фон.
  Пол/потолок: выступ сверху и снизу — один и тот же спрайт для пола и потолка.

ПАПКИ
  character/  hero_idle 0-1, hero_run 0-5, hero_jump, hero_fall, hero_death 0-2,
              zilant 0-1 (взмах крыла), examiner
  tiles/      wall_stone 0-2 (обычная/трещина/мох) — обсерватория и Кремль
              wall_kfu 0-2 (белая стена / с деревянной панелью / пилястра) — КФУ
              window_2x2/2x1 _stone и _kfu, floor_stone/floor_wood left|mid|right,
              stairs_step_kfu (мрамор + красная дорожка), ladder, water 0-2
  hazards/    spikes, glass_shards, gear, falling_book, falling_brick, telescope_debris — убивают
  platforms/  book_big, telescope_part, crate, chair, globe, bookshelf — летающие предметы ур. 1
              resonance_1/2/3 _solid/_ghost — ур. 2-3
  portals/    portal_moon_blue, portal_earth_red (32x96) — ур. 2
  props/      door_closed/open (64x96), checkpoint_off/on
  items/      note, zachetka (16x16)
  ui/         zachetka_icon_hud, heart_full/empty, prompt_press_E, dialog_box_9slice
              (рамки 8 px), discovery_card (карточка открытия), stamp_zachteno
  particles/  dust (4x4), sparkle 0-1 — для Particle System
  backgrounds/
     bg_menu_observatory_exterior   — Энгельгардтовская обсерватория снаружи (меню/интро)
     bg_level1_observatory_inside   — 640x1440, вертикальный: полки внизу -> галерея ->
                                       телескоп-рефрактор -> купол с открытой щелью и Луной
     bg_level2_kfu_main_building    — главное здание КФУ, классический фасад с тремя портиками
     parallax_level2_columns        — ближний слой колонн для автобега (тайлится по X)
     bg_level3_kazanka_kremlin      — Казанка, Кремль, Сююмбике, Спасская башня,
                                       Благовещенский собор и Кул-Шариф (только фон!),
                                       мост «Миллениум», «Чаша»
     bg_final_kfu_staircase         — парадная лестница с красной дорожкой, двери наверху
     parallax_dust                  — прозрачный слой пылинок
