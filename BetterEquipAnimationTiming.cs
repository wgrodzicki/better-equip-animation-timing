using Awaken.TG.Main.Heroes.Combat;
using BepInEx;
using HarmonyLib;
using UnityEngine;
using BepInEx.Logging;

namespace Rosynant.BetterEquipAnimationTiming;

[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed partial class BetterEquipAnimationTiming : BaseUnityPlugin
{
    public const string PluginGuid = "rosynant.betterequipanimationtiming";
    public const string PluginName = "Better Equip Animation Timing";
    public const string PluginVersion = "1.0";

    internal static ManualLogSource Log { get; private set; }

    private Harmony? _harmony;

    private void Awake()
    {
        Log = Logger;
        Log.LogInfo($"[{nameof(BetterEquipAnimationTiming)}] Mod loaded successfully.");

        _harmony = new Harmony(PluginGuid);
        _harmony.PatchAll(typeof(BetterEquipAnimationTiming).Assembly);
    }

    private void OnDestroy()
    {
        _harmony?.UnpatchSelf();
    }

    private static bool RescaleWeapon(CharacterHandBase weapon, Vector3 scale)
    {
        if (weapon == null)
        {
            Log.LogInfo(
                $"[{nameof(RescaleWeapon)}]"
                + $" trying to rescale null weapon, returning...");

            return false;
        }

        if (weapon.transform.localScale == scale)
        {
            Log.LogInfo(
                $"[{nameof(RescaleWeapon)}]"
                + $" trying to rescale {weapon.ID}, but it's already {scale}, returning...");

            return false;
        }

        weapon.transform.localScale = scale;
        return true;
    }
}