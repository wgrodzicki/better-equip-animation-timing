using BepInEx;
using Awaken.TG.Main.Animations.FSM.Heroes.Base;
using Awaken.TG.Main.Heroes.Combat;
using Awaken.TG.Main.Animations.FSM.Heroes.States.Shared;
using HarmonyLib;
using UnityEngine;
using System;
using System.Reflection;
using Awaken.TG.Assets;
using Awaken.TG.Main.Animations.FSM.Heroes.Machines;

namespace Rosynant.BetterEquipAnimationTiming;

public sealed partial class BetterEquipAnimationTiming : BaseUnityPlugin
{
    private const float _HideWeaponTimePoint = 0.7f;
    private const float _HideOffhandWeaponDualWieldTimePoint = 0.5f;

    [HarmonyPatch(typeof(UnEquipWeaponBase<HeroAnimatorSubstateMachine>), "OnUpdate")]
    internal class UnEquipWeaponBaseOnUpdatePatch
    {
        private static readonly FieldInfo _arrowInMainHandField = AccessTools.Field(typeof(CharacterBow), "_arrowInMainHand");
        private static readonly FieldInfo _arrowInCtrlField = AccessTools.Field(typeof(CharacterBow), "_arrowInCtrl");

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

            bool isDualWielding = heroAnimatorState.ParentModel is DualHandedFSM;
            float timeElapsedNormalized = heroAnimatorState.TimeElapsedNormalized;

            // Keep a separate timepoint for the offhand when dual wielding,
            // since it goes to a different slot than the main weapon.
            if (Math.Abs(timeElapsedNormalized) >= _HideOffhandWeaponDualWieldTimePoint)
            {
                if (isDualWielding)
                {
                    RescaleUnequippedWeapon(offHandWeapon, _arrowInMainHandField, _arrowInCtrlField);
                }
            }

            if (Math.Abs(timeElapsedNormalized) >= _HideWeaponTimePoint)
            {
                RescaleUnequippedWeapon(mainHandWeapon, _arrowInMainHandField, _arrowInCtrlField);

                if (!isDualWielding)
                {
                    RescaleUnequippedWeapon(offHandWeapon, _arrowInMainHandField, _arrowInCtrlField);
                }
            }
        }

        private static void RescaleUnequippedWeapon(CharacterHandBase weapon, FieldInfo arrowInMainField, FieldInfo arrowInCtrlField)
        {
            if (weapon == null)
            {
                return;
            }

            Vector3 initialScale = weapon.transform.localScale;
            bool wasRescaled = RescaleWeapon(weapon, Vector3.zero);

            if (!wasRescaled)
            {
                return;
            }

            Log.LogDebug(
                $"[{nameof(UnEquipWeaponBaseOnUpdatePatch)}]"
                + $" {nameof(weapon)} {weapon.ID}"
                + $" scaled to {weapon.transform.localScale} from {initialScale}");

            // Scaling the bow is not enough, it is necessary to deactivate
            // the arrows to hide them and thier vfxes.
            if (weapon is CharacterBow characterBowMain)
            {
                Log.LogDebug(
                    $"[{nameof(UnEquipWeaponBaseOnUpdatePatch)}]"
                    + $" {nameof(weapon)} {weapon.ID}"
                    + $" is a {nameof(CharacterBow)}, deactivating arrows...");

                if (arrowInMainField.GetValue(characterBowMain) is IPooledInstance pooledInstanceMain
                    && pooledInstanceMain.Instance != null)
                {
                    pooledInstanceMain.Instance.SetActive(false);
                }

                if (arrowInCtrlField.GetValue(characterBowMain) is IPooledInstance pooledInstanceCtrl
                    && pooledInstanceCtrl.Instance != null)
                {
                    pooledInstanceCtrl.Instance.SetActive(false);
                }
            }
        }
    }
}