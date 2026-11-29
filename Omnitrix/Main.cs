using BoneLib;
using BoneLib.BoneMenu;
using Il2CppSLZ.Marrow.Warehouse;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(Omnitrix.Main), "Omnitrix", "0.3.1", "yoshiboyjk")]
[assembly: MelonGame("Stress Level Zero", "BONELAB")]

namespace Omnitrix;

public sealed class Main : MelonMod
{
    private AvatarSlotStore? _slots;
    private Page? _page;
    private int _selectedSlot = 1;
    private bool _switchInProgress;

    public override void OnInitializeMelon()
    {
        _slots = new AvatarSlotStore();
        Hooking.OnLevelLoaded += OnLevelLoaded;
        Hooking.OnSwitchAvatarPostfix += OnAvatarChanged;
        Hooking.OnWarehouseReady += OnWarehouseReady;
        LoggerInstance.Msg("Omnitrix initialized; BoneLib avatar and warehouse hooks registered.");
    }

    private void OnWarehouseReady()
    {
        LoggerInstance.Msg("Marrow AssetWarehouse is ready; avatar crate loading is available.");
    }

    private void OnLevelLoaded(LevelInfo info)
    {
        try { BuildMenu(); }
        catch (Exception ex) { LoggerInstance.Error($"BoneMenu setup failed: {ex}"); }
    }

    private void OnAvatarChanged(Il2CppSLZ.VRMK.Avatar avatar)
    {
        LoggerInstance.Msg("BONELAB avatar switch completed.");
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

        _page.CreateFunction("Previous alien", Color.white, () => SelectSlot(-1));
        _page.CreateFunction("Next alien", Color.white, () => SelectSlot(1));
        _page.CreateFunction("Transform into selected alien", Color.green, TransformSelected);
        _page.CreateFunction("Show selected slot", Color.yellow, LogSelectedSlot);
        LoggerInstance.Msg("BoneMenu > Omnitrix ready. BoneMenu is configuration/testing only; physical watch controls are a later milestone.");
    }

    private void SaveCurrentAvatar(int slot)
    {
        try
        {
            var rig = Player.RigManager;
            var crateRef = rig?.AvatarCrate;
            var barcode = crateRef?.Barcode?.ID;
            if (string.IsNullOrWhiteSpace(barcode))
            {
                LoggerInstance.Warning("Cannot save: current avatar crate barcode is unavailable.");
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
        LoggerInstance.Msg($"Selected slot {_selectedSlot}: {_slots!.Get(_selectedSlot) ?? "(empty)"}");
    }

    private void TransformSelected()
    {
        if (_switchInProgress)
        {
            LoggerInstance.Warning("An avatar transformation is already in progress.");
            return;
        }

        var slot = _selectedSlot;
        var barcode = _slots!.Get(slot);
        if (string.IsNullOrWhiteSpace(barcode))
        {
            LoggerInstance.Warning($"Omnitrix slot {slot} is empty.");
            return;
        }

        try
        {
            var rig = Player.RigManager;
            if (rig == null)
            {
                LoggerInstance.Warning("Cannot transform: player rig is not ready.");
                return;
            }

            AvatarCrate crate = null;
            if (!AssetWarehouse.Instance.TryGetCrate<AvatarCrate>(new Barcode(barcode), ref crate))
            if (crate == null)
            {
                LoggerInstance.Warning($"Avatar crate not found for barcode: {barcode}");
                return;
            }

            _switchInProgress = true;
            LoggerInstance.Msg($"Loading avatar for Omnitrix slot {slot}: {barcode}");
            rig.SwapAvatarCrate(crate.Barcode, false, success =>
            {
                _switchInProgress = false;
                if (success)
                    LoggerInstance.Msg($"Transformation complete: Omnitrix slot {slot}.");
                else
                    LoggerInstance.Error($"BONELAB failed to switch to avatar in Omnitrix slot {slot}.");
            });
        }
        catch (Exception ex)
        {
            _switchInProgress = false;
            LoggerInstance.Error($"Transformation failed for slot {slot}: {ex}");
        }
    }
}