# Arcane Towers — Sakura Edition

Японська стратегічна гра на Unity: дві команди, арена із сакурами, самурай, лучниця, голем та дрон. Гравець використовує карти, енергію й заклинання для знищення ворожої фортеці.

- Головне меню, Play, пауза, налаштування та Restart.
- Шість карт: самурай (Warrior), лучниця, голем, дрон, вогняна куля та лікування.
- Чотирихвилинний матч, дві башти та фортеця на кожній стороні, ШІ противника.
- Результати Victory / Defeat / Draw, анімації, японська музика та бойові звуки.

## Запуск

1. Встановіть Unity Hub та **Unity 6000.6.5f1**.
2. Клонуйте весь репозиторій, додайте його кореневу папку через Unity Hub → Add.
3. Дочекайтеся імпорту Packages та Assets.
4. Відкрийте `Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity`.
5. Натисніть Play у Unity, потім Play у головному меню гри. Виберіть карту й допустиму позицію на своїй половині арени; заклинання застосовуються до цілі.

Версії пакетів зафіксовано в `Packages/manifest.json` та `packages-lock.json`. Використано C#, Unity IMGUI, Universal Render Pipeline, Input System та Resources. Юніти й ефекти створюються програмно; їх відсутність серед prefab є очікуваною.

## Структура

`Assets/ArcaneTowers` — механіка, Sakura-сцени, графіка, аудіо та інструменти. `Assets/Resources` — додаткові картинки карт. `Packages` — залежності. `ProjectSettings` — налаштування. `Audit` — результати аудиту. Деталі: [PROJECT_STRUCTURE.md](PROJECT_STRUCTURE.md), [GAME_SYSTEMS.md](GAME_SYSTEMS.md), [PROJECT_AUDIT.md](PROJECT_AUDIT.md), [FINAL_AUDIT_REPORT.md](FINAL_AUDIT_REPORT.md).

## Перевірки

Наявний валідатор: Arcane Towers → Final QA → Run Read-Only Checks (спочатку відкрийте Sakura-сцену). Інтеграційна перевірка аудиту: `-batchmode -projectPath <папка> -executeMethod ArcaneAuditValidation.Run -logFile <лог>`; вона відкриває всі сцени, перевіряє Missing Scripts і входить у Play Mode для перевірки основної механіки. Не додавайте `-quit`: валідатор завершує Editor самостійно.

Початковий проєкт збережено окремим Git-комітом перед видаленням генерованих IDE-файлів. Кеші та готові збірки не входять до репозиторію. Ліцензію на весь проєкт не призначено: походження сторонніх аудіо зазначено в наявних README біля ресурсів; дозвіл на їх окреме розповсюдження потребує перевірки правовласником.
