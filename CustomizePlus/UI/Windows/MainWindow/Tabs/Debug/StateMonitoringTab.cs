using CustomizePlus.Armatures.Data;
using CustomizePlus.Armatures.Services;
using CustomizePlus.Core.Data;
using CustomizePlus.Core.Extensions;
using CustomizePlus.Game.Services;
using CustomizePlus.GameData.Extensions;
using CustomizePlus.Profiles;
using CustomizePlus.Profiles.Data;
using CustomizePlus.Templates;
using CustomizePlus.Templates.Data;
using Dalamud.Bindings.ImGui;
using Penumbra.GameData.Interop;
using System;
using System.Linq;

namespace CustomizePlus.UI.Windows.MainWindow.Tabs.Debug;

public class StateMonitoringTab
{
    private readonly ProfileManager _profileManager;
    private readonly TemplateManager _templateManager;
    private readonly ArmatureManager _armatureManager;
    private readonly ActorObjectManager _objectManager;
    private readonly GameObjectService _gameObjectService;

    public StateMonitoringTab(
        ProfileManager profileManager,
        TemplateManager templateManager,
        ArmatureManager armatureManager,
        ActorObjectManager objectManager,
        GameObjectService gameObjectService)
    {
        _profileManager = profileManager;
        _templateManager = templateManager;
        _armatureManager = armatureManager;
        _objectManager = objectManager;
        _gameObjectService = gameObjectService;
    }

    public void Draw()
    {
        var showProfiles = ImGui.CollapsingHeader(Loc.F("Profiles ({0})", _profileManager.Profiles.Count) + "###profiles_header");

        if (showProfiles)
            DrawProfiles();

        var showTemplates = ImGui.CollapsingHeader(Loc.F("Templates ({0})", _templateManager.Templates.Count) + "###templates_header");

        if (showTemplates)
            DrawTemplates();

        var showArmatures = ImGui.CollapsingHeader(Loc.F("Armatures ({0})", _armatureManager.Armatures.Count) + "###armatures_header");

        if (showArmatures)
            DrawArmatures();

        var showObjectManager = ImGui.CollapsingHeader(Loc.F("Object manager ({0})", _objectManager.Count) + "###objectmanager_header");

        if (showObjectManager)
            DrawObjectManager();
    }

    private void DrawProfiles()
    {
        foreach (var profile in _profileManager.Profiles.OrderByDescending(x => x.Enabled).ThenByDescending(x => x.Priority))
        {
            DrawSingleProfile("root", profile);
            ImGui.Spacing();
            ImGui.Spacing();
        }
    }

    private void DrawTemplates()
    {
        foreach (var template in _templateManager.Templates)
        {
            DrawSingleTemplate($"root", template);
            ImGui.Spacing();
            ImGui.Spacing();
        }
    }

    private void DrawArmatures()
    {
        foreach (var armature in _armatureManager.Armatures)
        {
            DrawSingleArmature($"root", armature.Value);
            ImGui.Spacing();
            ImGui.Spacing();
        }
    }

    private void DrawObjectManager()
    {
        foreach (var kvPair in _objectManager)
        {
            var show = ImGui.CollapsingHeader(Loc.F("{0} ({1} objects [{2} rendered])", kvPair.Key, kvPair.Value.Objects.Count, kvPair.Value.Objects.Count(x => x.IsRenderedByGame())) + $"###object-{kvPair.Key}");

            if (!show)
                continue;

            ImGui.Text($"ActorIdentifier");
            ImGui.Text(Loc.F("PlayerName: {0}", kvPair.Key.PlayerName.ToString()));
            ImGui.Text(Loc.F("HomeWorld: {0}", kvPair.Key.HomeWorld));
            ImGui.Text(Loc.F("Retainer: {0}", kvPair.Key.Retainer));
            ImGui.Text(Loc.F("Kind: {0}", kvPair.Key.Kind));
            ImGui.Text(Loc.F("Data id: {0}", kvPair.Key.DataId));
            ImGui.Text(Loc.F("Index: {0}", kvPair.Key.Index.Index));
            ImGui.Text(Loc.F("Type: {0}", kvPair.Key.Type));
            ImGui.Text(Loc.F("Special: {0}", kvPair.Key.Special.ToString()));
            ImGui.Text(Loc.F("ToName: {0}", kvPair.Key.ToName()));
            ImGui.Text(Loc.F("ToNameWithoutOwnerName: {0}", kvPair.Key.ToNameWithoutOwnerName()));
            (var actorIdentifier, var specialResult) = _gameObjectService.GetTrueActorForSpecialTypeActor(kvPair.Key);
            ImGui.Text(Loc.F("True actor: {0} ({1})", actorIdentifier.ToName(), specialResult));

            ImGui.Spacing();
            ImGui.Spacing();

            ImGui.Text(Loc.T("Objects"));
            ImGui.Text(Loc.F("Valid: {0}", kvPair.Value.Valid));
            ImGui.Text(Loc.F("Label: {0}", kvPair.Value.Label));
            ImGui.Text(Loc.F("Count: {0}", kvPair.Value.Objects.Count));
            foreach (var item in kvPair.Value.Objects)
            {
                ImGui.Text(Loc.F("[{0}] - {1}, valid: {2}, rendered: {3}", item.Index, item, item.Valid, item.IsRenderedByGame()));
            }

            ImGui.Spacing();
            ImGui.Spacing();
        }
    }

    private void DrawSingleProfile(string prefix, Profile profile)
    {
        string name = profile.Name;
        string characterName = string.Join(',', profile.Characters.Select(x => x.ToNameWithoutOwnerName().Incognify()));

#if INCOGNIFY_STRINGS
        name = name.Incognify();
        //characterName = characterName.Incognify();
#endif

        var show = ImGui.CollapsingHeader(Loc.F("[{0}] [P:{1}] {2} on {3} [{4}] [{5}]", profile.Enabled ? "E" : "D", profile.Priority, name, characterName, profile.ProfileType, profile.UniqueId) + $"###{prefix}-profile-{profile.UniqueId}");

        if (!show)
            return;

        ImGui.Text(Loc.F("ID: {0}", profile.UniqueId));
        ImGui.Text(Loc.F("Enabled: {0}", profile.Enabled ? Loc.T("Enabled") : Loc.T("Disabled")));
        ImGui.Text(Loc.F("State : {0}", profile.IsTemporary ? Loc.T("Temporary") : Loc.T("Permanent")));
        var showTemplates = ImGui.CollapsingHeader(Loc.T("Templates") + $"###{prefix}-profile-{profile.UniqueId}-templates");

        if (showTemplates)
        {
            foreach (var template in profile.Templates)
            {
                DrawSingleTemplate($"profile-{profile.UniqueId}", template, profile.DisabledTemplates.Contains(template.UniqueId) ? Loc.T(" [Disabled]") : null);
            }
        }

        if (profile.Armatures.Count > 0)
            foreach (var armature in profile.Armatures)
                DrawSingleArmature($"profile-{profile.UniqueId}", armature);
        else
            ImGui.Text(Loc.T("No armatures"));
    }

    private void DrawSingleTemplate(string prefix, Template template, string? additionalText = null)
    {
        string name = template.Name;

#if INCOGNIFY_STRINGS
        name = name.Incognify();
#endif

        var show = ImGui.CollapsingHeader($"{name} [{template.UniqueId}]{(additionalText != null ? additionalText : "")}###{prefix}-template-{template.UniqueId}");

        if (!show)
            return;

        ImGui.Text(Loc.F("ID: {0}", template.UniqueId));

        ImGui.Text(Loc.T("Bones:"));
        foreach (var kvPair in template.Bones)
        {
#if !INCOGNIFY_STRINGS
            ImGui.Text(Loc.F("{0}: p: {1} | r: {2} | s: {3} | cs: {4}{5}", kvPair.Key, kvPair.Value.Translation, kvPair.Value.Rotation, kvPair.Value.Scaling, kvPair.Value.ChildScaling, !kvPair.Value.ChildScalingIndependent ? Loc.T(" (link)") : ""));
#else
            ImGui.Text(Loc.F("{0} ({1}): p: {2} | r: {3} | s: {4} | cs: {5}", BoneData.GetBoneDisplayName(kvPair.Key), kvPair.Key, kvPair.Value.Translation.IsApproximately(Vector3.Zero) ? Loc.T("Approx. not changed") : Loc.T("Changed"), kvPair.Value.Rotation.IsApproximately(Vector3.Zero) ? Loc.T("Approx. not changed") : Loc.T("Changed"), kvPair.Value.Scaling.IsApproximately(Vector3.One) ? Loc.T("Not changed") : Loc.T("Changed"), !kvPair.Value.ChildScalingIndependent ? Loc.T("Link") : (kvPair.Value.ChildScaling.IsApproximately(Vector3.One) ? Loc.T("Not changed") : Loc.T("Changed"))));
#endif
        }
    }

    private void DrawSingleArmature(string prefix, Armature armature)
    {
        var show = ImGui.CollapsingHeader($"{armature} [{(armature.IsBuilt ? Loc.T("Built") : Loc.T("Not built"))}, {(armature.IsVisible ? Loc.T("Visible") : Loc.T("Not visible"))}]###{prefix}-armature-{armature.GetHashCode()}");

        if (!show)
            return;

        if (armature.IsBuilt)
        {
            ImGui.Text(Loc.F("Total bones: {0}", armature.TotalBoneCount));
            ImGui.Text(Loc.F("Partial skeletons: {0}", armature.PartialSkeletonCount));
            ImGui.Text(Loc.F("Root bone: {0}", armature.MainRootBone));
        }

        ImGui.Text(Loc.F("Profile: {0} ({1})", armature.Profile.Name.Text.Incognify(), armature.Profile.UniqueId));
        ImGui.Text(Loc.F("Actor: {0}", armature.ActorIdentifier.IncognitoDebug()));
        ImGui.Text(Loc.F("Last seen: {0} (UTC)", armature.LastSeen));
        //ImGui.Text("Profile:");
        //DrawSingleProfile($"armature-{armature.GetHashCode()}", armature.Profile);

        var bindingsShow = ImGui.CollapsingHeader(Loc.F("Bone template bindings ({0})", armature.BoneTemplateBinding.Count) + $"###{prefix}-armature-{armature.GetHashCode()}-bindings");

        if (bindingsShow)
        {
            foreach (var kvPair in armature.BoneTemplateBinding)
            {
                ImGui.Text($"{BoneData.GetBoneDisplayName(kvPair.Key)} ({kvPair.Key}) -> {kvPair.Value.Name.Text.Incognify()} ({kvPair.Value.UniqueId})");
            }
        }

        var bonesShow = ImGui.CollapsingHeader(Loc.T("Armature bones") + $"###{prefix}-armature-{armature.GetHashCode()}-bones");

        if (!bonesShow)
            return;

        var bones = armature.GetAllBones().ToList();
        ImGui.Text(Loc.F("{0} bones", bones.Count));

        foreach (var bone in bones)
        {
            ImGui.Text($"{(bone.IsActive ? "[A] " : "")}{BoneData.GetBoneDisplayName(bone.BoneName)} [{bone.BoneName}] ({bone.PartialSkeletonIndex}-{bone.BoneIndex})");
        }
    }
}
