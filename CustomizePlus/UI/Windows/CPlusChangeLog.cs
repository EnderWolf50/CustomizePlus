using CustomizePlus.Configuration.Data;
using OtterGui.Widgets;

namespace CustomizePlus.UI.Windows;

public class CPlusChangeLog
{
    public const int LastChangelogVersion = 0;
    private readonly PluginConfiguration _config;
    public readonly Changelog Changelog;

    public CPlusChangeLog(PluginConfiguration config)
    {
        _config = config;
        Changelog = new Changelog(Loc.T("Customize+ update history"), ConfigData, Save);

        Add2_0_0_0(Changelog);
        Add2_0_1_0(Changelog);
        Add2_0_2_2(Changelog);
        Add2_0_3_0(Changelog);
        Add2_0_4_0(Changelog);
        Add2_0_4_1(Changelog);
        Add2_0_4_4(Changelog);
        Add2_0_5_0(Changelog);
        Add2_0_6_0(Changelog);
        Add2_0_6_3(Changelog);
        Add2_0_7_0(Changelog);
        Add2_0_7_2(Changelog);
        Add2_0_7_9(Changelog);
        Add2_0_7_15(Changelog);
        Add2_0_7_16(Changelog); 
        Add2_0_7_23(Changelog);
        Add2_0_7_27(Changelog);
        Add2_0_8_0(Changelog);
        Add2_0_8_2(Changelog);
        Add2_0_8_4(Changelog);
        Add2_0_9_0(Changelog);
    }

    private (int, ChangeLogDisplayType) ConfigData()
        => (_config.ChangelogSettings.LastSeenVersion, _config.ChangelogSettings.ChangeLogDisplayType);

    private void Save(int version, ChangeLogDisplayType type)
    {
        _config.ChangelogSettings.LastSeenVersion = version;
        _config.ChangelogSettings.ChangeLogDisplayType = type;
        _config.Save();
    }
    private static void Add2_0_9_0(Changelog log)
        => log.NextVersion("Version 2.0.9.0")
        .RegisterEntry(Loc.T("Added ability to apply separate scaling to child bones when propagation is enabled on a bone. (by Midona)"))
        .RegisterEntry(Loc.T("When enabling transformations propagation on \"Scale\" option you will now see an additional \"Child Bones\" entry appear which gives you finer control over scale of the bones. This can be especially useful for modifying shape of character tail."), 1);
    
    private static void Add2_0_8_4(Changelog log)
        => log.NextVersion("Version 2.0.8.4")
        .RegisterEntry(Loc.T("Accessories can now be manipulated by Customize+. (by Caraxi)"))
        .RegisterEntry(Loc.T("The extent of possible manipulations depends on the chosen accessory."), 1)
        .RegisterEntry(Loc.T("Bones with their values set to 0 will no longer be removed from the editor when \"Show Live Bones\" is off and option to apply transformation to children is on. (by Caraxi and Risa) (2.0.8.3)"));

    private static void Add2_0_8_2(Changelog log)
        => log.NextVersion("Version 2.0.8.2")
        .RegisterEntry(Loc.T("Improved stability of Penumbra PCP integration. (by abelfreyja)"))
        .RegisterEntry(Loc.T("Customize+ will now show warning in the menu bar if it cannot connect to Penumbra. (by Risa)"), 1)
        .RegisterEntry(Loc.T("Fixed root position reset applying when it shouldn't. (by abelfreyja)"))
        .RegisterEntry(Loc.T("Fixed profile folders resetting. (by Risa)"));

    private static void Add2_0_8_0(Changelog log)
        => log.NextVersion("Version 2.0.8.0")
        .RegisterHighlight(Loc.T("Added support for Penumbra PCP files. (by abelfreyja)"))
        .RegisterEntry(Loc.T("This feature is enabled by default and can be disabled in Settings -> Integrations menu."), 1)
        .RegisterHighlight(Loc.T("Added bone edits propagation. (by d87)"))
        .RegisterEntry(Loc.T("This feature might not work correctly with some bones and with some combinations of bone edits."), 1)
        .RegisterEntry(Loc.T("Added search filter and undo/redo functionality during bone editing. (by abelfreyja)"))
        .RegisterEntry(Loc.T("Added the ability to copy bone groups to clipboard and import them. (by abelfreyja)"))
        .RegisterEntry(Loc.T("Right click on group name to access this functionality."), 1)
        .RegisterEntry(Loc.T("Added the ability to have favorite bones. (by abelfreyja and Risa)"))
        .RegisterEntry(Loc.T("IPC version updated to 6.3."))
        .RegisterEntry(Loc.T("Added Profile.SetPriorityByUniqueId IPC endpoint. (by CordeliaMist)"), 1)
        .RegisterEntry(Loc.T("Bone propagation settings are now returned where applicable. (by abelfreyja)"), 1);

    private static void Add2_0_7_27(Changelog log)
        => log.NextVersion("Version 2.0.7.27")
        .RegisterEntry(Loc.T("Added ability to toggle template in a profile without removing it. (by Caraxi)"))
        .RegisterEntry(Loc.T("IPC version updated to 6.2."))
        .RegisterEntry(Loc.T("Added Profile.GetTemplates, Profile.EnableTemplateByUniqueId, Profile.DisableTemplateByUniqueId IPC endpoints. (by Caraxi)"), 1)
        .RegisterEntry(Loc.T("Fixed crash when trying to open template/profile tab if there is a template/profile with empty name. (2.0.7.25)"));

    private static void Add2_0_7_23(Changelog log)
        => log.NextVersion("Version 2.0.7.23")
        .RegisterImportant(Loc.T("Support for 7.3 and Dalamud API 13."))
        .RegisterEntry(Loc.T("IPC version updated to 6.1. (2.0.7.20)"))
        .RegisterEntry(Loc.T("Added Profile.AddPlayerCharacter and Profile.RemovePlayerCharacter IPC endpoints. (by Caraxi)"), 1)
        .RegisterEntry(Loc.T("Left side selectors in \"Templates\" and \"Profiles\" tabs can now be resized."))
        .RegisterEntry(Loc.T("Fixed crashes on login/logout."))
        .RegisterEntry(Loc.T("This usually happened when \"Apply Profiles on Character Select Screen\" and/or \"Automatically Set Current Character as Editor Preview Character\" options are enabled in settings."), 1)
        .RegisterEntry(Loc.T("Fixed root transforms sometimes not resetting when toggling between profiles until character is moved."))
        .RegisterEntry(Loc.T("Fixed an issue where profiles would attempt to be applied to objects not currently drawn on the screen."))
        .RegisterEntry(Loc.T("Slight refactoring of user interface code."));

    private static void Add2_0_7_16(Changelog log)
        => log.NextVersion("Version 2.0.7.16")
        .RegisterImportant(Loc.T("Support for update 7.2 and Dalamud API 12."));

    private static void Add2_0_7_15(Changelog log)
        => log.NextVersion("Version 2.0.7.15")
        .RegisterEntry(Loc.T("Optimized JSON payload returned by Profile.GetByUniqueId IPC method. (requested by Mare Synchronos)"))
        .RegisterEntry(Loc.T("Values which are considered default are no longer returned, this drastically reduces the size of returned data."), 1)
        .RegisterEntry(Loc.T("Fixed clipboard copies missing version data."))
        .RegisterEntry(Loc.T("You do not need to do anything about this. This just fixes format inconsistencies between clipboard copies and on-disk data."), 1)
        .RegisterEntry(Loc.T("Fixed (some?) \"ImGui assertation failed\" errors (2.0.7.14)"))
        .RegisterEntry(Loc.T("Improved support log contents (2.0.7.13)"))
        .RegisterEntry(Loc.T("Fixed skeleton changes not being detected when changing between hairstyles with the same amount of bones. (2.0.7.11)"))
        .RegisterEntry(Loc.T("Fixed character flashing in GPose. (Root bone position edits are no longer applied in GPose) (2.0.7.10)"))

        .RegisterEntry(Loc.T("Source code maintenance - external libraries update."));

    private static void Add2_0_7_9(Changelog log)
        => log.NextVersion("Version 2.0.7.9")
        .RegisterEntry(Loc.T("Added donation button to settings tab."))
        .RegisterEntry(Loc.T("Saving changes to the template used in the active profile will now tell other plugins that the profile was changed by sending OnProfileUpdate IPC event. (2.0.7.8)"))
        .RegisterEntry(Loc.T("Root bone position edits no longer require character to move in order to apply. (2.0.7.6)"))

        .RegisterEntry(Loc.T("Fixed \"Apply to any character you are logged in with\" profile option being ignored by Profile.GetActiveProfileIdOnCharacter IPC function preventing other plugins from being able to detect active profile with this option enabled. (2.0.7.8)"))

        .RegisterEntry(Loc.T("Source code maintenance - external libraries update."));

    private static void Add2_0_7_2(Changelog log)
        => log.NextVersion("Version 2.0.7.2")
        .RegisterImportant(Loc.T("Support for 7.1 and Dalamud API 11."))
        .RegisterHighlight(Loc.T("Fixed an issue which prevented owned characters (such as Carbuncles and Trust NPCs) from being detected. (2.0.7.1)"))

        .RegisterEntry(Loc.T("Source code maintenance - external libraries update."));

    private static void Add2_0_7_0(Changelog log)
        => log.NextVersion("Version 2.0.7.0")
        .RegisterImportant(Loc.T("Some parts of Customize+ have been considerably rewritten in this update. If you encounter any issues please report them."))

        .RegisterHighlight(Loc.T("Character management has been rewritten."))
        .RegisterImportant(Loc.T("Customize+ will do its best to automatically migrate your profiles to new system but in some rare cases it is possible that you will have to add characters again for some of your profiles."), 1)
        .RegisterEntry(Loc.T("Character selection user interface has been redesigned."), 1)
        .RegisterEntry(Loc.T("It is now possible to assign several characters to a single profile."), 2)
        .RegisterEntry(Loc.T("The way console commands work has not changed. This means that the commands will affect profiles the same way as before, even if profile affects multiple characters."), 3)
        .RegisterEntry(Loc.T("\"Limit to my creatures\" option has been removed as it is now obsolete."), 2)
        .RegisterEntry(Loc.T("It is now possible to choose profile which will be applied to any character you login with."), 2)
        .RegisterEntry(Loc.T("Player-owned NPCs (minions, mounts) should now correctly synchronize via Mare Synchronos."), 1)
        .RegisterEntry(Loc.T("It is possible that non-english character names are now working properly. Please note that this is a side effect and CN/KR clients are still not officially supported."), 1)

        .RegisterHighlight(Loc.T("Added profile priority system."))
        .RegisterEntry(Loc.T("When several active profiles affect the same character, profile priority will be used to determine which profile will be applied to said character."), 1)

        .RegisterEntry(Loc.T("Added additional options to configure how Customize+ window behaves."))
        .RegisterEntry(Loc.T("Added option to configure if Customize+ windows will be hidden when you hide game UI or not."), 1)
        .RegisterEntry(Loc.T("Added option to configure if Customize+ windows will be hidden when you enter GPose or not."), 1)
        .RegisterEntry(Loc.T("Added option to configure if Customize+ main window will be automatically opened when you launch the game or not."), 1)

        .RegisterImportant(Loc.T("Added warning for custom skeleton bones. If you have custom skeleton installed - read it. Seriously. It's a wrench icon near the name of those bones."))
        .RegisterEntry(Loc.T("Added several warnings when testing build of Customize+ is being used."))

        .RegisterHighlight(Loc.T("Fixed issue when Customize+ did not detect changes in character skeleton. This mostly happened when altering character appearance via Glamourer and other plugins/tools."))

        .RegisterEntry(Loc.T("Dropped support for upgrading from Customize+ 1.0. Clipboard copies are not affected by this change."))

        .RegisterEntry(Loc.T("IPC notes, developers only."))
        .RegisterImportant(Loc.T("IPC version is now 6.0."), 1)
        .RegisterEntry(Loc.T("Profile.GetList has been updated to include profile priority as well as list of characters with their metadata. Please refer to Customize+ IPC source code files for additional information."), 1)
        .RegisterEntry(Loc.T("Profile.OnUpdate event is now being triggered for profiles with \"Apply to all players and retainers\" and \"Apply to any character you are logged in with\" options enabled."), 1)
        .RegisterEntry(Loc.T("Format of the profile json expected by Profile.SetTemporaryProfileOnCharacter has been updated."), 1)
        .RegisterEntry(Loc.T("CharacterName field removed."), 2)
        .RegisterEntry(Loc.T("Added few fields reserved for the future functionality."), 2)
        .RegisterEntry(Loc.T("Temporary profiles should now apply correctly to owned characters like minions."), 1)

        .RegisterEntry(Loc.T("Source code maintenance - external libraries update."));

    private static void Add2_0_6_3(Changelog log)
        => log.NextVersion("Version 2.0.6.3")
            .RegisterEntry(Loc.T("Added new IPC methods: GameState.GetCutsceneParentIndex, GameState.SetCutsceneParentIndex."))
            .RegisterImportant(Loc.T("Those methods were requested by Ktisis developer. Other developers are advised to not use them unless absolutely sure what they are doing."), 1)
            .RegisterEntry(Loc.T("Improved support logs. (2.0.6.2)"))
            .RegisterEntry(Loc.T("Tweaked logging a bit to be less spammy in \"Debug+\" mode."))
            .RegisterEntry(Loc.T("Made Character Select Screen handling more reliable. (2.0.6.1, 2.0.6.3)"))
            .RegisterEntry(Loc.T("Fixed incorrect handling of GPose actors."))
            .RegisterEntry(Loc.T("Source code maintenance - external libraries update."));

    private static void Add2_0_6_0(Changelog log)
        => log.NextVersion("Version 2.0.6.0")
        .RegisterHighlight(Loc.T("IPC has been re-enabled."))
        .RegisterImportant(Loc.T("If you are regular user you have to wait until other plugins implement necessary changes. Please ask developers of those plugins for further information."), 1)
        .RegisterImportant(Loc.T("Breaking change: IPC version has been bumped to 5.0"), 1)
        .RegisterImportant(Loc.T("Breaking change: All functions now operate using object table indices. This has been made in order to be more in line with how this is being handled by other major plugins and to try to minimize the chances of being affected by broken things in Dalamud again."), 1)
        .RegisterHighlight(Loc.T("Dawntrail facial bones have been categorized. Contribution by Kaze. (2.0.5.1)"))
        .RegisterEntry(Loc.T("Renamed all mentions of IVCS to \"IVCS Compatible\" to reflect that it is now possible to use alternative IVCS-compatible skeletons for IVCS mods."))
        .RegisterEntry(Loc.T("Fixed negative values not working with Root bone."))
        .RegisterEntry(Loc.T("Fixed issues caused by opening Adventurer Plate window."));

    private static void Add2_0_5_0(Changelog log)
        => log.NextVersion("Version 2.0.5.0")
        .RegisterHighlight(Loc.T("Customize+ has been updated to support Dawntrail."))
        .RegisterImportant(Loc.T("If you edited any facial bones it is possible that you will have to make adjustments to your edits."), 1)
        .RegisterImportant(Loc.T("Known issues:"), 1)
        .RegisterImportant(Loc.T("Profiles are not applied on Character Select Screen."), 2)
        .RegisterImportant(Loc.T("All new Dawntrail bones are placed into the \"Unknown\" category."), 2)
        .RegisterImportant(Loc.T("IPC needs additional work and has been disabled for now. Expect issues if you decide to call it anyway."), 2)
        .RegisterEntry(Loc.T("Added \"Copy Support Info to Clipboard\" button to Settings tab."))
        .RegisterEntry(Loc.T("Renamed \"Default profile\" to \"Apply to all players and retainers\" to try and improve understanding of the function by the users. (2.0.4.5)"))
        .RegisterEntry(Loc.T("Improved UI behavior when \"Apply to all players and retainers\" is enabled. (2.0.4.5)"));

    private static void Add2_0_4_4(Changelog log)
        => log.NextVersion("Version 2.0.4.4")
        .RegisterHighlight(Loc.T("Added edit button to the template selector in the profile editor which allows to quickly begin editing associated template."))
        .RegisterEntry(Loc.T("Fixed \"Limit to my creatures\" setting not working correctly. (2.0.4.2)"))
        .RegisterEntry(Loc.T("Added additional logging. (2.0.4.2)"));

    private static void Add2_0_4_1(Changelog log)
        => log.NextVersion("Version 2.0.4.1")
            .RegisterEntry(Loc.T("Added support for new worlds."))
            .RegisterEntry(Loc.T("Source code maintenance - external libraries update."));

    private static void Add2_0_4_0(Changelog log)
        => log.NextVersion("Version 2.0.4.0")
            .RegisterImportant(Loc.T("Version 3 IPC has been removed, any plugins still relying on it will stop working until updated."))
            .RegisterEntry(Loc.T("Mare Synchronos and Dynamic Bridge are not affected."), 1)
            .RegisterEntry(Loc.T("Added option to configure if profiles should be applied on character select screen during login."))
            .RegisterEntry(Loc.T("Made information level plugin logs less verbose."))
            .RegisterEntry(Loc.T("Source code maintenance - external libraries update."));

    private static void Add2_0_3_0(Changelog log)
        => log.NextVersion("Version 2.0.3.0")
            .RegisterEntry(Loc.T("Added option to configure if profiles should affect various parts of game's user interface:"))
            .RegisterEntry(Loc.T("Character window"), 1)
            .RegisterEntry(Loc.T("Try-On, Dye Preview, Glamour Plate windows"), 1)
            .RegisterEntry(Loc.T("Adventurer Cards (Portraits)"), 1)
            .RegisterEntry(Loc.T("Inspect window"), 1)
            .RegisterEntry(Loc.T("Added option to configure if template editor preview character should be automatically set to current character when you login. This is disabled by default."))
            .RegisterEntry(Loc.T("Enabled profiles can no longer be set as default profile."))
            .RegisterEntry(Loc.T("Fixed current player character's profile applying to special actors (portraits, etc) of other characters."))
            .RegisterEntry(Loc.T("Fixed temporary profile being removed when closing inspection window of character with active temporary profile."))
            .RegisterEntry(Loc.T("Fixed profile not applying if it was enabled shortly after doing penumbra redraw."))
            .RegisterEntry(Loc.T("Fixed issue when switching to a different profile did not reflect on special actors (portraits, etc)."))
            .RegisterEntry(Loc.T("Fixed legacy IPC's RevertCharacter method leaking exceptions. (2.0.2.4)"))
            .RegisterEntry(Loc.T("Source code maintenance - external libraries update, refactoring, cleanup."));

    private static void Add2_0_2_2(Changelog log)
        => log.NextVersion("Version 2.0.2.2")
            .RegisterHighlight(Loc.T("Added brand new IPC (version 4) for cross-plugin interraction. (2.0.2.0)"))
            .RegisterEntry(Loc.T("Please refer to repository readme on GitHub for information about using it."), 1)
            .RegisterImportant(Loc.T("Old IPC (version 3) is still available, but it will be removed sometime before Dawntrail release. Plugin developers are advised to migrate as soon as possible."), 1)
            .RegisterEntry(Loc.T("Updated to .NET 8. (2.0.2.0)"))
            .RegisterEntry(Loc.T("Updated external libraries. (2.0.2.1)"))
            .RegisterEntry(Loc.T("Added additional cleanup of user input. (2.0.2.0)"))
            .RegisterEntry(Loc.T("Selected default profile can no longer be changed if profile set as default is enabled. (2.0.2.1)"))
            .RegisterEntry(Loc.T("Profiles can no longer be enabled/disabled while editor is active. (2.0.2.1)"))
            .RegisterEntry(Loc.T("Fixed incorrect warning message priorities in main window. (2.0.2.1)"))
            .RegisterEntry(Loc.T("Fixed \"Limit to my creatures\" not ignoring objects other than summons, minions and mounts. (2.0.2.1)"))
            .RegisterEntry(Loc.T("Fixed text in various places. (2.0.2.1)"));

    private static void Add2_0_1_0(Changelog log)
        => log.NextVersion("Version 2.0.1.0")
            .RegisterHighlight(Loc.T("Added support for legacy clipboard copies."))
            .RegisterEntry(Loc.T("Added setting allowing disabling of confirmation messages for chat commands."))
            .RegisterEntry(Loc.T("Template and profile editing is no longer disabled during GPose."))
            .RegisterImportant(Loc.T("Customize+ is not 100% compatible with posing tools such as Ktisis, Brio and Anamnesis. Some features of those tools might alter Customize+ behavior or prevent it from working."), 1)
            .RegisterHighlight(Loc.T("Fixed crash during \"Duty Complete\" cutscenes."))
            .RegisterEntry(Loc.T("Fixed settings migration failing completely if one of the profiles is corrupted."))
            .RegisterEntry(Loc.T("Improved error handling."))
            .RegisterHighlight(Loc.T("Customize+ window will now display warning message if plugin encounters a critical error."), 1);
   
    private static void Add2_0_0_0(Changelog log)
        => log.NextVersion("Version 2.0.0.0")
            .RegisterHighlight(Loc.T("Major rework of the entire plugin."))
            .RegisterEntry(Loc.T("Settings and profiles from previous version will be automatically converted to new format on the first load."), 1)
            .RegisterImportant(Loc.T("Old version configuration is backed up in case something goes wrong, please report any issues with configuration migration as soon as possible."), 2)
            .RegisterImportant(Loc.T("Clipboard copies from previous versions are not currently supported."), 2)
            .RegisterImportant(Loc.T("Profiles from previous versions will only be loaded during first load."), 2)

            .RegisterHighlight(Loc.T("Major changes:"))

            .RegisterEntry(Loc.T("Plugin has been almost completely rewritten from scratch."), 1)

            .RegisterEntry(Loc.T("User interface has been moved to the framework used by Glamourer and Penumbra, so the interface should feel familiar to the users of those plugins."), 1)
            .RegisterEntry(Loc.T("User interface issues related to different resolutions and font sizes should *mostly* not occur anymore."), 2)
            .RegisterImportant(Loc.T("There are several issues with text not fitting in some places depending on your screen resolution and font size. This will be fixed later."), 3)

            .RegisterEntry(Loc.T("Template system has been added"), 1)
            .RegisterEntry(Loc.T("All bone edits are now stored in templates which can be used by multiple profiles and single profile can reference unlimited number of templates."), 2)

            .RegisterImportant(Loc.T("Chat commands have been changed, refer to \"/customize help\" for information about available commands."), 1)

            .RegisterEntry(Loc.T("Profiles can be applied to summons, mounts and pets without any limitations."), 1)
            .RegisterImportant(Loc.T("Root scaling of mounts is not available for now."), 2)

            .RegisterEntry(Loc.T("Fixed \"Only owned\" not working properly in various cases and renamed it to \"Limit to my creatures\"."), 1)

            .RegisterEntry(Loc.T("Fixed profiles \"leaking\" to other characters due to the way original Mare Synchronos integration implementation was handled."), 1)

            .RegisterEntry(Loc.T("Compatibility with cutscenes is improved, but that was not extensively tested."), 1)

            .RegisterEntry(Loc.T("Plugin configuration is now being regularly backed up, the backup is located in %appdata%\\XIVLauncher\\backups\\CustomizePlus folder"), 1);
}
