# Unity validation — latest variants, 2026-12-09

Unity 6000.6.5f1, batchmode/nographics, exit code 0. Edit Mode: 113 PASS, 0 FAIL; усі 6 сцен відкрито, Missing Scripts на GameObject=0. Play Mode: 23 PASS, 0 FAIL.

- PASS Final scene ArcaneGame initialized
- PASS Six valid tower references
- PASS Main menu pauses game before Play
- PASS Japanese music imported
- PASS Four user battle sounds imported
- PASS Play action completes countdown and enables battle
- PASS Deploy card Warrior
- PASS Deploy card Archer
- PASS Deploy card Golem
- PASS Deploy card Drone
- PASS Four original unit types spawned
- PASS Fireball damages enemy
- PASS Heal restores ally HP
- PASS Units move toward lane targets
- PASS Latest archer art and animation for Player
- PASS Latest archer art and animation for Enemy
- PASS Target selection and melee damage
- PASS Timer advances; energy in range
- PASS AI plays an affordable card
- PASS Enemy fortress destruction => victory
- PASS Player fortress destruction => defeat
- PASS Equal towers at timeout => draw
- PASS Restart restores playable state

Початкових NUnit fixtures у Assets не знайдено; це інтеграційні перевірки у справжньому Editor / Play Mode. Зокрема перевірено, що видимі спрайти обох лучниць мають текстури саме канонічних Ally.png/Enemy.png та компонент SakuraUnitMotion.

У логу Audit_Unity_LatestVariants.log немає error CS, NullReferenceException, MissingReferenceException або FAIL; є попередження застарілих API та службові повідомлення Unity. Зберігаються 11 початкових unresolved GUID у графічних налаштуваннях. Візуальну якість, звучання та standalone build headless-перевірка не підтверджує. Локальні повні логи не включаються до Git.
