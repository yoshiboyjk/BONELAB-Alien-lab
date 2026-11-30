using BoneLib;
using BoneLib.BoneMenu;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(Omnitrix.Main), "Omnitrix", "0.3.2", "yoshiboyjk")]
[assembly: MelonGame("Stress Level Zero", "BONELAB")]

namespace Omnitrix;

public sealed class Main : MelonMod
{
    private AvatarSlotStore? _slots;
    private Page? _page;

    public override void OnInitializeMelon()
    {
        _slots = new AvatarSlotStore();
        Hooking.OnLevelLoaded += OnLevelLoaded;
        LoggerInstance.Msg("Omnitrix initialized; avatar-slot storage is ready.");
    }

    private void OnLevelLoaded(LevelInfo info)
    {
        try { BuildMenu(); }
        catch (Exception ex) { LoggerInstance.Error($"Omnitrix slot menu setup failed: {ex}"); }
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

        LoggerInstance.Msg("BoneMenu > Omnitrix ready. Use it only to save avatars into the ten slots; watch controls are separate.");
    }

    private void SaveCurrentAvatar(int slot)
    {
        try
        {
            var crateRef = Player.RigManager?.AvatarCrate;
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
}
