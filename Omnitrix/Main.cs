using BoneLib;
using BoneLib.BoneMenu;
using Il2CppSLZ.Marrow.Warehouse;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(Omnitrix.Main), "Omnitrix", "0.4.0", "yoshiboyjk")]
[assembly: MelonGame("Stress Level Zero", "BONELAB")]

namespace Omnitrix;

public sealed class Main : MelonMod
{
    private AvatarSlotStore? _slots;
    private Page? _page;
    private WatchController? _watch;
    private bool _omniverseSkin;

    public override void OnInitializeMelon()
    {
        _slots = new AvatarSlotStore();
        Hooking.OnLevelLoaded += OnLevelLoaded;
        LoggerInstance.Msg("Omnitrix initialized; wearable watch prototype enabled.");
    }

    public override void OnUpdate()
    {
        try
        {
            if (Player.HandsExist)
            {
                _watch ??= new WatchController(TransformSlot);
                _watch.SetSkin(_omniverseSkin);
                _watch.Tick();
            }
        }
        catch (Exception ex)
        {
            LoggerInstance.Error($"Omnitrix watch update failed: {ex}");
        }
    }

    private void OnLevelLoaded(LevelInfo info)
    {
        _watch?.Dispose();
        _watch = null;
        try { BuildMenu(); }
        catch (Exception ex) { LoggerInstance.Error($"Omnitrix setup failed: {ex}"); }
    }

    private void BuildMenu()
    {
        if (_page != null) return;

        _page = Page.Root.CreatePage("Omnitrix", Color.green, maxElements: 12);
        for (var i = 1; i <= AvatarSlotStore.SlotCount; i++)
        {
            var slot = i;
            _page.CreateFunction($"Save current avatar to slot {slot}", Color.green, () => SaveCurrentAvatar(slot));
        }
        _page.CreateFunction("Skin: Classic", Color.green, () => SetSkin(false));
        _page.CreateFunction("Skin: Omniverse", Color.cyan, () => SetSkin(true));
        LoggerInstance.Msg("BoneMenu > Omnitrix: save alien slots and choose the watch skin. Use the physical dial to select; slap the watch to transform.");
    }

    private void SetSkin(bool omniverse)
    {
        _omniverseSkin = omniverse;
        _watch?.SetSkin(omniverse);
        LoggerInstance.Msg($"Omnitrix skin set to {(omniverse ? "Omniverse" : "Classic")}.");
    }

    private void SaveCurrentAvatar(int slot)
    {
        try
        {
            var barcode = Player.RigManager?.AvatarCrate?.Barcode?.ID;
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

    private bool TransformSlot(int slot)
    {
        var barcode = _slots?.Get(slot);
        if (string.IsNullOrWhiteSpace(barcode))
        {
            LoggerInstance.Warning($"Omnitrix slot {slot} is empty. Save an avatar to it in BoneMenu first.");
            return false;
        }

        try
        {
            var rig = Player.RigManager;
            if (rig == null) return false;

            AvatarCrate crate = null!;
            if (!AssetWarehouse.Instance.TryGetCrate<AvatarCrate>(new Barcode(barcode), out crate) || crate == null)
            {
                LoggerInstance.Warning($"Avatar crate not found for slot {slot}: {barcode}");
                return false;
            }

            rig.SwapAvatarCrate(crate.Barcode, false, null);
            LoggerInstance.Msg($"Omnitrix transformation requested: slot {slot}.");
            return true;
        }
        catch (Exception ex)
        {
            LoggerInstance.Error($"Transformation failed for slot {slot}: {ex}");
            return false;
        }
    }
}
