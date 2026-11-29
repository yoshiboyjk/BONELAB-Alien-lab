using BoneLib;
using BoneLib.BoneMenu;
using Il2CppSLZ.Marrow.Warehouse;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(Omnitrix.Main), "Omnitrix", "0.2.1", "yoshiboyjk")]
[assembly: MelonGame("Stress Level Zero", "BONELAB")]

namespace Omnitrix;

public sealed class Main : MelonMod
{
    private AvatarSlotStore? _slots;
    private Page? _page;
    private int _selectedSlot = 1;

    public override void OnInitializeMelon()
    {
        _slots = new AvatarSlotStore();
        Hooking.OnLevelLoaded += OnLevelLoaded;
        Hooking.OnSwitchAvatarPostfix += OnAvatarChanged;
        LoggerInstance.Msg("Omnitrix initialized; BoneLib hooks registered.");
    }

    private void OnLevelLoaded(LevelInfo info)
    {
        try { BuildMenu(); }
        catch (Exception ex) { LoggerInstance.Error($"BoneMenu setup failed: {ex}"); }
    }

    private void OnAvatarChanged(Il2CppSLZ.VRMK.Avatar avatar)
    {
        LoggerInstance.Msg("Avatar switch detected through BoneLib.");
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
        _page.CreateFunction("Previous slot", Color.white, () => SelectSlot(-1));
        _page.CreateFunction("Next slot", Color.white, () => SelectSlot(1));
        _page.CreateFunction("Selected slot: 1 (switching not wired yet)", Color.yellow, () => LogSelectedSlot());
        LoggerInstance.Msg("BoneMenu page created: BoneMenu > Omnitrix.");
    }

    private void SaveCurrentAvatar(int slot)
    {
        try
        {
            var rig = Player.RigManager;
            if (rig == null || rig._avatarCrate == null)
            {
                LoggerInstance.Warning("Cannot save: player avatar crate is not ready.");
                return;
            }

            var barcode = ((ScannableReference)rig._avatarCrate).Barcode.ID;
            if (string.IsNullOrWhiteSpace(barcode))
            {
                LoggerInstance.Warning("Cannot save: current avatar has no barcode.");
                return;
            }

            _slots!.Set(slot, barcode);
            LoggerInstance.Msg($"Saved current avatar to Omnitrix slot {slot}: {barcode}");
        }
        catch (Exception ex)
        {
            LoggerInstance.Error($"Could not save avatar to slot {slot}: {ex}");
        }
    }

    private void SelectSlot(int direction)
    {
        _selectedSlot = ((_selectedSlot - 1 + direction + AvatarSlotStore.SlotCount) % AvatarSlotStore.SlotCount) + 1;
        LoggerInstance.Msg($"Selected Omnitrix slot {_selectedSlot}: {_slots!.Get(_selectedSlot) ?? "(empty)"}");
    }

    private void LogSelectedSlot()
    {
        LoggerInstance.Msg($"Selected slot {_selectedSlot}: {_slots!.Get(_selectedSlot) ?? "(empty)"}. Avatar switching is not implemented yet.");
    }
}
