using MelonLoader;

[assembly: MelonInfo(typeof(Omnitrix.OmnitrixMod), "Omnitrix", "0.1.0", "yoshiboyjk")]
[assembly: MelonGame("Stress Level Zero", "BONELAB")]

namespace Omnitrix;

public sealed class OmnitrixMod : MelonMod
{
    private AvatarSlotStore? _slots;

    public override void OnInitializeMelon()
    {
        _slots = new AvatarSlotStore();
        LoggerInstance.Msg("Omnitrix loaded. Ten-slot storage initialized.");
        LoggerInstance.Warning("Avatar-menu hooks and in-game transformation controls are not enabled in this bootstrap build.");
    }
}
