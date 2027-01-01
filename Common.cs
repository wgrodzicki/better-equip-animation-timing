using BepInEx;
using Awaken.TG.Main.Animations.FSM.Heroes.Base;
using Awaken.TG.Main.Heroes.Combat;
using HarmonyLib;
using UnityEngine;

namespace Rosynant.BetterEquipAnimationTiming;

public sealed partial class BetterEquipAnimationTiming : BaseUnityPlugin
{
    private static bool RescaleWeapon(CharacterHandBase weapon, Vector3 scale)
    {
        if (weapon == null)
        {
            return false;
        }

        if (weapon.transform.localScale == scale)
        {
            return false;
        }

        weapon.transform.localScale = scale;
        return true;
    }

    [HarmonyPatch(typeof(HeroAnimatorState), nameof(HeroAnimatorState.Exit))]
    internal class HeroAnimatorStateExitPatch
    {
        private static void Prefix(object __instance)
        {
            if (__instance is not HeroAnimatorState heroAnimatorState)
            {
                return;
            }

            Log.LogDebug(
                $"[{nameof(HeroAnimatorStateExitPatch)}]"
                + $" {nameof(heroAnimatorState.Type)}: {heroAnimatorState.Type}");

            if (heroAnimatorState.Type != HeroStateType.EquipWeapon
                && heroAnimatorState.Type != HeroStateType.EquipWeaponAlternate
                && heroAnimatorState.Type != HeroStateType.UnEquipWeapon
                && heroAnimatorState.Type != HeroStateType.UnEquipWeaponAlternate)
            {
                return;
            }

            CharacterHandBase mainHandWeapon = heroAnimatorState.ParentModel.ParentModel.MainHandWeapon;
            CharacterHandBase offHandWeapon = heroAnimatorState.ParentModel.ParentModel.OffHandWeapon;

            // Make sure weapons are always properly scaled back when exiting the animations.
            if (mainHandWeapon != null)
            {
                Vector3 initialScale = mainHandWeapon.transform.localScale;
                bool wasRescaled = RescaleWeapon(mainHandWeapon, Vector3.one);

                if (wasRescaled)
                {
                    Log.LogDebug(
                        $"[{nameof(HeroAnimatorStateExitPatch)}]"
                        + $" {nameof(mainHandWeapon)} {mainHandWeapon.ID}"
                        + $" scaled to {mainHandWeapon.transform.localScale} from {initialScale}");
                }
            }

            if (offHandWeapon != null)
            {
                Vector3 initialScale = offHandWeapon.transform.localScale;
                bool wasRescaled = RescaleWeapon(offHandWeapon, Vector3.one);

                if (wasRescaled)
                {
                    Log.LogDebug(
                        $"[{nameof(HeroAnimatorStateExitPatch)}]"
                        + $" {nameof(offHandWeapon)} {offHandWeapon.ID}"
                        + $" scaled to {offHandWeapon.transform.localScale} from {initialScale}");
                }
            }
        }
    }
}