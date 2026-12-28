using Awaken.TG.Main.Animations.FSM.Heroes.Base;
using Awaken.TG.Main.Heroes.Combat;
using Awaken.TG.Main.Animations.FSM.Heroes.States.Shared;
using BepInEx;
using HarmonyLib;
using UnityEngine;
using BepInEx.Logging;
using System;

namespace Rosynant.BetterSheathingAnimations;

[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class BetterEquipAnimationTiming : BaseUnityPlugin
{
    public const string PluginGuid = "rosynant.betterequipanimationtiming";
    public const string PluginName = "Better Equip Animation Timing";
    public const string PluginVersion = "1.0";

    private static Vector3 _mainHandDefaultLocalScale;
    private static Vector3 _offHandDefaultLocalScale;

    internal static ManualLogSource Log { get; private set; }

    private Harmony? _harmony;

    private void Awake()
    {
        Log = Logger;
        Log.LogInfo($"[{nameof(BetterSheathingAnimations)}] Mod loaded successfully.");

        _harmony = new Harmony(PluginGuid);
        _harmony.PatchAll(typeof(BetterEquipAnimationTiming).Assembly);
    }

    private void OnDestroy()
    {
        _harmony?.UnpatchSelf();
    }

    [HarmonyPatch(typeof(UnEquipWeaponBase<HeroAnimatorSubstateMachine>), "AfterEnter")]
    internal class UnEquipWeaponBaseAfterEnterPatch
    {
        private static void Postfix(object __instance, float previousStateNormalizedTime)
        {
            if (__instance is not UnEquipWeaponBase<HeroAnimatorSubstateMachine> unEquipWeaponBase)
            {
                return;
            }

            CharacterHandBase mainHandWeapon = unEquipWeaponBase.ParentModel.ParentModel.MainHandWeapon;

            if (mainHandWeapon != null)
            {
                _mainHandDefaultLocalScale = mainHandWeapon.transform.localScale;

                int instanceId = mainHandWeapon.GetInstanceID();
                Log.LogInfo($"[{nameof(BetterSheathingAnimations)}] {nameof(UnEquipWeaponBaseAfterEnterPatch)}"
                    + $" on {nameof(mainHandWeapon)} of instance ID: {instanceId}");
            }

            CharacterHandBase offHandWeapon = unEquipWeaponBase.ParentModel.ParentModel.OffHandWeapon;

            if (offHandWeapon != null)
            {
                _offHandDefaultLocalScale = offHandWeapon.transform.localScale;

                int instanceId = offHandWeapon.GetInstanceID();
                Log.LogInfo($"[{nameof(BetterSheathingAnimations)}] {nameof(UnEquipWeaponBaseAfterEnterPatch)}"
                    + $" on {nameof(offHandWeapon)} of instance ID: {instanceId}");
            }

            // if (!_defaultScales.TryGetValue(characterHandBase, out var _))
            // {
            //     _defaultScales.Add(characterHandBase, characterHandBase.transform.localScale);
            // }
        }
    }

    [HarmonyPatch(typeof(UnEquipWeaponBase<HeroAnimatorSubstateMachine>), "OnUpdate")]
    internal class UnEquipWeaponBaseOnUpdatePatch
    {
        private static void Postfix(object __instance, float deltaTime)
        {
            if (__instance is not UnEquipWeaponBase<HeroAnimatorSubstateMachine> unEquipWeaponBase)
            {
                return;
            }

            CharacterHandBase mainHandWeapon = unEquipWeaponBase.ParentModel.ParentModel.MainHandWeapon;
            CharacterHandBase offHandWeapon = unEquipWeaponBase.ParentModel.ParentModel.OffHandWeapon;

            if (mainHandWeapon == null && offHandWeapon == null)
            {
                return;
            }

            float timeElapsedNormalized = unEquipWeaponBase.TimeElapsedNormalized;

            Log.LogInfo($"[{nameof(BetterSheathingAnimations)}] {nameof(UnEquipWeaponBaseOnUpdatePatch)}"
                    + $" TimeElapsedNormalized on CharacterHandBase of instance ID: {instanceId} is {timeElapsedNormalized}");

            if (mainHandWeapon != null)
            {
                int instanceId = mainHandWeapon.GetInstanceID();
                
            }



            if (Math.Abs(timeElapsedNormalized) < 0.5f)
            {
                return;
            }

            if (characterHandBase.transform.localScale == Vector3.zero)
            {
                return;
            }

            Log.LogInfo($"[{nameof(BetterSheathingAnimations)}] {nameof(UnEquipWeaponBaseOnUpdatePatch)}"
                + $"scale down CharacterHandBase of instance ID: {instanceId}");

            characterHandBase.transform.localScale = Vector3.zero;
        }
    }

    [HarmonyPatch(typeof(UnEquipWeaponBase<HeroAnimatorSubstateMachine>), "OnExit")]
    internal class UnEquipWeaponBaseOnExitPatch
    {
        private static void Prefix(object __instance, bool restarted)
        {
            if (__instance is not UnEquipWeaponBase<HeroAnimatorSubstateMachine> unEquipWeaponBase)
            {
                return;
            }

            CharacterHandBase characterHandBase = unEquipWeaponBase.ParentModel.ParentModel.MainHandWeapon;

            if (characterHandBase == null)
            {
                return;
            }

            int instanceId = characterHandBase.GetInstanceID();
            Log.LogInfo($"[{nameof(BetterSheathingAnimations)}] {nameof(UnEquipWeaponBaseOnExitPatch)}"
                + $" on CharacterHandBase of instance ID: {instanceId}");

            // if (!_defaultScales.TryGetValue(characterHandBase, out var defaultScale))
            // {
            //     return;
            // }

            characterHandBase.gameObject.transform.localScale = Vector3.one;
        }
    }

    // [HarmonyPatch(typeof(CharacterHandBase), nameof(CharacterHandBase.HideWeapon))]
    // internal class HideWeaponPatch
    // {
    //     private static void Postfix(object __instance, Hero.HideWeaponData hideWeaponData)
    //     {
    //         if (__instance is not CharacterHandBase characterHandBase)
    //         {
    //             return;
    //         }

    //         int instanceId = characterHandBase.GetInstanceID();
    //         Log.LogInfo($"[BetterSheathingAnimations] CharacterHandBase instance ID: {instanceId}");

    //         _handSheathingData.TryGetValue(instanceId, out var sheathingData);

    //         if (hideWeaponData.instantHide || hideWeaponData.forceHide)
    //         {
    //             Log.LogInfo($"[BetterSheathingAnimations] {instanceId}: instant hide or force hide");
    //             return;
    //         }

    //         if (characterHandBase.gameObject != null)
    //         {
    //             if (sheathingData != null)
    //             {
    //                 sheathingData.DefaultScale = characterHandBase.gameObject.transform.localScale;
    //             }
    //             else
    //             {
    //                 _handSheathingData.Add(
    //                     instanceId,
    //                     new SheathingData
    //                     {
    //                         DefaultScale = characterHandBase.gameObject.transform.localScale
    //                     });
    //                 Log.LogInfo($"[BetterSheathingAnimations] {instanceId}: new sheathing data");
    //             }

    //             // At this point unequipping hiding/aka rescale works, but breaks if there is several (uneven)
    //             // quick equip/unequip inputs in a row. In such a case the character ends up equipping an invisible weapon.
    //             // Subsequent unequip/equip fixes it.
    //             Log.LogInfo($"[BetterSheathingAnimations] {instanceId}: rescaling");
    //             RescaleAfterDelayAsync(characterHandBase.gameObject.transform, 1.05f, Vector3.zero, _handSheathingData[instanceId])
    //                 .Forget();
    //         }
    //     }
    // }

    // [HarmonyPatch(typeof(CharacterHandBase), nameof(CharacterHandBase.ShowWeapon))]
    // internal class ShowWeaponPatch
    // {
    //     private static void Prefix(object __instance)
    //     {
    //         if (__instance is not CharacterHandBase characterHandBase)
    //         {
    //             return;
    //         }

    //         int instanceId = characterHandBase.GetInstanceID();

    //         // if (_handSheathingData.TryGetValue(instanceId, out var sheathingData))
    //         // {
    //         //     sheathingData.CancellationTokenSource?.Cancel();
    //         // }

    //         if (characterHandBase.gameObject != null)
    //         {
    //             characterHandBase.gameObject.transform.localScale = Vector3.one;

    //             // Trying to set scale to 0, then resetting scale to 1 here (reverse of hiding weapon scaling)
    //             // makes the weapon appear scaled to 0/hidden on loading the game.
    //             // Maybe hook into another weapon, drop UniTask or see how async is handled elsewhere in the game?
    //         }
    //     }
    // }

    // private static async UniTaskVoid RescaleAfterDelayAsync(Transform target, float delay, Vector3 scaleTo, SheathingData sheathingData)
    // {
    //     await UniTask.WaitForSeconds(delay, cancellationToken: sheathingData.CancellationTokenSource.Token);

    //     // Fallback
    //     if (sheathingData.CancellationTokenSource.Token.IsCancellationRequested)
    //     {
    //         Log.LogInfo($"[BetterSheathingAnimations] cancellation requested for {target.gameObject.name}");
    //         target.localScale = sheathingData.DefaultScale;
    //         return;
    //     }

    //     target.localScale = scaleTo;
    //     Log.LogInfo($"[BetterSheathingAnimations] rescale done for {target.gameObject.name}");
    // }

    // private class SheathingData
    // {
    //     public Vector3 DefaultScale { get; set; }
    //     public CancellationTokenSource CancellationTokenSource { get; set; } = new();
    // }
}