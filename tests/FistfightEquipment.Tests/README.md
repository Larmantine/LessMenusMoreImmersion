Run `dotnet run --project tests/FistfightEquipment.Tests -c Release` with the .NET 10 SDK.

The runner links the production equipment behavior and uses small game doubles to check temporary weapon ownership, early and late followers, unrelated fights, re-equipping, ammunition, failed startup, removed agents, restoration errors, and repeated mission cleanup. It does not simulate native combat, animations, collisions, or other mods.

In-game release checks: start a street fistfight with an armed companion following; confirm both fight unarmed, cannot pick up weapons, and regain their original gear afterward. Repeat after defeat and leaving the scene, then check an armed raider encounter still uses weapons. Check the pushing report with and without RBM separately.
