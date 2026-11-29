using BoneLib;
using BoneLib.BoneMenu;
using Il2CppSLZ.Marrow.Warehouse;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(Omnitrix.Main), "Omnitrix", "0.2.0", "yoshiboyjk")]
[assembly: MelonGame("Stress Level Zero", "BONELAB")]

namespace Omnitrix;

public sealed class Main : MelonMod
{
    private AvatarSlotStore? _slots;
    private Page? _page;

    public override void OnInitializeMelon()
    {
        _slots = new AvatarSlotStore();
        Hooking.OnSwitchAvatarPostfix += OnAvatarChanged;
        Hooking.OnPlayerReferencesFound += OnPlayerReady;
        LoggerInstance.Msg("Omnitrix loaded; waiting for BoneLib player references.");
    }

    private void OnPlayerReady()
    {
        try { BuildMenu(); }
        catch (Exception ex) { LoggerInstance.Error($"BoneMenu setup failed: {ex}"); }
    }

    private void OnAvatarChanged(Avatar avatar)
    {
        LoggerInstance.Msg("Player avatar changed.");
    }

    private void BuildMenu()
    {
        if (_page != null) return;
        _page = Page.Root.CreatePage("Omnitrix", Color.green, maxElements: 10);
        for (var i = 1; i <= AvatarSlotStore.SlotCount; i++)
        {
            var slot = i;
            _page.CreateFunction($"Save current avatar to slot {slot}", Color.green, () => SaveCurrentAvatar(slot));
        }
        _page.CreateFunction("Show saved slots in log", Color.white, LogSlots);
        LoggerInstance.Msg("BoneMenu integration ready: BoneMenu > Omnitrix.");
    }

    private void SaveCurrentAvatar(int slot)
    {
        try
        {
            var rig = Player.RigManager;
            if (rig == null || rig.AvatarCrate == null)
            {
                LoggerInstance.Warning("Cannot save avatar: player or avatar crate is not ready.");
                return;
            }

            var barcode = ((ScannableReference)rig.AvatarCrate).Barcode;
            var id = barcode?.ID;
            if (string.IsNullOrWhiteSpace(id))
            {
                LoggerInstance.Warning("Cannot save avatar: current avatar has no crate barcode.");
                return;
            }

            _slots!.Set(slot, id);
            LoggerInstance.Msg($"Saved current avatar barcode to Omnitrix slot {slot}: {id}");
        }
        catch (Exception ex)
        {
            LoggerInstance.Error($"Could not save current avatar to slot {slot}: {ex}");
        }
    }

    private void LogSlots()
    {
        for (var i = 1; i <= AvatarSlotStore.SlotCount; i++)
            LoggerInstance.Msg($"Slot {i}: {_slots!.Get(i) ?? "(empty)"}");
    }
}
