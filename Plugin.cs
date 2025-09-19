using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace clockworkHatchingAlwaysPoison;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class clockworkHatchingAlwaysPoison : BaseUnityPlugin
{
    internal static new ManualLogSource Logger;

    private void Awake()
    {
        Logger = base.Logger;
        Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} loaded.");

        var harmony = new Harmony("com.remghoost.clockworkhatchingalwayspoison");
        harmony.PatchAll();
    }
}

[HarmonyPatch(typeof(ClockworkHatchling))]
[HarmonyPatch("CheckPoison")]
class ClockworkHatchling_CheckPoison_Patch
{
static bool Prefix(ClockworkHatchling __instance)
{
    Color poisonPouchTintColour = GlobalSettings.Gameplay.PoisonPouchTintColour;

    __instance.sprite.EnableKeyword("CAN_HUESHIFT");

    float hueShift;
    int poisonTicks;
    
    hueShift = __instance.representingTool.PoisonHueShift;
    poisonTicks = __instance.representingTool.PoisonDamageTicks;

    __instance.sprite.SetFloat(PoisonTintBase.HueShiftPropId, hueShift);
    __instance.damager.OverridePoisonDamage(poisonTicks);

    var hitMain = __instance.hitParticles.main;
    hitMain.startColor = new ParticleSystem.MinMaxGradient(poisonPouchTintColour);

    var damagedMain = __instance.damagedParticles.main;
    damagedMain.startColor = new ParticleSystem.MinMaxGradient(poisonPouchTintColour);

    __instance.ptPoisonTrail.Play();

    return false; // skip original
}


}
