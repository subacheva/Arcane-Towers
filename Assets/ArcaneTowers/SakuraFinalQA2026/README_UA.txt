ARCANE TOWERS - FINAL MOTION / AUDIO / QA 2026
===============================================
ОДИН ZIP з інсталяцією. Файли в Assets/ArcaneTowers потрібно скопіювати
до D:\UnityProjects\Assets\ArcaneTowers (об'єднати папки / замінити тільки файли з архіву).

1. Перед встановленням: зупини Play, Ctrl+S, ЗАКРИЙ UNITY та зроби копію
   поточної робочої папки Assets на диск D: поза UnityProjects.
2. В архіві відкрий Assets > ArcaneTowers. Скопіюй УМІСТ у
   D:\UnityProjects\Assets\ArcaneTowers.
3. Відкрий Unity. Вибери Arcane Towers > Final QA > Run Read-Only Checks.
4. Завантаж улюблену МУЗИКУ (MP3) зі сторінки:
   https://pixabay.com/music/high-non-rhythmic-drones-japan-asia-music-349859/
   Назва: Japan Asia Music; автор: Tunetank; 5:41; Content ID registered.
   Скопіюй MP3 без перейменування в:
   D:\UnityProjects\Assets\ArcaneTowers\SakuraAudio2026\Resources\SakuraAudio2026\UserMusic
   Unity сам імпортує її. Перезапусти Play.
   Файл музики НЕ ВКЛЮЧЕНИЙ до архіву: тут немає доступу до MP3.
   Щоб звучав САМЕ цей трек, завантаж його особисто з Pixabay.
   Стара мелодія після цього вимкнена; якщо MP3 ще немає, фонової музики не буде.
5. Натисни Play: музика повинна грати вже в головному меню, продовжуватись
   під час 3-2-1 і бою, не зупинятись на паузі; вимикатись під час
   Victory / Defeat / Draw. Музика тихіша за удари й заклинання.
6. Перевір самурая, лучницю, голема, дрона, Fireball, Heal, башти,
   4 доступні карти з 6, енергію 0-10, 1х/2х регенерацію, AI,
   перемогу/поразку/нічию, Restart і повернення до меню.

УВАГА:
- Пакет НЕ редагує ArcaneGame.cs, ArcaneTower.cs, PixelPolish2026, головне меню,
  поточну арену, спрайт лучниці або колайдери.
- Ресурси існуючих анімацій і VFX повторно включені для цілісності архіву;
  працюючі runtime скрипти SakuraMotion2026 і SakuraPolish2026 залишаються як є.
- Заміна існуючого SakuraAudioDirector2026.cs необхідна для треку з Pixabay.
- Ніякі автотести без Unity не гарантують коректну поведінку у фінальній збірці.
- Не додавай дублікати вкладених Assets/Assets.
- Якщо в Unity з'являться червоні помилки: закрий Unity, віднови резервну копію;
  не видаляй папки всієї гри.

Licensing: Pixabay Content License — використання у складі гри допускається,
але перепродаж або поширення музики як окремого MP3 заборонені.
Track page identifies recording as Content ID registered.
