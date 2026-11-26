# CREDITS

## Команда

| Участник | Роль |
|---|---|
| Бакулина Екатерина | Капитан, гейм-дизайн, визуальный стиль и референсы |
| Насибуллин Амир | Звук, гейм-дизайн, визуальный стиль и референсы |
| Замалиев Данияр | Программирование, тестирование |
| Мурадымов Фархад | Программирование |

## Графика

Все спрайты, тайлы, предметы, элементы интерфейса и фоны (`Assets/`) созданы специально для игры во время хакатона: сгенерированы Python-скриптами с помощью ИИ-инструмента Claude (Anthropic) по нашему референсу стиля и списку размеров. Визуальный стиль, референсы и облик казанских локаций задали Бакулина Екатерина и Насибуллин Амир. Сторонних графических ассетов в проекте нет (подробнее — в разделе «Команда и использование ИИ» в `README.md`).

## Звуки и музыка

Все 17 звуковых эффектов и фоновая музыка для меню и уровней (`Audio/`) синтезированы программно специально для игры скриптом `Audio/make_sfx.py` (сгенерирован с помощью ИИ-инструмента Claude). Сторонних аудиофайлов нет. Подробный список файлов — в `Audio/SOUNDS_README.md`.

## Код и тексты с использованием ИИ

- Скрипт Зиланта-проводника (`Scripts/Game/ZilantCompanion.cs`) и логика финального экрана — сгенерированы при помощи Claude (Anthropic) и доработаны командой.
- Черновик дизайн-документа, текст и вёрстка презентации — подготовлены при помощи Claude (Anthropic).

## Шрифты и плагины

- `command-terminal/` — плагин внутриигровой консоли для Godot, автор 20milliliter, MIT License (`command-terminal/LICENSE.md`).
- Шрифт `windows_command_prompt.ttf` — поставляется в составе плагина `command-terminal`.

## Движок и стек

- [Godot Engine 4.3 .NET](https://godotengine.org) — MIT License.
- C# / .NET 8.

## Научные источники

- I. Newton, *Philosophiæ Naturalis Principia Mathematica*, 1687.
- NASA, Moon Fact Sheet: https://nssdc.gsfc.nasa.gov/planetary/factsheet/moonfact.html
- NASA, Earth Fact Sheet: https://nssdc.gsfc.nasa.gov/planetary/factsheet/earthfact.html
- КФУ, «Scientific Regiment: Yevgeny Zavoisky discovers electron paramagnetic resonance»: https://eng.kpfu.ru/bez-rubriki/scientific-regiment-yevgeny-zavoisky-discovers-electron-paramagnetic-resonance/
- Большая российская энциклопедия, «Завойский Евгений Константинович»: https://bigenc.ru/c/zavoiskii-evgenii-konstantinovich-f40534
- Газета КФУ, «Астрономической обсерватории им. В. П. Энгельгардта — 120 лет»: https://newspaper.kpfu.ru/blogs/obo-vsem-ponemnogu/astronomicheskoj-observatorii-im-v-p-engelgardta-kfu-120-let/