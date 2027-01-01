using BepInEx;
using Awaken.TG.Main.Animations.FSM.Heroes.Base;
using Awaken.TG.Main.Heroes.Combat;
using Awaken.TG.Main.Animations.FSM.Heroes.States.Shared;
using HarmonyLib;
using UnityEngine;
using System;
using Awaken.TG.Main.Heroes;
using Cysharp.Threading.Tasks;
using Awaken.TG.Main.Fights.Utils;

namespace Rosynant.BetterEquipAnimationTiming;

public sealed partial class BetterEquipAnimationTiming : BaseUnityPlugin
{
    private const float _ShowWeaponTimePoint = 0.2f;

    // Causes weapons to be drawn downscaled
    [HarmonyPatch(typeof(CharacterHandBase), "AttachToHero")]
    internal class CharacterHandBaseAttachToHeroPatch
    {
        private static void Prefix(object __instance, Hero hero)
        {
            if (__instance is not CharacterHandBase characterHandBase)
            {
                Log.LogInfo(
                    $" [{nameof(CharacterHandBaseAttachToHeroPatch)}]"
                    + $" {nameof(__instance)} is {__instance.GetType()}");

                return;
            }

            Log.LogInfo(
                $" [{nameof(CharacterHandBaseAttachToHeroPatch)}]"
                + $" {nameof(hero.CanUseEquippedWeapons)}: {hero.CanUseEquippedWeapons}");

            if (!hero.CanUseEquippedWeapons)
            {
                return;
            }

            if (characterHandBase != null)
            {
                Vector3 initialScale = characterHandBase.transform.localScale;
                bool rescaled = RescaleWeapon(characterHandBase, Vector3.zero);

                if (rescaled)
                {
                    Log.LogInfo(
                        $" [{nameof(CharacterHandBaseAttachToHeroPatch)}]"
                        + $" {nameof(characterHandBase)} {characterHandBase.ID}"
                        + $" scaled to {characterHandBase.transform.localScale} from {initialScale}");
                }

                RescaleFallbackAsync(characterHandBase, hero).Forget();
            }

            async UniTaskVoid RescaleFallbackAsync(CharacterHandBase characterHandBase, Hero hero)
            {
                if (characterHandBase == null || hero == null)
                {
                    return;
                }

                await AsyncUtil.DelayFrame(characterHandBase, 5);

                if (characterHandBase == null || hero == null)
                {
                    return;
                }

                bool isEquipping = hero.VHeroController.Target.Elements<HeroAnimatorSubstateMachine>()
                    .Any(x => x.IsCurrentState(HeroStateType.EquipWeapon) || x.IsCurrentState(HeroStateType.EquipWeaponAlternate));

                if (!isEquipping)
                {
                    Vector3 initialScale = characterHandBase.transform.localScale;
                    bool rescaled = RescaleWeapon(characterHandBase, Vector3.one);

                    if (rescaled)
                    {
                        Log.LogInfo(
                            $" [{nameof(CharacterHandBaseAttachToHeroPatch)}]"
                            + $" {nameof(characterHandBase)} {characterHandBase.ID}"
                            + $" scaled to {characterHandBase.transform.localScale} from {initialScale} (after delay)"
                            + $" {nameof(isEquipping)}: {isEquipping}");
                    }
                }
            }
        }
    }

    // This is a working solution, the only problem is that the weapon shows up for a frame, only then is properly downscaled
    // and rescaled

    // [HarmonyPatch(typeof(HeroAnimatorState), nameof(HeroAnimatorState.Enter))]
    // internal class HeroAnimatorStateEnterPatch
    // {
    //     private static void Postfix(object __instance)
    //     {
    //         if (__instance is not HeroAnimatorState heroAnimatorState)
    //         {
    //             return;
    //         }

    //         Log.LogInfo(
    //             $" [{nameof(HeroAnimatorStateEnterPatch)}]"
    //             + $" {nameof(heroAnimatorState.Type)}: {heroAnimatorState.Type}");

    //         if (heroAnimatorState.Type != HeroStateType.EquipWeapon
    //             && heroAnimatorState.Type != HeroStateType.EquipWeaponAlternate)
    //         {
    //             return;
    //         }

    //         CharacterHandBase mainHandWeapon = heroAnimatorState.ParentModel.ParentModel.MainHandWeapon;
    //         CharacterHandBase offHandWeapon = heroAnimatorState.ParentModel.ParentModel.OffHandWeapon;

    //         if (mainHandWeapon != null)
    //         {
    //             bool rescaled = RescaleWeapon(mainHandWeapon, Vector3.zero);

    //             Log.LogInfo(
    //                 $" [{nameof(HeroAnimatorStateEnterPatch)}]"
    //                 + $" {nameof(mainHandWeapon)} {mainHandWeapon.ID}"
    //                 + $" scaled to {mainHandWeapon.transform.localScale}: {rescaled}");
    //         }

    //         if (offHandWeapon != null)
    //         {
    //             bool rescaled = RescaleWeapon(offHandWeapon, Vector3.zero);

    //             Log.LogInfo(
    //                 $" [{nameof(HeroAnimatorStateEnterPatch)}]"
    //                 + $" {nameof(offHandWeapon)} {offHandWeapon.ID}"
    //                 + $" scaled to {offHandWeapon.transform.localScale}: {rescaled}");
    //         }
    //     }
    // }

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

            if (equipWeaponBase.Type != HeroStateType.EquipWeapon
                && equipWeaponBase.Type != HeroStateType.EquipWeaponAlternate)
            {
                return;
            }

            float timeElapsedNormalized = equipWeaponBase.TimeElapsedNormalized;

            if (Math.Abs(timeElapsedNormalized) >= _ShowWeaponTimePoint)
            {
                if (mainHandWeapon != null)
                {
                    Vector3 initialScale = mainHandWeapon.transform.localScale;
                    bool rescaled = RescaleWeapon(mainHandWeapon, Vector3.one);

                    if (rescaled)
                    {
                        Log.LogInfo(
                            $" [{nameof(EquipWeaponBaseOnUpdatePatch)}]"
                            + $" {nameof(mainHandWeapon)} {mainHandWeapon.ID}"
                            + $" scaled to {mainHandWeapon.transform.localScale} from {initialScale}");
                    }
                }

                if (offHandWeapon != null)
                {
                    Vector3 initialScale = offHandWeapon.transform.localScale;
                    bool rescaled = RescaleWeapon(offHandWeapon, Vector3.one);

                    if (rescaled)
                    {
                        Log.LogInfo(
                            $" [{nameof(EquipWeaponBaseOnUpdatePatch)}]"
                            + $" {nameof(offHandWeapon)} {offHandWeapon.ID}"
                            + $" scaled to {offHandWeapon.transform.localScale} from {initialScale}");
                    }
                }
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

            if (heroAnimatorState.Type != HeroStateType.EquipWeapon
                && heroAnimatorState.Type != HeroStateType.EquipWeaponAlternate)
            {
                return;
            }

            Log.LogInfo(
                $" [{nameof(HeroAnimatorStateExitPatch)}]"
                + $" {nameof(heroAnimatorState.Type)}: {heroAnimatorState.Type}");

            CharacterHandBase mainHandWeapon = heroAnimatorState.ParentModel.ParentModel.MainHandWeapon;
            CharacterHandBase offHandWeapon = heroAnimatorState.ParentModel.ParentModel.OffHandWeapon;

            if (mainHandWeapon != null)
            {
                Vector3 initialScale = mainHandWeapon.transform.localScale;
                bool rescaled = RescaleWeapon(mainHandWeapon, Vector3.one);

                if (rescaled)
                {
                    Log.LogInfo(
                        $" [{nameof(HeroAnimatorStateExitPatch)}]"
                        + $" {nameof(mainHandWeapon)} {mainHandWeapon.ID}"
                        + $" scaled to {mainHandWeapon.transform.localScale} from {initialScale}");
                }
            }

            if (offHandWeapon != null)
            {
                Vector3 initialScale = offHandWeapon.transform.localScale;
                bool rescaled = RescaleWeapon(offHandWeapon, Vector3.one);

                if (rescaled)
                {
                    Log.LogInfo(
                        $" [{nameof(HeroAnimatorStateExitPatch)}]"
                        + $" {nameof(offHandWeapon)} {offHandWeapon.ID}"
                        + $" scaled to {offHandWeapon.transform.localScale} from {initialScale}");
                }
            }
        }
    }
}