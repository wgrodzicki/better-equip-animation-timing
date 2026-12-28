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

    private const float _HideWeaponTimePoint = 0.5f;
    private const float _ShowWeaponTimePoint = 0.5f;

    // private static Vector3 _mainHandDefaultLocalScale = Vector3.one;
    // private static Vector3 _offHandDefaultLocalScale = Vector3.one;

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

    private static void RescaleWeapon(CharacterHandBase weapon, Vector3 scale)
    {
        if (weapon == null)
        {
            return;
        }

        if (weapon.transform.localScale == scale)
        {
            return;
        }

        weapon.transform.localScale = scale;
    }

    #region Equip

    [HarmonyPatch(typeof(HeroAnimatorState), nameof(HeroAnimatorState.Enter))]
    internal class HeroAnimatorStateEnterPatch
    {
        private static void Postfix(object __instance)
        {
            if (__instance is not HeroAnimatorState heroAnimatorState)
            {
                return;
            }

            Log.LogInfo(
                $"[{nameof(BetterSheathingAnimations)}]"
                + $" [{nameof(HeroAnimatorStateEnterPatch)}]"
                + $" {nameof(heroAnimatorState.StateToEnter)}: {heroAnimatorState.StateToEnter}");

            if (heroAnimatorState.StateToEnter != HeroStateType.EquipWeapon
                && heroAnimatorState.StateToEnter != HeroStateType.EquipWeaponAlternate)
            {
                return;
            }

            CharacterHandBase mainHandWeapon = heroAnimatorState.ParentModel.ParentModel.MainHandWeapon;
            CharacterHandBase offHandWeapon = heroAnimatorState.ParentModel.ParentModel.OffHandWeapon;

            if (mainHandWeapon != null)
            {
                // Log.LogInfo(
                //     $"[{nameof(BetterSheathingAnimations)}]"
                //     + $" [{nameof(HeroAnimatorStateEnterPatch)}]"
                //     + $" Setting {nameof(mainHandWeapon)} {mainHandWeapon.GetInstanceID()} default to {mainHandWeapon.transform.localScale}");

                // _mainHandDefaultLocalScale = mainHandWeapon.transform.localScale;
                RescaleWeapon(mainHandWeapon, Vector3.zero);

                Log.LogInfo(
                    $"[{nameof(BetterSheathingAnimations)}]"
                    + $" [{nameof(HeroAnimatorStateEnterPatch)}]"
                    + $" {nameof(mainHandWeapon)} {mainHandWeapon.GetInstanceID()} scaled to {mainHandWeapon.transform.localScale}");
            }

            if (offHandWeapon != null)
            {
                // Log.LogInfo(
                //     $"[{nameof(BetterSheathingAnimations)}]"
                //     + $" [{nameof(HeroAnimatorStateEnterPatch)}]"
                //     + $" Setting {nameof(offHandWeapon)} {offHandWeapon.GetInstanceID()} default to {offHandWeapon.transform.localScale}");

                // _offHandDefaultLocalScale = offHandWeapon.transform.localScale;
                RescaleWeapon(offHandWeapon, Vector3.zero);

                Log.LogInfo(
                    $"[{nameof(BetterSheathingAnimations)}]"
                    + $" [{nameof(HeroAnimatorStateEnterPatch)}]"
                    + $" {nameof(offHandWeapon)} {offHandWeapon.GetInstanceID()} scaled to {offHandWeapon.transform.localScale}");
            }
        }
    }

    [HarmonyPatch(typeof(EquipWeaponBase<HeroAnimatorSubstateMachine>), "OnUpdate")]
    internal class EquipWeaponBaseOnUpdatePatch
    {
        private static void Postfix(object __instance)
        {
            if (__instance is not EquipWeaponBase<HeroAnimatorSubstateMachine> equipWeaponBase)
            {
                return;
            }

            CharacterHandBase mainHandWeapon = equipWeaponBase.ParentModel.ParentModel.MainHandWeapon;
            CharacterHandBase offHandWeapon = equipWeaponBase.ParentModel.ParentModel.OffHandWeapon;

            if (mainHandWeapon == null && offHandWeapon == null)
            {
                return;
            }

            float timeElapsedNormalized = equipWeaponBase.TimeElapsedNormalized;

            Log.LogInfo(
                $"[{nameof(BetterSheathingAnimations)}]"
                + $" [{nameof(EquipWeaponBaseOnUpdatePatch)}]"
                + $" {nameof(timeElapsedNormalized)}: {timeElapsedNormalized}");

            if (Math.Abs(timeElapsedNormalized) >= _ShowWeaponTimePoint)
            {
                RescaleWeapon(mainHandWeapon, Vector3.one);

                Log.LogInfo(
                    $"[{nameof(BetterSheathingAnimations)}]"
                    + $" [{nameof(EquipWeaponBaseOnUpdatePatch)}]"
                    + $" {nameof(mainHandWeapon)} {mainHandWeapon.GetInstanceID()} scaled to {mainHandWeapon.transform.localScale}");

                RescaleWeapon(offHandWeapon, Vector3.one);

                Log.LogInfo(
                    $"[{nameof(BetterSheathingAnimations)}]"
                    + $" [{nameof(EquipWeaponBaseOnUpdatePatch)}]"
                    + $" {nameof(offHandWeapon)} {offHandWeapon.GetInstanceID()} scaled to {offHandWeapon.transform.localScale}");
            }
        }
    }

    [HarmonyPatch(typeof(HeroAnimatorState), "Exit")]
    internal class HeroAnimatorStateExitPatch
    {
        private static void Prefix(object __instance)
        {
            if (__instance is not HeroAnimatorState heroAnimatorState)
            {
                return;
            }

            Log.LogInfo(
                $"[{nameof(BetterSheathingAnimations)}]"
                + $" [{nameof(HeroAnimatorStateExitPatch)}]"
                + $" {nameof(heroAnimatorState.StateToEnter)}: {heroAnimatorState.StateToEnter}");

            if (heroAnimatorState.StateToEnter != HeroStateType.EquipWeapon
                && heroAnimatorState.StateToEnter != HeroStateType.EquipWeaponAlternate)
            {
                return;
            }

            CharacterHandBase mainHandWeapon = heroAnimatorState.ParentModel.ParentModel.MainHandWeapon;
            CharacterHandBase offHandWeapon = heroAnimatorState.ParentModel.ParentModel.OffHandWeapon;

            RescaleWeapon(mainHandWeapon, Vector3.one);

            Log.LogInfo(
                $"[{nameof(BetterSheathingAnimations)}]"
                + $" [{nameof(HeroAnimatorStateExitPatch)}]"
                + $" {nameof(mainHandWeapon)} {mainHandWeapon.GetInstanceID()} scaled to {mainHandWeapon.transform.localScale}");

            RescaleWeapon(offHandWeapon, Vector3.one);

            Log.LogInfo(
                $"[{nameof(BetterSheathingAnimations)}]"
                + $" [{nameof(HeroAnimatorStateExitPatch)}]"
                + $" {nameof(offHandWeapon)} {offHandWeapon.GetInstanceID()} scaled to {offHandWeapon.transform.localScale}");
        }
    }

    #endregion

    // Unequip works on its own in the current state

    #region Unequip

    [HarmonyPatch(typeof(UnEquipWeaponBase<HeroAnimatorSubstateMachine>), "AfterEnter")]
    internal class UnEquipWeaponBaseAfterEnterPatch
    {
        private static void Postfix(object __instance)
        {
            if (__instance is not UnEquipWeaponBase<HeroAnimatorSubstateMachine> unEquipWeaponBase)
            {
                return;
            }

            CharacterHandBase mainHandWeapon = unEquipWeaponBase.ParentModel.ParentModel.MainHandWeapon;
            CharacterHandBase offHandWeapon = unEquipWeaponBase.ParentModel.ParentModel.OffHandWeapon;

            // if (mainHandWeapon != null)
            // {
            //     _mainHandDefaultLocalScale = mainHandWeapon.transform.localScale;
            // }

            // if (offHandWeapon != null)
            // {
            //     _offHandDefaultLocalScale = offHandWeapon.transform.localScale;
            // }
        }
    }

    [HarmonyPatch(typeof(UnEquipWeaponBase<HeroAnimatorSubstateMachine>), "OnUpdate")]
    internal class UnEquipWeaponBaseOnUpdatePatch
    {
        private static void Postfix(object __instance)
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

            if (Math.Abs(timeElapsedNormalized) < _HideWeaponTimePoint)
            {
                return;
            }

            RescaleWeapon(mainHandWeapon, Vector3.zero);
            RescaleWeapon(offHandWeapon, Vector3.zero);
        }
    }

    [HarmonyPatch(typeof(UnEquipWeaponBase<HeroAnimatorSubstateMachine>), "OnExit")]
    internal class UnEquipWeaponBaseOnExitPatch
    {
        private static void Prefix(object __instance)
        {
            if (__instance is not UnEquipWeaponBase<HeroAnimatorSubstateMachine> unEquipWeaponBase)
            {
                return;
            }

            CharacterHandBase mainHandWeapon = unEquipWeaponBase.ParentModel.ParentModel.MainHandWeapon;
            CharacterHandBase offHandWeapon = unEquipWeaponBase.ParentModel.ParentModel.OffHandWeapon;

            RescaleWeapon(mainHandWeapon, Vector3.one);
            RescaleWeapon(offHandWeapon, Vector3.one);
        }
    }

    #endregion

}