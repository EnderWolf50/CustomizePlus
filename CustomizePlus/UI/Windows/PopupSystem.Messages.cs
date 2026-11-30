using CustomizePlus.Core.Services.Dalamud;
using System.Numerics;

namespace CustomizePlus.UI.Windows;

public partial class PopupSystem
{
    public static class Messages
    {
        public const string ActionError = "action_error";
        public const string ActionDone = "action_done";

        public const string FantasiaPlusDetected = "fantasia_detected_warn";

        public const string IPCProfileRemembered = "ipc_profile_remembered";
        public const string IPCGetProfileByIdRemembered = "ipc_get_profile_by_id_remembered";
        public const string IPCSetProfileToChrDone = "ipc_set_profile_to_character_done";
        public const string IPCRevertDone = "ipc_revert_done";
        public const string IPCCopiedToClipboard = "ipc_copied_to clipboard";
        public const string IPCSuccessfullyExecuted = "ipc_successfully_executed";
        public const string IPCEnableProfileByIdDone = "ipc_enable_profile_by_id_done";
        public const string IPCDisableProfileByIdDone = "ipc_disable_profile_by_id_done";

        public const string TemplateEditorActiveWarning = "template_editor_active_warn";
        public const string ClipboardDataUnsupported = "clipboard_data_unsupported_version";

        public const string ClipboardDataNotLongTerm = "clipboard_data_not_longterm";

        public const string PluginDisabledNonReleaseDalamud = "non_release_dalamud";
    }

    private void RegisterMessages()
    {
        RegisterPopup(Messages.ActionError, Loc.T("Error while performing selected action.\nDetails have been printed to Dalamud log (/xllog in chat)."));
        RegisterPopup(Messages.ActionDone, Loc.T("Action performed successfully."));

        RegisterPopup(Messages.FantasiaPlusDetected, Loc.T("Customize+ detected that you have Fantasia+ installed.\nPlease delete or turn it off and restart your game to use Customize+."));

        RegisterPopup(Messages.IPCProfileRemembered, Loc.T("Current profile has been copied into memory"));
        RegisterPopup(Messages.IPCGetProfileByIdRemembered, Loc.T("GetProfileByUniqueId result has been copied into memory"));
        RegisterPopup(Messages.IPCSetProfileToChrDone, Loc.T("SetProfileToCharacter has been called with data from memory, profile id printed to log"));
        RegisterPopup(Messages.IPCRevertDone, Loc.T("DeleteTemporaryProfileByUniqueId has been called"));
        RegisterPopup(Messages.IPCCopiedToClipboard, Loc.T("Copied into clipboard"));
        RegisterPopup(Messages.IPCSuccessfullyExecuted, Loc.T("Successfully executed"));
        RegisterPopup(Messages.IPCEnableProfileByIdDone, Loc.T("Enable profile by id has been called"));
        RegisterPopup(Messages.IPCDisableProfileByIdDone, Loc.T("Disable profile by id has been called"));

        RegisterPopup(Messages.TemplateEditorActiveWarning, Loc.T("You need to stop bone editing before doing this action"));
        RegisterPopup(Messages.ClipboardDataUnsupported, Loc.T("Clipboard data you are trying to use cannot be used in this version of Customize+."));

        RegisterPopup(Messages.ClipboardDataNotLongTerm, Loc.T("Warning: clipboard data is not designed to be used as long-term way of storing your templates.\nCompatibility of copied data between different Customize+ versions is not guaranteed."), true, new Vector2(5, 10));
    }
}
