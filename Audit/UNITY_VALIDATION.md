# Unity validation — 2026-12-09

Unity 6000.6.5f1; batchmode, nographics. Final validation process exit code: 0.

Edit Mode integration: 113 PASS, 0 FAIL; all six scenes opened, Missing Scripts=0. Serialized component references were checked.

Play Mode integration: 21 PASS, 0 FAIL.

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
- PASS Target selection and melee damage
- PASS Timer advances; energy in range
- PASS AI plays an affordable card
- PASS Enemy fortress destruction => victory
- PASS Player fortress destruction => defeat
- PASS Equal towers at timeout => draw
- PASS Restart restores playable state

No original NUnit test assemblies or fixtures were found in Assets. These are custom Editor / Play Mode integration checks, not NUnit results.

The first import compiled original sources/packages successfully; the first added validator used a removed API and was corrected to EntityId before the successful run. Existing CS0618 warnings remain. The final run contained no C# errors, NullReferenceException, MissingReferenceException or failed integration checks. Service licensing 404 messages and missing native extensions for WindowsStandalone/WebGL appear in the log. No standalone player build was attempted.

11 unresolved asset GUID references remain (four VolumeProfile scripts and seven probe-volume resources), all present before cleanup. See unresolved_guids_unity.txt. No graphics settings were rewritten. Headless tests cannot establish visual quality, audible playback, mouse hitboxes, animation appearance, a full four-minute match, or player-build behavior.
