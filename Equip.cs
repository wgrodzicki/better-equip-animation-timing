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
using Awaken.ECS.DrakeRenderer.Authoring;

namespace Rosynant.BetterEquipAnimationTiming;

public sealed partial class BetterEquipAnimationTiming : BaseUnityPlugin
{
    private const float _ShowWeaponTimePoint = 0.2f;

    [HarmonyPatch(typeof(CharacterHandBase), "AttachToHero")]
    internal class CharacterHandBaseAttachToHeroPatch
    {
        private static void Prefix(object __instance, Hero hero)
        {
            if (__instance is not CharacterHandBase characterHandBase)
            {
                Log.LogDebug(
                    $"[{nameof(CharacterHandBaseAttachToHeroPatch)}]"
                    + $" {nameof(__instance)} is {__instance.GetType()}");

                return;
            }

            Log.LogDebug(
                $"[{nameof(CharacterHandBaseAttachToHeroPatch)}]"
                + $" {nameof(hero.CanUseEquippedWeapons)}: {hero.CanUseEquippedWeapons}");

            if (!hero.CanUseEquippedWeapons)
            {
                return;
            }

            if (characterHandBase != null)
            {
                Vector3 initialScale = characterHandBase.transform.localScale;
                bool wasRescaled = RescaleWeapon(characterHandBase, Vector3.zero);

                if (wasRescaled)
                {
                    Log.LogDebug(
                        $"[{nameof(CharacterHandBaseAttachToHeroPatch)}]"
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
                    bool wasRescaled = RescaleWeapon(characterHandBase, Vector3.one);

                    if (wasRescaled)
                    {
                        Log.LogDebug(
                            $"[{nameof(CharacterHandBaseAttachToHeroPatch)}]"
                            + $" {nameof(characterHandBase)} {characterHandBase.ID}"
                            + $" scaled to {characterHandBase.transform.localScale} from {initialScale} (after delay)"
                            + $" {nameof(isEquipping)}: {isEquipping}");
                    }
                }
            }
        }
    }

    [HarmonyPatch(typeof(DrakeLodGroup), nameof(DrakeLodGroup.Spawn))]
    internal class DrakeLodGroupSpawnPatch
    {
        private static void Prefix(object __instance, out CharacterHandBase? __state)
        {
            __state = null;

            if (__instance is not DrakeLodGroup drakeLodGroup)
            {
                return;
            }

            CharacterHandBase weapon = drakeLodGroup.GetComponentInParent<CharacterHandBase>(true);

            if (weapon == null)
            {
                return;
            }

            if (weapon.transform.localScale != Vector3.zero)
            {
                return;
            }

            Vector3 initialScale = weapon.transform.localScale;
            bool wasRescaled = RescaleWeapon(weapon, Vector3.one);

            if (wasRescaled)
            {
                Log.LogDebug(
                    $"[{nameof(DrakeLodGroupSpawnPatch)}]"
                    + $" {nameof(weapon)} {weapon.ID}"
                    + $" scaled to {weapon.transform.localScale} from {initialScale}");
            }

            __state = weapon;
        }

        private static void Postfix(object __instance, CharacterHandBase? __state)
        {
            if (__instance is not DrakeLodGroup drakeLodGroup)
            {
                return;
            }

            if (__state == null)
            {
                return;
            }

            Vector3 initialScale = __state.transform.localScale;
            bool wasRescaled = RescaleWeapon(__state, Vector3.zero);

            if (wasRescaled)
            {
                Log.LogDebug(
                    $"[{nameof(DrakeLodGroupSpawnPatch)}]"
                    + $" {nameof(__state)} {__state.ID}"
                    + $" scaled to {__state.transform.localScale} from {initialScale}");
            }
        }
    }

    [HarmonyPatch(typeof(HeroAnimatorState), nameof(HeroAnimatorState.Enter))]
    internal class HeroAnimatorStateEnterPatch
    {
        private static void Postfix(object __instance)
        {
            if (__instance is not HeroAnimatorState heroAnimatorState)
            {
                return;
            }

            Log.LogDebug(
                $"[{nameof(HeroAnimatorStateEnterPatch)}]"
                + $" {nameof(heroAnimatorState.Type)}: {heroAnimatorState.Type}");

            if (heroAnimatorState.Type != HeroStateType.EquipWeapon
                && heroAnimatorState.Type != HeroStateType.EquipWeaponAlternate)
            {
                return;
            }

            CharacterHandBase mainHandWeapon = heroAnimatorState.ParentModel.ParentModel.MainHandWeapon;
            CharacterHandBase offHandWeapon = heroAnimatorState.ParentModel.ParentModel.OffHandWeapon;

            if (mainHandWeapon != null)
            {
                Vector3 initialScale = mainHandWeapon.transform.localScale;
                bool wasRescaled = RescaleWeapon(mainHandWeapon, Vector3.zero);

                if (wasRescaled)
                {
                    Log.LogDebug(
                        $"[{nameof(HeroAnimatorStateEnterPatch)}]"
                        + $" {nameof(mainHandWeapon)} {mainHandWeapon.ID}"
                        + $" scaled to {mainHandWeapon.transform.localScale} from {initialScale}");
                }
            }

            if (offHandWeapon != null)
            {
                Vector3 initialScale = offHandWeapon.transform.localScale;
                bool wasRescaled = RescaleWeapon(offHandWeapon, Vector3.zero);

                if (wasRescaled)
                {
                    Log.LogDebug(
                        $"[{nameof(HeroAnimatorStateEnterPatch)}]"
                        + $" {nameof(offHandWeapon)} {offHandWeapon.ID}"
                        + $" scaled to {offHandWeapon.transform.localScale} from {initialScale}");
                }
            }
        }
    }

    [HarmonyPatch(typeof(EquipWeaponBase<HeroAnimatorSubstateMachine>), "OnUpdate")]
    internal class EquipWeaponBaseOnUpdatePatch
    {
        private static void Postfix(object __instance)
        {
            if (__instance is not HeroAnimatorState heroAnimatorState)
            {
                return;
            }

            CharacterHandBase mainHandWeapon = heroAnimatorState.ParentModel.ParentModel.MainHandWeapon;
            CharacterHandBase offHandWeapon = heroAnimatorState.ParentModel.ParentModel.OffHandWeapon;

            if (mainHandWeapon == null && offHandWeapon == null)
            {
                return;
            }

            if (heroAnimatorState.Type != HeroStateType.EquipWeapon
                && heroAnimatorState.Type != HeroStateType.EquipWeaponAlternate)
            {
                return;
            }

            float timeElapsedNormalized = heroAnimatorState.TimeElapsedNormalized;

            if (Math.Abs(timeElapsedNormalized) >= _ShowWeaponTimePoint)
            {
                if (mainHandWeapon != null)
                {
                    Vector3 initialScale = mainHandWeapon.transform.localScale;
                    bool wasRescaled = RescaleWeapon(mainHandWeapon, Vector3.one);

                    if (wasRescaled)
                    {
                        Log.LogDebug(
                            $"[{nameof(EquipWeaponBaseOnUpdatePatch)}]"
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
                            $"[{nameof(EquipWeaponBaseOnUpdatePatch)}]"
                            + $" {nameof(offHandWeapon)} {offHandWeapon.ID}"
                            + $" scaled to {offHandWeapon.transform.localScale} from {initialScale}");
                    }
                }
            }
        }
    }
}