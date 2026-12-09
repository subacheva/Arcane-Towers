ARCANE TOWERS — чотири вибрані звуки Pixabay

Це пакет підключення (а НЕ копії MP3). Оригінальні аудіофайли від Pixabay в архіві відсутні: їх неможливо отримати з цього середовища.

1. Розпакувати ZIP та скопіювати вміст Assets\ArcaneTowers до D:\UnityProjects\Assets\ArcaneTowers\.
2. Завантажити чотири MP3 із Pixabay вручну за посиланнями нижче.
3. Скопіювати ВСІ 4 MP3 (без перейменування) до:
D:\UnityProjects\Assets\ArcaneTowers\SakuraAudio2026\Resources\SakuraAudio2026\UserSFX\
4. Unity автоматично імпортує файли. Перезапустити Play.

САМУРАЙ: https://pixabay.com/sound-effects/film-special-effects-swords-423819/
ЛУЧНИЦЯ: https://pixabay.com/sound-effects/film-special-effects-arrow-body-impact-146419/
FIREBALL: https://pixabay.com/sound-effects/film-special-effects-fireball-whoosh-5-179129/
HEAL: https://pixabay.com/sound-effects/film-special-effects-084373-heal-36672/

Файли мають містити ID треку або назву в назві файлу.
При відсутності конкретного MP3 продовжує грати попередній звуковий ефект.
Решта музики, звуків і механіки НЕ змінюються.

Перевірка в Unity: Console має повідомляти «Sakura Audio: ... selected ...» для кожного знайденого звуку.

Резервна копія: перед заміною зберегти поточний SakuraAudioDirector2026.cs на диску D: ПОЗА папкою Assets.
Відкат: повернути старий SakuraAudioDirector2026.cs.
