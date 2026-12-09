# Збереження останніх актуальних версій

Дата: 2026-12-09. Додаткове доручення користувача: залишити останні версії персонажів та інших ресурсів. Це уточнення другого проходу; початковий аудит збережено як історичний знімок.

Критерії: активний runtime-власник, порядок виконання, вміст, початковий час модифікації та GUID-посилання. Час створення копій у Windows не визначає новизну дизайну. Усі 24 картинки нижче перевірено на GUID-входження в YAML/коді; посилань не виявлено. Старі fallback-шляхи лучниці в коді буде прибрано одночасно з видаленням; актуальний скрипт отримує відповідальність за анімаційний компонент.

## Залишається

- Лучниця: `SakuraArcherLegs_Auto/Ally.png` та `Enemy.png` — останній дизайн, дві команди.
- Самурай, голем і дрон: по одній канонічній парі Blue/Red у SakuraGraphics плюс кадрові анімації в SakuraMotion2026.
- UI-картки мають окреме призначення й не є застарілими моделями персонажів.
- Повторні кадри DeathBlue/Red, Drone_Walk та Koi не видаляються: вони мають різні ключі/посилання та потрібні послідовності анімації.
- Сцени й активні VFX/аудіошари не є взаємозамінними версіями лише через подібні назви; залишені.
- Editor-інсталятор переноситься з вкладеної копії в канонічну SakuraGraphics/Editor разом зі своїм meta; GUID зберігається.

## Категорія D: ресурси та meta видаляються парами

| Файл | Категорія | Причина | Дія |
|---|---|---|---|
| Assets/Assets/ArcaneTowers/SakuraGraphics/ArtSheets/Environment_Reference.png (+ .meta) | D | Identical nested copy; retain canonical Assets/ArcaneTowers variant | Видалити після backup commit |
| Assets/Assets/ArcaneTowers/SakuraGraphics/ArtSheets/UI_Reference.png (+ .meta) | D | Identical nested copy; retain canonical Assets/ArcaneTowers variant | Видалити після backup commit |
| Assets/Assets/ArcaneTowers/SakuraGraphics/ArtSheets/Units_Reference.png (+ .meta) | D | Identical nested copy; retain canonical Assets/ArcaneTowers variant | Видалити після backup commit |
| Assets/Assets/ArcaneTowers/SakuraGraphics/ArtSheets/VFX_Reference.png (+ .meta) | D | Identical nested copy; retain canonical Assets/ArcaneTowers variant | Видалити після backup commit |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraEffects/Fireburst.png (+ .meta) | D | Identical nested copy; retain canonical Assets/ArcaneTowers variant | Видалити після backup commit |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraEffects/Healing.png (+ .meta) | D | Identical nested copy; retain canonical Assets/ArcaneTowers variant | Видалити після backup commit |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraEffects/MagicShot.png (+ .meta) | D | Identical nested copy; retain canonical Assets/ArcaneTowers variant | Видалити після backup commit |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraEffects/Petals.png (+ .meta) | D | Identical nested copy; retain canonical Assets/ArcaneTowers variant | Видалити після backup commit |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraEffects/Slash.png (+ .meta) | D | Identical nested copy; retain canonical Assets/ArcaneTowers variant | Видалити після backup commit |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraEffects/Spawn.png (+ .meta) | D | Identical nested copy; retain canonical Assets/ArcaneTowers variant | Видалити після backup commit |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/ArcherBlue.png (+ .meta) | D | Superseded archer art; loader updated to canonical latest Ally/Enemy | Видалити після backup commit |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/ArcherRed.png (+ .meta) | D | Superseded archer art; loader updated to canonical latest Ally/Enemy | Видалити після backup commit |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/DroneBlue.png (+ .meta) | D | Identical nested copy; retain canonical Assets/ArcaneTowers variant | Видалити після backup commit |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/DroneRed.png (+ .meta) | D | Identical nested copy; retain canonical Assets/ArcaneTowers variant | Видалити після backup commit |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/GolemBlue.png (+ .meta) | D | Identical nested copy; retain canonical Assets/ArcaneTowers variant | Видалити після backup commit |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/GolemRed.png (+ .meta) | D | Identical nested copy; retain canonical Assets/ArcaneTowers variant | Видалити після backup commit |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/WarriorBlue.png (+ .meta) | D | Identical nested copy; retain canonical Assets/ArcaneTowers variant | Видалити після backup commit |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/WarriorRed.png (+ .meta) | D | Identical nested copy; retain canonical Assets/ArcaneTowers variant | Видалити після backup commit |
| Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/ArcherBlue.png.png (+ .meta) | D | Superseded archer art; loader updated to canonical latest Ally/Enemy | Видалити після backup commit |
| Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/ArcherRed.png.png (+ .meta) | D | Superseded archer art; loader updated to canonical latest Ally/Enemy | Видалити після backup commit |
| Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/ArcherBlue.png (+ .meta) | D | Superseded archer art; loader updated to canonical latest Ally/Enemy | Видалити після backup commit |
| Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/ArcherRed.png (+ .meta) | D | Superseded archer art; loader updated to canonical latest Ally/Enemy | Видалити після backup commit |
| Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/ArcherFullBlue.png (+ .meta) | D | Superseded archer art; loader updated to canonical latest Ally/Enemy | Видалити після backup commit |
| Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/ArcherFullRed.png (+ .meta) | D | Superseded archer art; loader updated to canonical latest Ally/Enemy | Видалити після backup commit |

Перевірки та підсумкові кількості буде доповнено після Unity.
