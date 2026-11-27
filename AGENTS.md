# CustomizePlus Taiwan API 13 branch

`api13` keeps Aether-Tools/CustomizePlus at its last Dalamud API 13 revision for the Taiwan client (game 7.3), plus the changes in `docs/TW_API13_CHANGES.md`. Read that record before changing this branch.

## Invariants

- `submodules/Penumbra.GameData` tracks `EnderWolf50/Penumbra.GameData` branch `api13-customizeplus`. Its two Taiwan commits must stay patch-identical (`git patch-id --stable`) to the ones on that fork's `api13` branch, which Glamourer and Penumbra use. The three plugins share Dalamud data-share labels such as `Penumbra.GameData.Worlds.TraditionalChinese.V10`, so whichever plugin loads first serves its world list to the others.
- Do not change the IPC surface under `CustomizePlus/Api`: other plugins, LoporritSync among them, call it.
