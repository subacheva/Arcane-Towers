# Структура проєкту

## Вихідний код та ресурси

| Папка | Призначення |
|---|---|
| Assets/ArcaneTowers/Scripts/Runtime | ArcaneGame (матч, карти, юніти, FX, звуки), ArcaneTower (башти) |
| Assets/ArcaneTowers/Scenes | BattleArena_Sakura — фінальна активна сцена; BattleArena_Auto — попередня, збережена |
| Assets/ArcaneTowers/SakuraArt | Оточення, текстури, матеріали, KoiDrift, Editor-інструменти |
| SakuraGraphics, SakuraPagodas | Візуалізація юнітів, заклинань та японських башт |
| SakuraMotion2026, SakuraArcherLegs_Auto | Кадрові анімації юнітів, ефекти та анімація лучниці |
| PixelPolish2026, SakuraUI, SakuraCardNames2026 | Меню, UI карт, назви, результати, пауза |
| SakuraCombatV2, SakuraPolish2026 | Додаткові runtime-шари ефектів |
| SakuraAudio2026 | Автозапуск японського MP3, WAV та користувацькі MP3 бойових звуків |
| SakuraArenaRebuild2026, SakuraArenaUnify2026, SakuraSeamlessWorld2026, SakuraBattleScenery2026 | Стан та інструменти оформлення арени; збережено без повторного застосування інсталяторів |
| Assets/Resources | Динамічно завантажуваний Sakura UI |
| Assets/Settings, Materials | Рендеринг URP, build profile, матеріали |
| Assets/Scenes, Assets/_Recovery | Додаткові та відновлені сцени, не видалялися |
| Assets/Scripts | Ранні скрипти UnitMovement / UnitCombat / Tower; збережено |
| Assets/Assets | Порожні залишкові папки та meta; дублікати видалені, Editor-інсталятор перенесений у SakuraGraphics/Editor |
| Assets/TutorialInfo | Readme ScriptableObject та Editor-обробник шаблону; збережено |
| Packages | manifest і lock залежностей |
| ProjectSettings | Версія Unity, сцени запуску, фізика, графіка, input та інші налаштування |
| SakuraUI_Backups_2026 | Попередні тексти скриптів для підтримки |
| Audit | Повний початковий перелік, хеші, GUID, об’єкти сцен та результати перевірок |

Library / Logs / UserSettings та локальні IDE-файли — генеровані дані, виключені з Git. Окремих Addressables, StreamingAssets, prefab, asmdef чи тестових збірок під час первинного переліку не знайдено; повний фактичний список — PROJECT_AUDIT.md. Всі наявні шрифти, спрайти, матеріали й анімаційні кадри залишено.
