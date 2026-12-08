---
paths:
  - "Behaviors/*Patch*.cs"
  - "Contacts/*Patch*.cs"
  - "SubModule.cs"
---
# Harmony patches

- Never patch a method of `Agent` or another engine type with action-index statics through `PatchAll` at module load. It breaks every character model for the session. -> `docs/engine-facts.md#harmony-and-load-order`
- An engine-type patch has no `[HarmonyPatch]` attribute. It has an `ApplyLate(Harmony)` method, called from `SubModule.OnMissionBehaviorInitialize`.
- Never create `ActionIndexCache` in a static field initializer.
- Patch campaign-behavior and model methods freely at load.
- A patch on another mod's code is a T3 decision. Prefer reflection calls with a vanilla fallback (`ProceduralScenesBridge`).
- Every prefix that returns `false` logs once why it skipped the original.

<!-- The matching test in scripts/check_conventions.py fails when a file other than the ApplyLate ones declares [HarmonyPatch(typeof(Agent) -->
