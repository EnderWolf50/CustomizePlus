# CustomizePlus Taiwan API 13 maintenance

## Lineage

- Upstream: <https://github.com/Aether-Tools/CustomizePlus> (remote `upstream`, branch `main`). Fork: remote `origin`, default branch `api13`.
- Base: `0f3dfba34c0bdd60f2d098de7ac3e3253a84fc04` ("[CI] Updating repo.json for 2.0.9.1", 2025-11-28). `git describe` gives `2.0.9.1-1-g0f3dfba`. At this commit `CustomizePlus/CustomizePlus.csproj` uses `Dalamud.NET.Sdk/13.1.0` and `net9.0-windows`, and `CustomizePlus/CustomizePlus.json` declares `DalamudApiLevel` 13.
- Evidence: the next upstream commit, `ad7f4dfbea7c7f4ca02b3dc7587d4f7ae771d92e` ("7.4 and API 14 (#91)", 2025-12-19), has the base as its first parent. It moves `Dalamud.NET.Sdk` from 13.1.0 to 14.0.1, `DalamudApiLevel` from 13 to 14, and every submodule to its API 14 revision.
- Submodules at the base: `ECommonsLite` `7ad17f0`, `OtterGui` `18e62ab` (with `OtterGuiInternal` `49631aa`), `Penumbra.Api` `704d62f`, `Penumbra.String` `4aac62e`, all upstream. `Penumbra.GameData` is replaced, see Changes.
- Other remotes compared: `reference` = `cycleapple/CustomizePlus`, branches `api13-tw` (tip `613ab95`, merge base `43eaa9ee` = tag 2.0.7.23) and `fix-non-western-clients` (tip `c8563ea`). Their Penumbra.GameData changes live in `cycleapple/Penumbra.GameData` branches `api13-tw-customizeplus` (tip `62e4a58`, merge base `fd875c4`) and `fix-non-western-clients-cp`.

## Changes

- `.gitmodules`, `submodules/Penumbra.GameData`: the submodule points at `https://github.com/EnderWolf50/Penumbra.GameData.git` branch `api13-customizeplus`, commit `ca42694761f46c025413d61e30c1a228782d61c3`. That branch is the base's pin `1bb6210d7cba0e3091bbb5a13b901c62e72280e9` plus two commits cherry-picked unchanged from the fork's `api13` branch (shared with Glamourer and Penumbra):
  - `0b173b0` (from `6eb2c36`, patch-id `69fafd860ebbbb7291b3b8f2032242a7dfb31900`), `Actors/ActorIdentifierFactory.cs` and `Actors/ActorManager.cs`: on `ClientLanguage.TraditionalChinese` only, player and retainer names also pass as one part of up to six letters. The Taiwan client's own rule (`Lobby` row 1984) reads "角色名字只能使用中文和英文字母。長度在1～6個字元之間。". Upstream requires "Forename Surname" with a space. `Actor.GetIdentifier` creates players with checks on, so without this every Taiwan player resolves to an invalid identifier and no profile applies.
  - `ca42694` (from `36e41ee`, patch-id `00c3356e69a56b045a8bb3f56974411580a70af5`), `DataContainers/DictWorld.cs`: on the Taiwan client, the world dictionary also keeps rows with `UserType` 151 and `RowId` >= 4028, and the `Worlds` data share moves from V9 to V10. The Taiwan `World` sheet marks its eight worlds (4028 伊弗利特 through 4035 泰坦) `IsPublic = false` with non-Latin names, so upstream's filter drops them. `VerifyWorld` then rejects every Taiwan home world, and the world picker in the character assignment UI lists none.

- Traditional Chinese (Taiwan) interface localization: added `CustomizePlus/Loc.cs` and the catalog `CustomizePlus/Localization/zh-TW.json` (470 entries, embedded in `CustomizePlus.csproj`), called `Loc.Init`/`Loc.Dispose` in `Plugin.cs`, and recorded the string audit in `docs/zh-TW-inventory.tsv`. `Loc.T` shows Chinese only while Dalamud's `UiLanguage` is `tw`, and English otherwise. Wrapped the chat output and command help in `Core/Services/CommandService.cs`, the notifications, popups, plugin state messages, the settings, profile, template and bone editor tabs, the debug tabs and the changelog entries. The precision slider format in `BoneEditorPanel.cs` became two templates (`{0} Place`, `{0} Places`) instead of a plural suffix, and the reset and revert tooltips pass the translated attribute name. `CustomizePlus.GameData` has no catalog, so the actor type suffix from `TypeToString` is translated at its call site in `ProfilePanel.cs` (` (Bell)`, ` (Mannequin)`, ` (Retainer)`, ` (NPC)`; the owned-object suffixes stay English). Hard-coded `Punchline` and `Description` in `CustomizePlus/CustomizePlus.json`. Bone names, template and profile names, IPC, persisted keys and the support info stay English, as do strings drawn inside the OtterGui and ECommonsLite submodules.
- Traditional Chinese gap pass: in `BoneEditorPanel.cs`, replaced `BoneData.BoneFamily.ToString()` group headers and favorite-row family tags with an explicit localized switch (`GetBoneFamilyName`), replaced `Loc.T(_editingAttribute.ToString())` with an explicit switch (`GetBoneAttributeName`), and wrapped `BoneData.DisplayableFamilies` tooltips at draw time; in `ProfilePanel.cs`, localized owned-object actor suffixes (` (Mount)`, ` (Companion)`, ` (Accessory)`, ` (Owned {0})`). Updated `CustomizePlus/Localization/zh-TW.json` (502 entries) and `docs/zh-TW-inventory.tsv`.
- `CustomizePlus/Templates/Data/Template.cs`, `CustomizePlus/UI/Windows/MainWindow/Tabs/Templates/TemplateFileSystemSelector.cs`: templates of version 6 and 7, which newer Customize+ writes into share strings and Penumbra `.pcp` files, load like version 5. Upstream (`main`, `Constants.TemplateVersion` 7) only adds `Source` and `FileSystemPath` to the version 5 fields and keeps `Bones` unchanged (`Template.LoadV6`/`LoadV7`); this branch has neither concept, so both are ignored. Before, the clipboard import showed `ClipboardDataUnsupported` and a `.pcp` import dropped its Customize+ template with a load error. Templates this branch saves stay version 5.

Reference changes not ported:

- Excel language workaround (`8973091`, `e18acce`, `bea1bc2`, `54db270`, `b0478d2`, `6fc78dd`, and `GetSafeLanguage`/`GetSafeExcelSheet` in its Penumbra.GameData and `CustomizePlus.GameData/ReverseSearchDictionaries`): not needed with this machine's Taiwan Dalamud. `ClientLanguageExtensions.ToLumina(TraditionalChinese)` returns Lumina `TraditionalChinese` (probed against `$DALAMUD_HOME/Dalamud.dll`), so `GetExcelSheet<T>(Language)` loads the Taiwan pages.
- `d87ab15` (`VerifyWorld` accepts any non-zero world): replaced by the `DictWorld` fix above, which keeps upstream's check on other clients.
- `6ae475c` name and world handling: replaced by the shared commits above, which gate on the Taiwan client.
- `d37ddd4` Traditional Chinese interface localization: skipped (no translation).
- `5b4c91c`, `137478b` and the version bumps in the other commits: packaging metadata, skipped.
- `613ab95` template picker with no templates: upstream already fixed it in `77ec6e3`, which the base contains.

Checked and left unchanged:

- `CustomizePlus/Profiles/ProfileManager.ProfileLoading.cs` migrates V4 profiles to players only for two-word names. V4 profiles predate the Taiwan client, so no Taiwan profile takes that path.
- `CustomizePlus/Core/Extensions/StringExtensions.cs` (`Incognify`) shortens names in logs only.
- Traditional Chinese review fix: `(Accessory)` reads 時尚配件 (Addon:13671), as the game and Penumbra write it.
- Kept-English decisions: the nouns `profile`/`profiles` and `template`/`templates` that the profile and template selectors pass to OtterGui's delete button go through `Loc.T` (設定檔, 範本); the game World reads 伺服器 per the glossary (a changelog line). Bone display names stay English (decision returned to the user).

## Build and package

`$DALAMUD_HOME` (machine-local environment variable) points at the Taiwan Dalamud API 13 injector directory. The commands pass it explicitly as `DalamudLibPath`.

```bash
git -c url.https://github.com/.insteadOf=git@github.com: submodule update --init --recursive
dotnet restore CustomizePlus/CustomizePlus.csproj --locked-mode "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
dotnet build CustomizePlus/CustomizePlus.csproj -c Release --no-restore "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
```

Last verified build: 2026-11-27, commit `1c3c3f770be9212901b64c9dd1c4125f137a7534`. Only docs sit on top of it, so the source is identical.

- `DalamudApiLevel`: 13.
- `AssemblyVersion`: 2.0.0.0. Upstream's CI injects the version from the release tag (`-p:Version=<tag>`), and the project itself says 2.0.0.0. The base's release tag is 2.0.9.1.
- Package: `CustomizePlus/bin/Release/CustomizePlus/latest.zip`.
- `latest.zip` SHA-256: `1e84315acc2145f8b5930ec63eb9be56a8a31af95673c8d5c732cbc9ec83ff69`.

Signature scan (`scripts/sigscan.py` in the home repo, against the Taiwan `ffxiv_dx11.exe`): 99 distinct patterns, 0 missing (94 in `submodules/Penumbra.GameData/Signatures.cs`, 3 in `CustomizePlus/Game/Services/GPose/ExternalTools/PosingModeDetectService.cs`, 2 in `CustomizePlus/Core/Data/Constants.cs`). The plugin defines no fixed memory offsets of its own. The `[FieldOffset]` structs in Penumbra.GameData describe identifiers, file formats and equipment data, and the reference changed none of them.

Ad-hoc focused verification against the Taiwan assemblies and sheets: upstream `VerifyPlayerName` rejected the Taiwan name shapes, while the patched check accepted them on `TraditionalChinese` and still rejected them on `English`. The patched `DictWorld` rule keeps worlds 4028 to 4035 on Taiwan (95 to 103 worlds) and leaves the test worlds 4000 to 4027 out.

## Runtime verification

Confirmed in game: none.

Pending in the Taiwan client:

- Load Customize+ with no hook failure (the render and movement hooks come from `CustomizePlus/Core/Data/Constants.cs`).
- A profile assigned to the current character applies, and the character assignment UI lists the Taiwan worlds.
- A profile for another Taiwan player, and an owned companion or mount, applies.
- With Glamourer and Penumbra loaded, in either load order, Taiwan world names still show.
- GPose enter and exit detection, and the Anamnesis and Brio posing detection.
- LoporritSync's profile sync over Customize+ IPC.
- With Dalamud language `tw`, the main window tabs, settings, profile and template panels (including owned-actor suffixes), bone editor (including bone family group headers, family tooltips, and reset/revert attribute tooltips), popups, `/customize` chat output and the changelog show Traditional Chinese; after switching Dalamud to English they show English again.
- Review fix: an owned ornament's profile entry shows 時尚配件 under `tw`.
- Kept-English decisions: under `tw`, hover the delete button in the Profiles and Templates tabs: the tooltip names 設定檔 or 範本 inside OtterGui's English sentence; with English it is upstream's text.

## Rebase policy

Do not move `api13` across the API 14 transition `ad7f4df`. The base is its first parent, so no newer upstream revision stays on API 13. Review and cherry-pick later upstream fixes one by one, only once their API 13 compatibility is shown. When the shared Penumbra.GameData fixes change on the fork's `api13`, cherry-pick the new commits onto `api13-customizeplus` and check that the patch-ids match.
