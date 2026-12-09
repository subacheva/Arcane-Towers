# Підсумковий аудит Arcane Towers — Sakura Edition

Дата: 2026-12-09. Проєкт: `D:\UnityProjects – копія`.

## Ідентифікація

Використано папку, яку вказав користувач. У ній активна Sakura-сцена, самурай, лучниця, голем, дрон, японський MP3 та бойові звуки. `D:\ArcaneTowers_Final` містить готову збірку, не Unity-source. OneDrive-копія має іншу конфігурацію запуску (BattleArena_Auto). Доступ до іншої папки `D:\UnityProjects` відхилено, тому її історію та вміст не порівняно. Git у вибраній папці не було. Абсолютна тотожність недоступному оригіналу не стверджується. Mystic Fortresses не використовувався, жодні його ресурси чи механіки не переносилися.

## Резервування та очищення

Перед видаленням створено Git-коміт `e375d14` (повний початковий Unity-source, включно з трьома IDE-файлами). Історію не перезаписано. Видалено лише D:

- `Assembly-CSharp.csproj`
- `Assembly-CSharp-Editor.csproj`
- `UnityProjects.slnx`

Unity під час перевірки повторно генерувала csproj; після перевірки вони знову прибрані. Жодних ресурсів Assets та їх meta, сцен, пакетів, ігрових скриптів, Editor-інструментів або налаштувань не видалено. Library вручну не очищувалася; Unity самостійно обслуговує власні кеші.

Початкові вихідні файли: **839 → 836**. Незмінених за SHA-256: **836**. Змінені початкові файли: **0**. Поточних вихідних файлів разом із новими звітами, доказами й валідатором: **860**. Це підрахунки без Git, локальних кешів і логів; змішувати їх із кількістю Library некоректно. Повний локальний знімок кешів — Audit/local_generated_inventory.csv, підсумок — Audit/local_inventory_summary.json; кеші змінюються під час імпорту.

Первинні категорії джерел: A=52, B=607, C=40, D=3, E=137. Усі **137 E збережено**: [список](Audit/undefined_files.txt). Таблиця кожного початкового файла — [PROJECT_AUDIT.md](PROJECT_AUDIT.md); повний фінальний перелік з новими файлами — [final_source_inventory.csv](Audit/final_source_inventory.csv).

## Збережені основні файли

- `Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity` та meta — фінальний запуск.
- `Assets/ArcaneTowers/Scripts/Runtime/ArcaneGame.cs` — карти, енергія, юніти, заклинання, ШІ, результати, Restart.
- `Assets/ArcaneTowers/Scripts/Runtime/ArcaneTower.cs` — башти й фортеці.
- Усі SakuraGraphics / SakuraArt / SakuraPagodas / SakuraMotion2026 / SakuraArcherLegs_Auto / SakuraAudio2026 / PixelPolish2026 та інші початкові папки з meta.
- `Assets/Resources`, `Assets/Settings`, `Packages/manifest.json`, `Packages/packages-lock.json`, усі `ProjectSettings`.
- Наявний `ArcaneReadOnlyQA2026.cs`, Editor-інсталятори, документація та `SakuraUI_Backups_2026`.

Новий `ArcaneAuditValidation.cs` — лише Editor-інструмент; не зберігає зміни сцен і не змінює ігровий код.

## Unity та тестування

Встановлено й використано **Unity 6000.6.5f1**. Імпорт та компіляція кінцевого стану пройшли; процес інтеграційної перевірки завершився кодом **0**. Початкові скрипти та пакети скомпілювалися; несумісний API в першій версії доданого валідатора виправлено до фінального успішного запуску.

Edit Mode: **113 PASS, 0 FAIL**, усі шість сцен відкрито, **Missing Scripts у GameObject = 0**. Play Mode: **21 PASS, 0 FAIL**. Перевірено меню й перехід Play/countdown, шість башт, імпорт музики/звуків, чотири типи юнітів, рух, цілі й шкоду, Fireball, Heal, таймер/енергію, ШІ, перемогу/поразку/нічию та Restart. Докази: [Edit Mode](Audit/editmode_integration.txt), [Play Mode](Audit/playmode_integration.txt), [опис перевірки](Audit/UNITY_VALIDATION.md).

У Assets не знайдено початкових NUnit fixtures/asmdef: запускалися додані інтеграційні перевірки в справжньому Editor та Play Mode. Візуальну якість, чутність аудіо, кліки мишею, вигляд анімацій, повний чотирихвилинний матч і standalone build не перевірено headless-запуском.

**Відомі незакриті знахідки:** 11 GUID не розв’язуються Unity у `DefaultVolumeProfile.asset` (4 скрипти volume-компонентів) та `PC_Renderer.asset` (7 ресурсів probe volume). Вони були до очищення, збережені без виправлення конфігурації. Деталі — [unresolved_guids_unity.txt](Audit/unresolved_guids_unity.txt). Дублікатів GUID серед початкових meta немає. Успішний запуск механік не доводить відсутність усіх графічних проблем.

У фінальному логу не знайдено C# compile errors, NullReferenceException, MissingReferenceException або FAIL перевірок. Є застарілі API warnings CS0618, службові licensing 404 та повідомлення про відсутні native extensions WindowsStandalone/WebGL; відсутність усіх помилок Console не стверджується. Повні локальні логи: `Audit_Unity_Import.log`, `Audit_Unity_Validation.log`; до Git не додаються.

## Сцени, що залишилися

- `Assets/_Recovery/0 (1).unity`
- `Assets/_Recovery/0.unity`
- `Assets/ArcaneTowers/Scenes/BattleArena_Auto.unity`
- `Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity` — увімкнена у Build Settings.
- `Assets/Scenes/BattleArena.unity`
- `Assets/Scenes/SampleScene.unity`

## GitHub

Повний проєкт опубліковано: https://github.com/subacheva/Arcane-Towers (PUBLIC, main). Push успішний; локальний і віддалений SHA коміту a99c00c звірено через git ls-remote. У цьому коміті є всі 860 вихідних файлів, Assets, Packages, ProjectSettings, meta та звіти; цей фінальний запис додається наступним комітом документації.

Unity .gitignore виключає Library, Temp, Obj, Logs, Build, Builds, UserSettings, IDE-кеші, готові exe та типові файли секретів. Евристичне сканування початкових 849 підготовлених файлів не виявило типових секретів чи файлів понад 90 MiB; це не математична гарантія відсутності секретів. Повторне сканування фінальних 860 файлів також не виявило типових секретів чи файлів понад 90 MiB. У репозиторій входять повні Assets, Packages, ProjectSettings та meta, не лише C#.

Останній коміт після публікації: див. `git log -1 --oneline` та історію GitHub (хеш поточного коміту неможливо записати в його власний вміст).
