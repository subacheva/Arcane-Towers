ARCANE TOWERS — SAKURA PAGODAS

Встановлення (на робочій резервній копії):
1. Зупини Play і закрий Unity.
2. Відкрий ZIP та скопіюй папку Assets у корінь Unity-проєкту (поряд з папками Packages та ProjectSettings). Об'єднай папки.
3. Відкрий Unity та сцену BattleArena_Sakura.
4. У меню Arcane Towers -> Sakura Pagodas -> Apply To Open Scene.
5. Ctrl+S, далі Play. Перевір картки, HP, Restart і бойові атаки.

Пакет не містить і не замінює ArcaneGame.cs чи ArcaneTower.cs.
Він створює під кожною з 6 башт дочірній SakuraPagodaArt та вимикає лише MeshRenderer старої графіки.
Можна натиснути Apply повторно: дублікати не створюються.
Перед повторними змінами сцени можна скористатися Ctrl+Z (одразу після Apply).

Якщо старий JapaneseTowerVisual_v6 уже є, він може накладатися поверх нових пагод; спочатку вимкни його SpriteRenderer, НЕ чіпаючи ArcaneTower.
