# Аудит Arcane Towers — Sakura Edition

Дата: 2026-12-09. Вказаний користувачем проєкт: `D:\UnityProjects – копія`. Git відсутній. `D:\ArcaneTowers_Final` — готова збірка. Інша папка `D:\UnityProjects` недоступна, порівняння її історії неможливе. OneDrive-копія має старішу конфігурацію запуску BattleArena_Auto; обрана папка запускає BattleArena_Sakura. Ресурси Mystic Fortresses не переносились.

## Метод та межі

Проаналізовано GUID у meta, Unity YAML усіх сцен та ресурсів, C# (включно з reflection, Editor-інсталяторами, автоматичними runtime-компонентами), Resources, Packages та ProjectSettings. Усі Resources збережено: шляхи збираються динамічно. Відсутній GUID у локальному Assets потребує перевірки Unity, оскільки може належати package. Автоматична категоризація навмисно консервативна: B не означає доведену досяжність із фінальної сцени. E не видаляється.

Library, Logs, UserSettings та локальні IDE-кеші не є вихідним кодом: не видаляються, виключені з Git. Детальні списки об’єктів і компонентів — Audit/scene_objects.json; динамічні механізми — Audit/dynamic_loading.txt.

Початкова кількість файлів поза кешами та Git: 839. Категорії: {'D': 3, 'B': 607, 'E': 137, 'C': 40, 'A': 52}. У baseline.json збережено SHA-256 кожного початкового файла.

| Шлях до файлу | Тип | Категорія | Де використовується | Чому потрібен або не потрібен | Рекомендована дія |
|---|---|---|---|---|---|
| Assembly-CSharp-Editor.csproj | .csproj | D | Див. обґрунтування | Генерований IDE-файл; Unity відновлює його, не потрібний вихідному проєкту | Видалити після backup commit |
| Assembly-CSharp.csproj | .csproj | D | Див. обґрунтування | Генерований IDE-файл; Unity відновлює його, не потрібний вихідному проєкту | Видалити після backup commit |
| Assets/_Recovery/0 (1).unity | .unity | B | Див. обґрунтування | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/_Recovery/0 (1).unity.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/_Recovery/0.unity | .unity | B | Див. обґрунтування | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/_Recovery/0.unity.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/_Recovery.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Editor/InstallPixelPolishFinalArena.cs | .cs | C | Див. обґрунтування | Інструменти Editor, документація або резервна історія для підтримки | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Editor/InstallPixelPolishFinalArena.cs.meta | .meta | C | Див. обґрунтування | Інструменти Editor, документація або резервна історія для підтримки | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Editor.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Materials/PixelPolish_Backdrop.mat | .mat | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Materials/PixelPolish_Backdrop.mat.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Materials/PixelPolish_Terrain.mat | .mat | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Materials/PixelPolish_Terrain.mat.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Materials.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources/PixelPolish2026/ArenaFloor.png | .png | B | Assets/ArcaneTowers/PixelPolish2026/Materials/PixelPolish_Terrain.mat | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources/PixelPolish2026/ArenaFloor.png.meta | .meta | B | Assets/ArcaneTowers/PixelPolish2026/Materials/PixelPolish_Terrain.mat | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources/PixelPolish2026/BigButton.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources/PixelPolish2026/BigButton.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources/PixelPolish2026/Card_Archer.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources/PixelPolish2026/Card_Archer.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources/PixelPolish2026/Card_Drone.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources/PixelPolish2026/Card_Drone.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources/PixelPolish2026/Card_Fireball.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources/PixelPolish2026/Card_Fireball.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources/PixelPolish2026/Card_Golem.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources/PixelPolish2026/Card_Golem.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources/PixelPolish2026/Card_Heal.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources/PixelPolish2026/Card_Heal.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources/PixelPolish2026/Card_Warrior.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources/PixelPolish2026/Card_Warrior.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources/PixelPolish2026/CardFrame.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources/PixelPolish2026/CardFrame.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources/PixelPolish2026/DeckPanel.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources/PixelPolish2026/DeckPanel.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources/PixelPolish2026/FinalDialogBackground.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources/PixelPolish2026/FinalDialogBackground.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources/PixelPolish2026/FinalGreenButton.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources/PixelPolish2026/FinalGreenButton.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources/PixelPolish2026/FinalGreenPanel.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources/PixelPolish2026/FinalGreenPanel.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources/PixelPolish2026/FinalMenuBright.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources/PixelPolish2026/FinalMenuBright.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources/PixelPolish2026/MenuLandscape.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources/PixelPolish2026/MenuLandscape.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources/PixelPolish2026/MenuPanel.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources/PixelPolish2026/MenuPanel.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources/PixelPolish2026/ResultPanel.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources/PixelPolish2026/ResultPanel.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources/PixelPolish2026/SelectedCard.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources/PixelPolish2026/SelectedCard.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources/PixelPolish2026/SmallButton.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources/PixelPolish2026/SmallButton.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources/PixelPolish2026/Surroundings.png | .png | B | Assets/ArcaneTowers/PixelPolish2026/Materials/PixelPolish_Backdrop.mat | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources/PixelPolish2026/Surroundings.png.meta | .meta | B | Assets/ArcaneTowers/PixelPolish2026/Materials/PixelPolish_Backdrop.mat | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources/PixelPolish2026/TeamBlue.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources/PixelPolish2026/TeamBlue.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources/PixelPolish2026/TeamRed.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources/PixelPolish2026/TeamRed.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources/PixelPolish2026/TimerFrame.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources/PixelPolish2026/TimerFrame.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources/PixelPolish2026.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Resources.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Runtime/ArcanePixelPolish2026.cs | .cs | A | Див. обґрунтування | Компілюється; враховано RuntimeInitializeOnLoadMethod, AddComponent та reflection | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Runtime/ArcanePixelPolish2026.cs.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026/Runtime.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/PixelPolish2026.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraArcherLegs_Auto/Resources/SakuraArcherLegs_Auto/Ally.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraArcherLegs_Auto/Resources/SakuraArcherLegs_Auto/Ally.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraArcherLegs_Auto/Resources/SakuraArcherLegs_Auto/Enemy.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraArcherLegs_Auto/Resources/SakuraArcherLegs_Auto/Enemy.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraArcherLegs_Auto/Resources/SakuraArcherLegs_Auto.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraArcherLegs_Auto/Resources.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraArcherLegs_Auto/Runtime/SakuraArcherLegsAuto2026.cs | .cs | A | Див. обґрунтування | Компілюється; враховано RuntimeInitializeOnLoadMethod, AddComponent та reflection | Зберегти |
| Assets/ArcaneTowers/SakuraArcherLegs_Auto/Runtime/SakuraArcherLegsAuto2026.cs.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraArcherLegs_Auto/Runtime.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraArcherLegs_Auto/ЧИТАЙ_МЕНЕ.txt | .txt | C | Див. обґрунтування | Інструменти Editor, документація або резервна історія для підтримки | Зберегти |
| Assets/ArcaneTowers/SakuraArcherLegs_Auto/ЧИТАЙ_МЕНЕ.txt.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraArcherLegs_Auto.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraArenaRebuild2026/Art/Backdrop.png | .png | B | Assets/ArcaneTowers/SakuraArenaRebuild2026/Materials/Sakura2026_Backdrop.mat | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArenaRebuild2026/Art/Backdrop.png.meta | .meta | B | Assets/ArcaneTowers/SakuraArenaRebuild2026/Materials/Sakura2026_Backdrop.mat | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArenaRebuild2026/Art/Bridge.png | .png | B | Assets/ArcaneTowers/SakuraArenaRebuild2026/Materials/Sakura2026_Bridge.mat | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArenaRebuild2026/Art/Bridge.png.meta | .meta | B | Assets/ArcaneTowers/SakuraArenaRebuild2026/Materials/Sakura2026_Bridge.mat | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArenaRebuild2026/Art/Ground.png | .png | B | Assets/ArcaneTowers/SakuraArenaRebuild2026/Materials/Sakura2026_Ground.mat | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArenaRebuild2026/Art/Ground.png.meta | .meta | B | Assets/ArcaneTowers/SakuraArenaRebuild2026/Materials/Sakura2026_Ground.mat | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArenaRebuild2026/Art/Path.png | .png | B | Assets/ArcaneTowers/SakuraArenaRebuild2026/Materials/Sakura2026_Path.mat | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArenaRebuild2026/Art/Path.png.meta | .meta | B | Assets/ArcaneTowers/SakuraArenaRebuild2026/Materials/Sakura2026_Path.mat | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArenaRebuild2026/Art/Water.png | .png | B | Assets/ArcaneTowers/SakuraArenaRebuild2026/Materials/Sakura2026_Water.mat | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArenaRebuild2026/Art/Water.png.meta | .meta | B | Assets/ArcaneTowers/SakuraArenaRebuild2026/Materials/Sakura2026_Water.mat | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArenaRebuild2026/Art.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraArenaRebuild2026/Editor/SakuraArenaRebuildInstaller2026.cs | .cs | C | Див. обґрунтування | Інструменти Editor, документація або резервна історія для підтримки | Зберегти |
| Assets/ArcaneTowers/SakuraArenaRebuild2026/Editor/SakuraArenaRebuildInstaller2026.cs.meta | .meta | C | Див. обґрунтування | Інструменти Editor, документація або резервна історія для підтримки | Зберегти |
| Assets/ArcaneTowers/SakuraArenaRebuild2026/Editor.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraArenaRebuild2026/Materials/Sakura2026_Backdrop.mat | .mat | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArenaRebuild2026/Materials/Sakura2026_Backdrop.mat.meta | .meta | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArenaRebuild2026/Materials/Sakura2026_Bridge.mat | .mat | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArenaRebuild2026/Materials/Sakura2026_Bridge.mat.meta | .meta | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArenaRebuild2026/Materials/Sakura2026_Ground.mat | .mat | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArenaRebuild2026/Materials/Sakura2026_Ground.mat.meta | .meta | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArenaRebuild2026/Materials/Sakura2026_Path.mat | .mat | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArenaRebuild2026/Materials/Sakura2026_Path.mat.meta | .meta | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArenaRebuild2026/Materials/Sakura2026_Water.mat | .mat | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArenaRebuild2026/Materials/Sakura2026_Water.mat.meta | .meta | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArenaRebuild2026/Materials.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraArenaRebuild2026/Runtime/SakuraArenaRebuildState2026.cs | .cs | A | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | Компілюється; враховано RuntimeInitializeOnLoadMethod, AddComponent та reflection | Зберегти |
| Assets/ArcaneTowers/SakuraArenaRebuild2026/Runtime/SakuraArenaRebuildState2026.cs.meta | .meta | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArenaRebuild2026/Runtime.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraArenaRebuild2026.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraArenaUnify2026/Editor/SakuraArenaUnifyInstaller2026.cs | .cs | C | Див. обґрунтування | Інструменти Editor, документація або резервна історія для підтримки | Зберегти |
| Assets/ArcaneTowers/SakuraArenaUnify2026/Editor/SakuraArenaUnifyInstaller2026.cs.meta | .meta | C | Див. обґрунтування | Інструменти Editor, документація або резервна історія для підтримки | Зберегти |
| Assets/ArcaneTowers/SakuraArenaUnify2026/Editor.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraArenaUnify2026/Runtime/SakuraArenaUnifyState2026.cs | .cs | A | Див. обґрунтування | Компілюється; враховано RuntimeInitializeOnLoadMethod, AddComponent та reflection | Зберегти |
| Assets/ArcaneTowers/SakuraArenaUnify2026/Runtime/SakuraArenaUnifyState2026.cs.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraArenaUnify2026/Runtime.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraArenaUnify2026/ІНСТРУКЦІЯ.txt | .txt | C | Див. обґрунтування | Інструменти Editor, документація або резервна історія для підтримки | Зберегти |
| Assets/ArcaneTowers/SakuraArenaUnify2026/ІНСТРУКЦІЯ.txt.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraArenaUnify2026.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraArt/GeneratedMaterials/BridgeWood.mat | .mat | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArt/GeneratedMaterials/BridgeWood.mat.meta | .meta | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArt/GeneratedMaterials/GrassTile.mat | .mat | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArt/GeneratedMaterials/GrassTile.mat.meta | .meta | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArt/GeneratedMaterials/MagicWater0.mat | .mat | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArt/GeneratedMaterials/MagicWater0.mat.meta | .meta | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArt/GeneratedMaterials/StonePath.mat | .mat | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArt/GeneratedMaterials/StonePath.mat.meta | .meta | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArt/GeneratedMaterials.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraArt/Scripts/Editor/ApplySakuraEnvironment.cs | .cs | C | Див. обґрунтування | Інструменти Editor, документація або резервна історія для підтримки | Зберегти |
| Assets/ArcaneTowers/SakuraArt/Scripts/Editor/ApplySakuraEnvironment.cs.meta | .meta | C | Див. обґрунтування | Інструменти Editor, документація або резервна історія для підтримки | Зберегти |
| Assets/ArcaneTowers/SakuraArt/Scripts/Editor/RepairSakuraTowerState.cs | .cs | C | Див. обґрунтування | Інструменти Editor, документація або резервна історія для підтримки | Зберегти |
| Assets/ArcaneTowers/SakuraArt/Scripts/Editor/RepairSakuraTowerState.cs.meta | .meta | C | Див. обґрунтування | Інструменти Editor, документація або резервна історія для підтримки | Зберегти |
| Assets/ArcaneTowers/SakuraArt/Scripts/Editor.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraArt/Scripts/Runtime/KoiDrift.cs | .cs | A | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | Компілюється; враховано RuntimeInitializeOnLoadMethod, AddComponent та reflection | Зберегти |
| Assets/ArcaneTowers/SakuraArt/Scripts/Runtime/KoiDrift.cs.meta | .meta | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArt/Scripts/Runtime.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraArt/Scripts.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraArt/Textures/BridgeWood.png | .png | B | Assets/ArcaneTowers/SakuraArt/GeneratedMaterials/BridgeWood.mat | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArt/Textures/BridgeWood.png.meta | .meta | B | Assets/ArcaneTowers/SakuraArt/GeneratedMaterials/BridgeWood.mat | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArt/Textures/GrassTile.png | .png | B | Assets/ArcaneTowers/SakuraArt/GeneratedMaterials/GrassTile.mat | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArt/Textures/GrassTile.png.meta | .meta | B | Assets/ArcaneTowers/SakuraArt/GeneratedMaterials/GrassTile.mat | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArt/Textures/Koi0.png | .png | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArt/Textures/Koi0.png.meta | .meta | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArt/Textures/Koi1.png | .png | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArt/Textures/Koi1.png.meta | .meta | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArt/Textures/Koi2.png | .png | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArt/Textures/Koi2.png.meta | .meta | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArt/Textures/Koi3.png | .png | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArt/Textures/Koi3.png.meta | .meta | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArt/Textures/LanternTop.png | .png | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArt/Textures/LanternTop.png.meta | .meta | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArt/Textures/MagicWater0.png | .png | B | Assets/ArcaneTowers/SakuraArt/GeneratedMaterials/MagicWater0.mat | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArt/Textures/MagicWater0.png.meta | .meta | B | Assets/ArcaneTowers/SakuraArt/GeneratedMaterials/MagicWater0.mat | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArt/Textures/MagicWater1.png | .png | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraArt/Textures/MagicWater1.png.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraArt/Textures/MagicWater2.png | .png | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraArt/Textures/MagicWater2.png.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraArt/Textures/MagicWater3.png | .png | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraArt/Textures/MagicWater3.png.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraArt/Textures/SakuraTop.png | .png | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArt/Textures/SakuraTop.png.meta | .meta | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArt/Textures/StonePath.png | .png | B | Assets/ArcaneTowers/SakuraArt/GeneratedMaterials/StonePath.mat | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArt/Textures/StonePath.png.meta | .meta | B | Assets/ArcaneTowers/SakuraArt/GeneratedMaterials/StonePath.mat | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArt/Textures/ToriiTop.png | .png | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArt/Textures/ToriiTop.png.meta | .meta | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraArt/Textures.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraArt.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/READ_ME_UA.txt | .txt | C | Див. обґрунтування | Інструменти Editor, документація або резервна історія для підтримки | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/READ_ME_UA.txt.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/ArrowShot.wav | .wav | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/ArrowShot.wav.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/CardSummon.wav | .wav | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/CardSummon.wav.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/DefeatTheme.wav | .wav | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/DefeatTheme.wav.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/DrawTheme.wav | .wav | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/DrawTheme.wav.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/FireballBoom.wav | .wav | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/FireballBoom.wav.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/GolemSmash.wav | .wav | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/GolemSmash.wav.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/GolemStep.wav | .wav | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/GolemStep.wav.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/HealingChime.wav | .wav | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/HealingChime.wav.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/KatanaSlash.wav | .wav | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/KatanaSlash.wav.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/SakuraBattleTheme.wav | .wav | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/SakuraBattleTheme.wav.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/SamuraiKiai.wav | .wav | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/SamuraiKiai.wav.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/SpiritPulse.wav | .wav | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/SpiritPulse.wav.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/TowerBolt.wav | .wav | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/TowerBolt.wav.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/TowerCollapse.wav | .wav | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/TowerCollapse.wav.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/UserMusic/PLACE_PIXABAY_MP3_HERE.txt | .txt | C | Див. обґрунтування | Інструменти Editor, документація або резервна історія для підтримки | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/UserMusic/PLACE_PIXABAY_MP3_HERE.txt.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/UserMusic/tunetank-japan-asia-music-349859.mp3 | .mp3 | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/UserMusic/tunetank-japan-asia-music-349859.mp3.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/UserMusic.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/UserSFX/dennish18-arrow-body-impact-146419.mp3 | .mp3 | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/UserSFX/dennish18-arrow-body-impact-146419.mp3.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/UserSFX/floraphonic-fireball-whoosh-5-179129.mp3 | .mp3 | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/UserSFX/floraphonic-fireball-whoosh-5-179129.mp3.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/UserSFX/freesound_community-084373_heal-36672.mp3 | .mp3 | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/UserSFX/freesound_community-084373_heal-36672.mp3.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/UserSFX/magiaz-swords-423819.mp3 | .mp3 | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/UserSFX/magiaz-swords-423819.mp3.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/UserSFX/README_4_PIXABAY_SOUNDS_UA.txt | .txt | C | Див. обґрунтування | Інструменти Editor, документація або резервна історія для підтримки | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/UserSFX/README_4_PIXABAY_SOUNDS_UA.txt.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/UserSFX.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/VictoryFanfare.wav | .wav | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/VictoryFanfare.wav.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/VictoryVoice.wav | .wav | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026/VictoryVoice.wav.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources/SakuraAudio2026.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Resources.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Runtime/SakuraAudioDirector2026.cs | .cs | A | Див. обґрунтування | Компілюється; враховано RuntimeInitializeOnLoadMethod, AddComponent та reflection | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Runtime/SakuraAudioDirector2026.cs.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026/Runtime.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraAudio2026.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraBattleScenery2026/Resources/SakuraBattleScenery2026/ContinuousGarden.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraBattleScenery2026/Resources/SakuraBattleScenery2026/ContinuousGarden.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraBattleScenery2026/Resources/SakuraBattleScenery2026/LeftGarden.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraBattleScenery2026/Resources/SakuraBattleScenery2026/LeftGarden.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraBattleScenery2026/Resources/SakuraBattleScenery2026/RightGarden.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraBattleScenery2026/Resources/SakuraBattleScenery2026/RightGarden.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraBattleScenery2026/Resources/SakuraBattleScenery2026.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraBattleScenery2026/Resources.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraBattleScenery2026/Runtime/SakuraBattleScenery2026.cs | .cs | A | Див. обґрунтування | Компілюється; враховано RuntimeInitializeOnLoadMethod, AddComponent та reflection | Зберегти |
| Assets/ArcaneTowers/SakuraBattleScenery2026/Runtime/SakuraBattleScenery2026.cs.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraBattleScenery2026/Runtime.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraBattleScenery2026.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraCardNames2026/Runtime/SakuraCardNames2026.cs | .cs | A | Див. обґрунтування | Компілюється; враховано RuntimeInitializeOnLoadMethod, AddComponent та reflection | Зберегти |
| Assets/ArcaneTowers/SakuraCardNames2026/Runtime/SakuraCardNames2026.cs.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraCardNames2026/Runtime.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraCardNames2026.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraCardsLower2026/Editor/SakuraCardsLowerInstaller2026.cs | .cs | C | Див. обґрунтування | Інструменти Editor, документація або резервна історія для підтримки | Зберегти |
| Assets/ArcaneTowers/SakuraCardsLower2026/Editor/SakuraCardsLowerInstaller2026.cs.meta | .meta | C | Див. обґрунтування | Інструменти Editor, документація або резервна історія для підтримки | Зберегти |
| Assets/ArcaneTowers/SakuraCardsLower2026/Editor.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraCardsLower2026.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraCombatV2/Editor/InstallSakuraCombatV2.cs | .cs | C | Див. обґрунтування | Інструменти Editor, документація або резервна історія для підтримки | Зберегти |
| Assets/ArcaneTowers/SakuraCombatV2/Editor/InstallSakuraCombatV2.cs.meta | .meta | C | Див. обґрунтування | Інструменти Editor, документація або резервна історія для підтримки | Зберегти |
| Assets/ArcaneTowers/SakuraCombatV2/Editor.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraCombatV2/Runtime/SakuraCombatV2.cs | .cs | A | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | Компілюється; враховано RuntimeInitializeOnLoadMethod, AddComponent та reflection | Зберегти |
| Assets/ArcaneTowers/SakuraCombatV2/Runtime/SakuraCombatV2.cs.meta | .meta | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraCombatV2/Runtime.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraCombatV2.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraFinalQA2026/Editor/ArcaneReadOnlyQA2026.cs | .cs | C | Див. обґрунтування | Інструменти Editor, документація або резервна історія для підтримки | Зберегти |
| Assets/ArcaneTowers/SakuraFinalQA2026/Editor/ArcaneReadOnlyQA2026.cs.meta | .meta | C | Див. обґрунтування | Інструменти Editor, документація або резервна історія для підтримки | Зберегти |
| Assets/ArcaneTowers/SakuraFinalQA2026/Editor.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraFinalQA2026/README_UA.txt | .txt | C | Див. обґрунтування | Інструменти Editor, документація або резервна історія для підтримки | Зберегти |
| Assets/ArcaneTowers/SakuraFinalQA2026/README_UA.txt.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraFinalQA2026.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraGraphics/ArtSheets/Environment_Reference.png | .png | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraGraphics/ArtSheets/Environment_Reference.png.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraGraphics/ArtSheets/UI_Reference.png | .png | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraGraphics/ArtSheets/UI_Reference.png.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraGraphics/ArtSheets/Units_Reference.png | .png | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraGraphics/ArtSheets/Units_Reference.png.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraGraphics/ArtSheets/VFX_Reference.png | .png | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraGraphics/ArtSheets/VFX_Reference.png.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraGraphics/ArtSheets.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraGraphics/Editor.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraEffects/Fireburst.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraEffects/Fireburst.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraEffects/Healing.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraEffects/Healing.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraEffects/MagicShot.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraEffects/MagicShot.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraEffects/Petals.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraEffects/Petals.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraEffects/Slash.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraEffects/Slash.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraEffects/Spawn.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraEffects/Spawn.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraEffects.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/ArcherBlue.png | .png | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/ArcherBlue.png.meta | .meta | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/ArcherBlue.png.png | .png | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/ArcherBlue.png.png.meta | .meta | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/ArcherFullBlue.png | .png | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/ArcherFullBlue.png.meta | .meta | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/ArcherFullRed.png | .png | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/ArcherFullRed.png.meta | .meta | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/ArcherRed.png | .png | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/ArcherRed.png.meta | .meta | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/ArcherRed.png.png | .png | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/ArcherRed.png.png.meta | .meta | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/DroneBlue.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/DroneBlue.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/DroneRed.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/DroneRed.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/GolemBlue.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/GolemBlue.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/GolemRed.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/GolemRed.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/WarriorBlue.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/WarriorBlue.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/WarriorRed.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/WarriorRed.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraGraphics/Resources.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraGraphics/Runtime/SakuraSpellVisuals.cs | .cs | A | Див. обґрунтування | Компілюється; враховано RuntimeInitializeOnLoadMethod, AddComponent та reflection | Зберегти |
| Assets/ArcaneTowers/SakuraGraphics/Runtime/SakuraSpellVisuals.cs.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraGraphics/Runtime/SakuraUnitsVisualController.cs | .cs | A | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | Компілюється; враховано RuntimeInitializeOnLoadMethod, AddComponent та reflection | Зберегти |
| Assets/ArcaneTowers/SakuraGraphics/Runtime/SakuraUnitsVisualController.cs.meta | .meta | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraGraphics/Runtime.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraGraphics.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/README_UA.txt | .txt | C | Див. обґрунтування | Інструменти Editor, документація або резервна історія для підтримки | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/README_UA.txt.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/ArrowBlue_00.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/ArrowBlue_00.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/ArrowBlue_01.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/ArrowBlue_01.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/ArrowBlue_02.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/ArrowBlue_02.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/ArrowBlue_03.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/ArrowBlue_03.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/ArrowBlue_04.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/ArrowBlue_04.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/ArrowBlue_05.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/ArrowBlue_05.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/ArrowRed_00.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/ArrowRed_00.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/ArrowRed_01.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/ArrowRed_01.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/ArrowRed_02.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/ArrowRed_02.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/ArrowRed_03.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/ArrowRed_03.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/ArrowRed_04.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/ArrowRed_04.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/ArrowRed_05.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/ArrowRed_05.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/DeathBlue_00.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/DeathBlue_00.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/DeathBlue_01.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/DeathBlue_01.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/DeathBlue_02.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/DeathBlue_02.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/DeathBlue_03.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/DeathBlue_03.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/DeathBlue_04.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/DeathBlue_04.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/DeathBlue_05.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/DeathBlue_05.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/DeathRed_00.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/DeathRed_00.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/DeathRed_01.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/DeathRed_01.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/DeathRed_02.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/DeathRed_02.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/DeathRed_03.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/DeathRed_03.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/DeathRed_04.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/DeathRed_04.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/DeathRed_05.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/DeathRed_05.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/Dust_00.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/Dust_00.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/Dust_01.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/Dust_01.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/Dust_02.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/Dust_02.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/Dust_03.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/Dust_03.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/Dust_04.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/Dust_04.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/Dust_05.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/Dust_05.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/GroundShadow.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/GroundShadow.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SlashBlue_00.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SlashBlue_00.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SlashBlue_01.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SlashBlue_01.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SlashBlue_02.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SlashBlue_02.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SlashBlue_03.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SlashBlue_03.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SlashBlue_04.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SlashBlue_04.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SlashBlue_05.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SlashBlue_05.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SlashRed_00.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SlashRed_00.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SlashRed_01.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SlashRed_01.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SlashRed_02.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SlashRed_02.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SlashRed_03.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SlashRed_03.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SlashRed_04.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SlashRed_04.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SlashRed_05.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SlashRed_05.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SmashBlue_00.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SmashBlue_00.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SmashBlue_01.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SmashBlue_01.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SmashBlue_02.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SmashBlue_02.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SmashBlue_03.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SmashBlue_03.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SmashBlue_04.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SmashBlue_04.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SmashBlue_05.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SmashBlue_05.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SmashRed_00.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SmashRed_00.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SmashRed_01.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SmashRed_01.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SmashRed_02.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SmashRed_02.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SmashRed_03.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SmashRed_03.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SmashRed_04.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SmashRed_04.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SmashRed_05.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SmashRed_05.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SpiritBlue_00.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SpiritBlue_00.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SpiritBlue_01.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SpiritBlue_01.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SpiritBlue_02.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SpiritBlue_02.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SpiritBlue_03.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SpiritBlue_03.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SpiritBlue_04.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SpiritBlue_04.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SpiritBlue_05.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SpiritBlue_05.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SpiritRed_00.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SpiritRed_00.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SpiritRed_01.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SpiritRed_01.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SpiritRed_02.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SpiritRed_02.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SpiritRed_03.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SpiritRed_03.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SpiritRed_04.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SpiritRed_04.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SpiritRed_05.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects/SpiritRed_05.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Effects.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/DroneBlue_Walk_00.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/DroneBlue_Walk_00.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/DroneBlue_Walk_01.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/DroneBlue_Walk_01.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/DroneBlue_Walk_02.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/DroneBlue_Walk_02.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/DroneBlue_Walk_03.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/DroneBlue_Walk_03.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/DroneRed_Walk_00.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/DroneRed_Walk_00.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/DroneRed_Walk_01.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/DroneRed_Walk_01.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/DroneRed_Walk_02.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/DroneRed_Walk_02.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/DroneRed_Walk_03.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/DroneRed_Walk_03.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/GolemBlue_Walk_00.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/GolemBlue_Walk_00.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/GolemBlue_Walk_01.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/GolemBlue_Walk_01.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/GolemBlue_Walk_02.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/GolemBlue_Walk_02.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/GolemBlue_Walk_03.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/GolemBlue_Walk_03.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/GolemRed_Walk_00.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/GolemRed_Walk_00.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/GolemRed_Walk_01.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/GolemRed_Walk_01.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/GolemRed_Walk_02.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/GolemRed_Walk_02.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/GolemRed_Walk_03.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/GolemRed_Walk_03.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/WarriorBlue_Walk_00.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/WarriorBlue_Walk_00.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/WarriorBlue_Walk_01.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/WarriorBlue_Walk_01.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/WarriorBlue_Walk_02.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/WarriorBlue_Walk_02.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/WarriorBlue_Walk_03.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/WarriorBlue_Walk_03.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/WarriorRed_Walk_00.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/WarriorRed_Walk_00.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/WarriorRed_Walk_01.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/WarriorRed_Walk_01.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/WarriorRed_Walk_02.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/WarriorRed_Walk_02.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/WarriorRed_Walk_03.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units/WarriorRed_Walk_03.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026/Units.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources/SakuraMotion2026.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Resources.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Runtime/SakuraMotionDirector2026.cs | .cs | A | Див. обґрунтування | Компілюється; враховано RuntimeInitializeOnLoadMethod, AddComponent та reflection | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Runtime/SakuraMotionDirector2026.cs.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Runtime/SakuraMotionFx2026.cs | .cs | A | Див. обґрунтування | Компілюється; враховано RuntimeInitializeOnLoadMethod, AddComponent та reflection | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Runtime/SakuraMotionFx2026.cs.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026/Runtime.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraMotion2026.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraPagodas/Editor/ApplySakuraPagodas.cs | .cs | C | Див. обґрунтування | Інструменти Editor, документація або резервна історія для підтримки | Зберегти |
| Assets/ArcaneTowers/SakuraPagodas/Editor/ApplySakuraPagodas.cs.meta | .meta | C | Див. обґрунтування | Інструменти Editor, документація або резервна історія для підтримки | Зберегти |
| Assets/ArcaneTowers/SakuraPagodas/Editor.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraPagodas/README_UA.txt | .txt | C | Див. обґрунтування | Інструменти Editor, документація або резервна історія для підтримки | Зберегти |
| Assets/ArcaneTowers/SakuraPagodas/README_UA.txt.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraPagodas/Runtime/SakuraPagodaAppearance.cs | .cs | A | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | Компілюється; враховано RuntimeInitializeOnLoadMethod, AddComponent та reflection | Зберегти |
| Assets/ArcaneTowers/SakuraPagodas/Runtime/SakuraPagodaAppearance.cs.meta | .meta | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraPagodas/Runtime.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraPagodas/Sprites/BlueFortress.png | .png | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraPagodas/Sprites/BlueFortress.png.meta | .meta | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraPagodas/Sprites/BlueTower.png | .png | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraPagodas/Sprites/BlueTower.png.meta | .meta | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraPagodas/Sprites/RedFortress.png | .png | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraPagodas/Sprites/RedFortress.png.meta | .meta | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraPagodas/Sprites/RedTower.png | .png | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraPagodas/Sprites/RedTower.png.meta | .meta | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraPagodas/Sprites.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraPagodas.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/Audio/SakuraAmbient.wav | .wav | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/Audio/SakuraAmbient.wav.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/Audio.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Dust_00.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Dust_00.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Dust_01.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Dust_01.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Dust_02.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Dust_02.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Dust_03.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Dust_03.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Dust_04.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Dust_04.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Dust_05.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Dust_05.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Dust_06.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Dust_06.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Dust_07.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Dust_07.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Fire_00.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Fire_00.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Fire_01.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Fire_01.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Fire_02.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Fire_02.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Fire_03.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Fire_03.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Fire_04.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Fire_04.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Fire_05.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Fire_05.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Fire_06.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Fire_06.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Fire_07.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Fire_07.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Heal_00.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Heal_00.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Heal_01.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Heal_01.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Heal_02.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Heal_02.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Heal_03.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Heal_03.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Heal_04.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Heal_04.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Heal_05.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Heal_05.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Heal_06.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Heal_06.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Heal_07.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Heal_07.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Hit_00.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Hit_00.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Hit_01.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Hit_01.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Hit_02.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Hit_02.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Hit_03.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Hit_03.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Hit_04.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Hit_04.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Hit_05.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Hit_05.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Hit_06.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Hit_06.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Hit_07.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Hit_07.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Petal_00.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Petal_00.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Petal_01.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Petal_01.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Petal_02.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Petal_02.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Petal_03.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Petal_03.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Petal_04.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Petal_04.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Petal_05.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Petal_05.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Petal_06.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Petal_06.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Petal_07.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/Petal_07.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/ShotBlue_00.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/ShotBlue_00.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/ShotBlue_01.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/ShotBlue_01.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/ShotBlue_02.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/ShotBlue_02.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/ShotBlue_03.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/ShotBlue_03.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/ShotBlue_04.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/ShotBlue_04.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/ShotBlue_05.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/ShotBlue_05.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/ShotBlue_06.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/ShotBlue_06.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/ShotBlue_07.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/ShotBlue_07.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/ShotRed_00.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/ShotRed_00.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/ShotRed_01.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/ShotRed_01.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/ShotRed_02.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/ShotRed_02.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/ShotRed_03.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/ShotRed_03.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/ShotRed_04.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/ShotRed_04.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/ShotRed_05.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/ShotRed_05.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/ShotRed_06.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/ShotRed_06.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/ShotRed_07.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX/ShotRed_07.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026/VFX.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources/SakuraPolish2026.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Resources.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Runtime/SakuraPolish2026.cs | .cs | A | Див. обґрунтування | Компілюється; враховано RuntimeInitializeOnLoadMethod, AddComponent та reflection | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Runtime/SakuraPolish2026.cs.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026/Runtime.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraPolish2026.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraSeamlessWorld2026/Art/ReferenceGarden_NoUI_NoTowers.png | .png | B | Assets/ArcaneTowers/SakuraSeamlessWorld2026/Materials/ReferenceGarden_NoUI.mat | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraSeamlessWorld2026/Art/ReferenceGarden_NoUI_NoTowers.png.meta | .meta | B | Assets/ArcaneTowers/SakuraSeamlessWorld2026/Materials/ReferenceGarden_NoUI.mat | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraSeamlessWorld2026/Art.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraSeamlessWorld2026/Editor/SakuraSeamlessWorldInstaller2026.cs | .cs | C | Див. обґрунтування | Інструменти Editor, документація або резервна історія для підтримки | Зберегти |
| Assets/ArcaneTowers/SakuraSeamlessWorld2026/Editor/SakuraSeamlessWorldInstaller2026.cs.meta | .meta | C | Див. обґрунтування | Інструменти Editor, документація або резервна історія для підтримки | Зберегти |
| Assets/ArcaneTowers/SakuraSeamlessWorld2026/Editor.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraSeamlessWorld2026/Materials/ReferenceGarden_NoUI.mat | .mat | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraSeamlessWorld2026/Materials/ReferenceGarden_NoUI.mat.meta | .meta | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraSeamlessWorld2026/Materials.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraSeamlessWorld2026/Runtime/SakuraSeamlessWorld2026.cs | .cs | A | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | Компілюється; враховано RuntimeInitializeOnLoadMethod, AddComponent та reflection | Зберегти |
| Assets/ArcaneTowers/SakuraSeamlessWorld2026/Runtime/SakuraSeamlessWorld2026.cs.meta | .meta | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/SakuraSeamlessWorld2026/Runtime.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraSeamlessWorld2026.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraUI/Editor/InstallSakuraUI.cs | .cs | C | Див. обґрунтування | Інструменти Editor, документація або резервна історія для підтримки | Зберегти |
| Assets/ArcaneTowers/SakuraUI/Editor/InstallSakuraUI.cs.meta | .meta | C | Див. обґрунтування | Інструменти Editor, документація або резервна історія для підтримки | Зберегти |
| Assets/ArcaneTowers/SakuraUI/Editor/OnGUIReplacement.txt | .txt | C | Див. обґрунтування | Інструменти Editor, документація або резервна історія для підтримки | Зберегти |
| Assets/ArcaneTowers/SakuraUI/Editor/OnGUIReplacement.txt.meta | .meta | C | Див. обґрунтування | Інструменти Editor, документація або резервна історія для підтримки | Зберегти |
| Assets/ArcaneTowers/SakuraUI/Editor.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/SakuraUI.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/Scenes/BattleArena_Auto.unity | .unity | B | ProjectSettings/EditorBuildSettings.asset | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/Scenes/BattleArena_Auto.unity.meta | .meta | B | ProjectSettings/EditorBuildSettings.asset | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | .unity | B | ProjectSettings/EditorBuildSettings.asset | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity.meta | .meta | B | ProjectSettings/EditorBuildSettings.asset | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/Scenes.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/Scripts/Editor/ArcaneSceneBuilder.cs | .cs | C | Див. обґрунтування | Інструменти Editor, документація або резервна історія для підтримки | Зберегти |
| Assets/ArcaneTowers/Scripts/Editor/ArcaneSceneBuilder.cs.meta | .meta | C | Див. обґрунтування | Інструменти Editor, документація або резервна історія для підтримки | Зберегти |
| Assets/ArcaneTowers/Scripts/Editor.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/Scripts/Runtime/ArcaneGame.cs | .cs | A | Assets/ArcaneTowers/Scenes/BattleArena_Auto.unity, Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | Компілюється; враховано RuntimeInitializeOnLoadMethod, AddComponent та reflection | Зберегти |
| Assets/ArcaneTowers/Scripts/Runtime/ArcaneGame.cs.meta | .meta | B | Assets/ArcaneTowers/Scenes/BattleArena_Auto.unity, Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/Scripts/Runtime/ArcaneTower.cs | .cs | A | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | Компілюється; враховано RuntimeInitializeOnLoadMethod, AddComponent та reflection | Зберегти |
| Assets/ArcaneTowers/Scripts/Runtime/ArcaneTower.cs.meta | .meta | B | Assets/ArcaneTowers/Scenes/BattleArena_Sakura.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/ArcaneTowers/Scripts/Runtime.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers/Scripts.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/ArcaneTowers.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/Assets/ArcaneTowers/SakuraGraphics/ArtSheets/Environment_Reference.png | .png | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/Assets/ArcaneTowers/SakuraGraphics/ArtSheets/Environment_Reference.png.meta | .meta | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/Assets/ArcaneTowers/SakuraGraphics/ArtSheets/UI_Reference.png | .png | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/Assets/ArcaneTowers/SakuraGraphics/ArtSheets/UI_Reference.png.meta | .meta | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/Assets/ArcaneTowers/SakuraGraphics/ArtSheets/Units_Reference.png | .png | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/Assets/ArcaneTowers/SakuraGraphics/ArtSheets/Units_Reference.png.meta | .meta | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/Assets/ArcaneTowers/SakuraGraphics/ArtSheets/VFX_Reference.png | .png | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/Assets/ArcaneTowers/SakuraGraphics/ArtSheets/VFX_Reference.png.meta | .meta | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/Assets/ArcaneTowers/SakuraGraphics/ArtSheets.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Editor/InstallSakuraGraphics.cs | .cs | C | Assets/ArcaneTowers/SakuraGraphics/Editor/InstallSakuraGraphics.cs | Інструмент збережено в канонічній папці, GUID незмінний | Перенесено разом із meta |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Editor/InstallSakuraGraphics.cs.meta | .meta | C | Assets/ArcaneTowers/SakuraGraphics/Editor/InstallSakuraGraphics.cs.meta | Інструмент збережено в канонічній папці, GUID незмінний | Перенесено разом із meta |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Editor.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraEffects/Fireburst.png | .png | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraEffects/Fireburst.png.meta | .meta | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraEffects/Healing.png | .png | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraEffects/Healing.png.meta | .meta | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraEffects/MagicShot.png | .png | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraEffects/MagicShot.png.meta | .meta | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraEffects/Petals.png | .png | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraEffects/Petals.png.meta | .meta | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraEffects/Slash.png | .png | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraEffects/Slash.png.meta | .meta | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraEffects/Spawn.png | .png | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraEffects/Spawn.png.meta | .meta | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraEffects.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/ArcherBlue.png | .png | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/ArcherBlue.png.meta | .meta | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/ArcherRed.png | .png | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/ArcherRed.png.meta | .meta | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/DroneBlue.png | .png | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/DroneBlue.png.meta | .meta | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/DroneRed.png | .png | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/DroneRed.png.meta | .meta | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/GolemBlue.png | .png | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/GolemBlue.png.meta | .meta | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/GolemRed.png | .png | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/GolemRed.png.meta | .meta | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/WarriorBlue.png | .png | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/WarriorBlue.png.meta | .meta | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/WarriorRed.png | .png | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits/WarriorRed.png.meta | .meta | D | Заміщено канонічною Sakura-версією | Перевірено GUID, runtime-власника, дублікати та фінальний вигляд | Видалено разом із ресурсом/meta після fb39f2d |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Resources/SakuraUnits.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Resources.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/Assets/ArcaneTowers/SakuraGraphics/Runtime.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/Assets/ArcaneTowers/SakuraGraphics.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/Assets/ArcaneTowers.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/Assets.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/InputSystem_Actions.inputactions | .inputactions | B | ProjectSettings/EditorBuildSettings.asset | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/InputSystem_Actions.inputactions.meta | .meta | B | ProjectSettings/EditorBuildSettings.asset | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/Materials/EnemyTower.mat | .mat | B | Assets/_Recovery/0.unity, Assets/Scenes/BattleArena.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/Materials/EnemyTower.mat.meta | .meta | B | Assets/_Recovery/0.unity, Assets/Scenes/BattleArena.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/Materials/Grass.mat | .mat | B | Assets/_Recovery/0.unity, Assets/Scenes/BattleArena.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/Materials/Grass.mat.meta | .meta | B | Assets/_Recovery/0.unity, Assets/Scenes/BattleArena.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/Materials/PlayerTower.mat | .mat | B | Assets/_Recovery/0.unity, Assets/Scenes/BattleArena.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/Materials/PlayerTower.mat.meta | .meta | B | Assets/_Recovery/0.unity, Assets/Scenes/BattleArena.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/Materials/PlayerWarrior.mat | .mat | B | Assets/_Recovery/0.unity, Assets/Scenes/BattleArena.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/Materials/PlayerWarrior.mat.meta | .meta | B | Assets/_Recovery/0.unity, Assets/Scenes/BattleArena.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/Materials/Road.mat | .mat | B | Assets/_Recovery/0.unity, Assets/Scenes/BattleArena.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/Materials/Road.mat.meta | .meta | B | Assets/_Recovery/0.unity, Assets/Scenes/BattleArena.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/Materials/Water.mat | .mat | B | Assets/_Recovery/0.unity, Assets/Scenes/BattleArena.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/Materials/Water.mat.meta | .meta | B | Assets/_Recovery/0.unity, Assets/Scenes/BattleArena.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/Materials.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/Readme.asset | .asset | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/Readme.asset.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/Resources/ArcaneSakuraUI/Archer.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/Resources/ArcaneSakuraUI/Archer.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/Resources/ArcaneSakuraUI/Drone.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/Resources/ArcaneSakuraUI/Drone.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/Resources/ArcaneSakuraUI/Fireball.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/Resources/ArcaneSakuraUI/Fireball.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/Resources/ArcaneSakuraUI/Golem.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/Resources/ArcaneSakuraUI/Golem.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/Resources/ArcaneSakuraUI/Heal.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/Resources/ArcaneSakuraUI/Heal.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/Resources/ArcaneSakuraUI/Warrior.png | .png | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/Resources/ArcaneSakuraUI/Warrior.png.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/Resources/ArcaneSakuraUI.meta | .meta | B | Resources / runtime | Динамічне завантаження / включення в player; зберігається консервативно | Зберегти |
| Assets/Resources.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/SakuraArcherLegs_Auto.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/Scenes/BattleArena.unity | .unity | B | Див. обґрунтування | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/Scenes/BattleArena.unity.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/Scenes/SampleScene.unity | .unity | B | Див. обґрунтування | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/Scenes/SampleScene.unity.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/Scenes.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/Scripts/Buildings/Tower.cs | .cs | A | Assets/_Recovery/0.unity, Assets/Scenes/BattleArena.unity | Компілюється; враховано RuntimeInitializeOnLoadMethod, AddComponent та reflection | Зберегти |
| Assets/Scripts/Buildings/Tower.cs.meta | .meta | B | Assets/_Recovery/0.unity, Assets/Scenes/BattleArena.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/Scripts/Buildings.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/Scripts/Units/UnitCombat.cs | .cs | A | Assets/_Recovery/0.unity | Компілюється; враховано RuntimeInitializeOnLoadMethod, AddComponent та reflection | Зберегти |
| Assets/Scripts/Units/UnitCombat.cs.meta | .meta | B | Assets/_Recovery/0.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/Scripts/Units/UnitMovement.cs | .cs | A | Assets/_Recovery/0.unity, Assets/Scenes/BattleArena.unity | Компілюється; враховано RuntimeInitializeOnLoadMethod, AddComponent та reflection | Зберегти |
| Assets/Scripts/Units/UnitMovement.cs.meta | .meta | B | Assets/_Recovery/0.unity, Assets/Scenes/BattleArena.unity | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/Scripts/Units.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/Scripts.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/Settings/Build Profiles/Windows.asset | .asset | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/Settings/Build Profiles/Windows.asset.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/Settings/Build Profiles.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/Settings/DefaultVolumeProfile.asset | .asset | B | Assets/Settings/UniversalRenderPipelineGlobalSettings.asset | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/Settings/DefaultVolumeProfile.asset.meta | .meta | B | Assets/Settings/UniversalRenderPipelineGlobalSettings.asset | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/Settings/Mobile_Renderer.asset | .asset | B | Assets/Settings/Mobile_RPAsset.asset | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/Settings/Mobile_Renderer.asset.meta | .meta | B | Assets/Settings/Mobile_RPAsset.asset | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/Settings/Mobile_RPAsset.asset | .asset | B | ProjectSettings/QualitySettings.asset | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/Settings/Mobile_RPAsset.asset.meta | .meta | B | ProjectSettings/QualitySettings.asset | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/Settings/PC_Renderer.asset | .asset | B | Assets/Settings/PC_RPAsset.asset | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/Settings/PC_Renderer.asset.meta | .meta | B | Assets/Settings/PC_RPAsset.asset | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/Settings/PC_RPAsset.asset | .asset | B | ProjectSettings/QualitySettings.asset | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/Settings/PC_RPAsset.asset.meta | .meta | B | ProjectSettings/QualitySettings.asset | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/Settings/SampleSceneProfile.asset | .asset | B | Assets/_Recovery/0.unity, Assets/Scenes/BattleArena.unity, Assets/Scenes/SampleScene.unity, Assets/Settings/Mobile_RPAsset.asset, Assets/Settings/PC_RPAsset.asset | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/Settings/SampleSceneProfile.asset.meta | .meta | B | Assets/_Recovery/0.unity, Assets/Scenes/BattleArena.unity, Assets/Scenes/SampleScene.unity, Assets/Settings/Mobile_RPAsset.asset, Assets/Settings/PC_RPAsset.asset | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/Settings/UniversalRenderPipelineGlobalSettings.asset | .asset | B | ProjectSettings/GraphicsSettings.asset | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/Settings/UniversalRenderPipelineGlobalSettings.asset.meta | .meta | B | ProjectSettings/GraphicsSettings.asset | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/Settings.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/TutorialInfo/Editor/ReadmeEditor.cs | .cs | C | Див. обґрунтування | Інструменти Editor, документація або резервна історія для підтримки | Зберегти |
| Assets/TutorialInfo/Editor/ReadmeEditor.cs.meta | .meta | C | Див. обґрунтування | Інструменти Editor, документація або резервна історія для підтримки | Зберегти |
| Assets/TutorialInfo/Editor.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/TutorialInfo/Icons/URP.png | .png | B | Assets/Readme.asset | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/TutorialInfo/Icons/URP.png.meta | .meta | B | Assets/Readme.asset | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/TutorialInfo/Icons.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/TutorialInfo/Layout.wlt | .wlt | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/TutorialInfo/Layout.wlt.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/TutorialInfo/Readme.cs | .cs | A | Assets/Readme.asset | Компілюється; враховано RuntimeInitializeOnLoadMethod, AddComponent та reflection | Зберегти |
| Assets/TutorialInfo/Readme.cs.meta | .meta | B | Assets/Readme.asset | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/TutorialInfo/StyleSheets/ReadmeEditor.uss | .uss | B | Assets/Readme.asset | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/TutorialInfo/StyleSheets/ReadmeEditor.uss.meta | .meta | B | Assets/Readme.asset | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/TutorialInfo/StyleSheets/ReadmeEditorDark.uss | .uss | B | Assets/Readme.asset | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/TutorialInfo/StyleSheets/ReadmeEditorDark.uss.meta | .meta | B | Assets/Readme.asset | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/TutorialInfo/StyleSheets/ReadmeEditorLight.uss | .uss | B | Assets/Readme.asset | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/TutorialInfo/StyleSheets/ReadmeEditorLight.uss.meta | .meta | B | Assets/Readme.asset | GUID-посилання або сцена, включно з неактивними й recovery | Зберегти |
| Assets/TutorialInfo/StyleSheets.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Assets/TutorialInfo.meta | .meta | E | Див. обґрунтування | Відсутність вхідного GUID не доводить невикористання; залишити | Зберегти |
| Packages/manifest.json | .json | A | Див. обґрунтування | Конфігурація Unity / залежності компіляції | Зберегти |
| Packages/packages-lock.json | .json | A | Див. обґрунтування | Конфігурація Unity / залежності компіляції | Зберегти |
| ProjectSettings/AudioManager.asset | .asset | A | Див. обґрунтування | Конфігурація Unity / залежності компіляції | Зберегти |
| ProjectSettings/ClusterInputManager.asset | .asset | A | Див. обґрунтування | Конфігурація Unity / залежності компіляції | Зберегти |
| ProjectSettings/DynamicsManager.asset | .asset | A | Див. обґрунтування | Конфігурація Unity / залежності компіляції | Зберегти |
| ProjectSettings/EditorBuildSettings.asset | .asset | A | Див. обґрунтування | Конфігурація Unity / залежності компіляції | Зберегти |
| ProjectSettings/EditorSettings.asset | .asset | A | Див. обґрунтування | Конфігурація Unity / залежності компіляції | Зберегти |
| ProjectSettings/GraphicsSettings.asset | .asset | A | Див. обґрунтування | Конфігурація Unity / залежності компіляції | Зберегти |
| ProjectSettings/InputManager.asset | .asset | A | Див. обґрунтування | Конфігурація Unity / залежності компіляції | Зберегти |
| ProjectSettings/MemorySettings.asset | .asset | A | Див. обґрунтування | Конфігурація Unity / залежності компіляції | Зберегти |
| ProjectSettings/MultiplayerManager.asset | .asset | A | Див. обґрунтування | Конфігурація Unity / залежності компіляції | Зберегти |
| ProjectSettings/NavMeshAreas.asset | .asset | A | Див. обґрунтування | Конфігурація Unity / залежності компіляції | Зберегти |
| ProjectSettings/PackageManagerSettings.asset | .asset | A | Див. обґрунтування | Конфігурація Unity / залежності компіляції | Зберегти |
| ProjectSettings/Packages/com.unity.ai.assistant/Settings.json | .json | A | Див. обґрунтування | Конфігурація Unity / залежності компіляції | Зберегти |
| ProjectSettings/Physics2DSettings.asset | .asset | A | Див. обґрунтування | Конфігурація Unity / залежності компіляції | Зберегти |
| ProjectSettings/PhysicsCoreProjectSettings2D.asset | .asset | A | Див. обґрунтування | Конфігурація Unity / залежності компіляції | Зберегти |
| ProjectSettings/PresetManager.asset | .asset | A | Див. обґрунтування | Конфігурація Unity / залежності компіляції | Зберегти |
| ProjectSettings/ProjectAuditorSettings.asset | .asset | A | Див. обґрунтування | Конфігурація Unity / залежності компіляції | Зберегти |
| ProjectSettings/ProjectSettings.asset | .asset | A | Див. обґрунтування | Конфігурація Unity / залежності компіляції | Зберегти |
| ProjectSettings/ProjectVersion.txt | .txt | A | Див. обґрунтування | Конфігурація Unity / залежності компіляції | Зберегти |
| ProjectSettings/QualitySettings.asset | .asset | A | Див. обґрунтування | Конфігурація Unity / залежності компіляції | Зберегти |
| ProjectSettings/SceneTemplateSettings.json | .json | A | Див. обґрунтування | Конфігурація Unity / залежності компіляції | Зберегти |
| ProjectSettings/ShaderGraphSettings.asset | .asset | A | Див. обґрунтування | Конфігурація Unity / залежності компіляції | Зберегти |
| ProjectSettings/TagManager.asset | .asset | A | Див. обґрунтування | Конфігурація Unity / залежності компіляції | Зберегти |
| ProjectSettings/TimeManager.asset | .asset | A | Див. обґрунтування | Конфігурація Unity / залежності компіляції | Зберегти |
| ProjectSettings/UnityConnectSettings.asset | .asset | A | Див. обґрунтування | Конфігурація Unity / залежності компіляції | Зберегти |
| ProjectSettings/URPProjectSettings.asset | .asset | A | Див. обґрунтування | Конфігурація Unity / залежності компіляції | Зберегти |
| ProjectSettings/VersionControlSettings.asset | .asset | A | Див. обґрунтування | Конфігурація Unity / залежності компіляції | Зберегти |
| ProjectSettings/VFXManager.asset | .asset | A | Див. обґрунтування | Конфігурація Unity / залежності компіляції | Зберегти |
| ProjectSettings/XRSettings.asset | .asset | A | Див. обґрунтування | Конфігурація Unity / залежності компіляції | Зберегти |
| SakuraUI_Backups_2026/ArcaneGame_BEFORE_UI2.cs.txt | .txt | C | Див. обґрунтування | Інструменти Editor, документація або резервна історія для підтримки | Зберегти |
| SakuraUI_Backups_2026/ArcanePixelPolish_BEFORE_UI2.cs.txt | .txt | C | Див. обґрунтування | Інструменти Editor, документація або резервна історія для підтримки | Зберегти |
| UnityProjects.slnx | .slnx | D | Див. обґрунтування | Генерований IDE-файл; Unity відновлює його, не потрібний вихідному проєкту | Видалити після backup commit |

## Поточний стан після очищення варіантів

Другий прохід авторизовано користувачем: залишити останній актуальний вигляд. Видалено ще 24 зображення та 24 відповідні meta; перенесено Editor-інсталятор разом із meta, прибрано старі завантаження лучниці. Жодних змін правил бою, сцен, Packages або ProjectSettings. Деталі й точні списки — Audit/LATEST_VARIANTS.md, Audit/duplicate_cleanup_plan.json, Audit/removed_duplicate_files.txt. Підтверджено 0 конфліктів ключів Resources, 23 PASS у Play Mode. Початкова таблиця містить також видалені файли з оновленою категорією D; фінальний поточний список — Audit/final_source_inventory.csv. Початковий аудит GUID та локальних кешів збережено як історичні знімки. Фактичну цілісність після другого проходу описує Audit/source_integrity.json.
