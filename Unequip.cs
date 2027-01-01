using BepInEx;
using Awaken.TG.Main.Animations.FSM.Heroes.Base;
using Awaken.TG.Main.Heroes.Combat;
using Awaken.TG.Main.Animations.FSM.Heroes.States.Shared;
using HarmonyLib;
using UnityEngine;
using System;
using System.Reflection;
using Awaken.TG.Assets;

namespace Rosynant.BetterEquipAnimationTiming;

public sealed partial class BetterEquipAnimationTiming : BaseUnityPlugin
{
    private const float _HideWeaponTimePoint = 0.7f;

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

            float timeElapsedNormalized = heroAnimatorState.TimeElapsedNormalized;

            if (Math.Abs(timeElapsedNormalized) < _HideWeaponTimePoint)
            {
                return;
            }

            if (mainHandWeapon != null)
            {
                Vector3 initialScale = mainHandWeapon.transform.localScale;
                bool wasRescaled = RescaleWeapon(mainHandWeapon, Vector3.zero);

                if (wasRescaled)
                {
                    Log.LogDebug(
                        $"[{nameof(UnEquipWeaponBaseOnUpdatePatch)}]"
                        + $" {nameof(mainHandWeapon)} {mainHandWeapon.ID}"
                        + $" scaled to {mainHandWeapon.transform.localScale} from {initialScale}");

                    if (mainHandWeapon is CharacterBow characterBowMain)
                    {
                        Log.LogDebug(
                            $"[{nameof(UnEquipWeaponBaseOnUpdatePatch)}]"
                            + $" {nameof(mainHandWeapon)} {mainHandWeapon.ID}"
                            + $" is a {nameof(CharacterBow)}, deactivating arrows...");

                        if (_arrowInMainHandField.GetValue(characterBowMain) is IPooledInstance pooledInstanceMain
                            && pooledInstanceMain.Instance != null)
                        {
                            pooledInstanceMain.Instance.SetActive(false);
                        }

                        if (_arrowInCtrlField.GetValue(characterBowMain) is IPooledInstance pooledInstanceCtrl
                            && pooledInstanceCtrl.Instance != null)
                        {
                            pooledInstanceCtrl.Instance.SetActive(false);
                        }
                    }
                }
            }

            if (offHandWeapon != null)
            {
                Vector3 initialScale = offHandWeapon.transform.localScale;
                bool wasRescaled = RescaleWeapon(offHandWeapon, Vector3.zero);

                if (wasRescaled)
                {
                    Log.LogDebug(
                        $"[{nameof(UnEquipWeaponBaseOnUpdatePatch)}]"
                        + $" {nameof(offHandWeapon)} {offHandWeapon.ID}"
                        + $" scaled to {offHandWeapon.transform.localScale} from {initialScale}");

                    if (offHandWeapon is CharacterBow characterBowOff)
                    {
                        Log.LogDebug(
                            $"[{nameof(UnEquipWeaponBaseOnUpdatePatch)}]"
                            + $" {nameof(offHandWeapon)} {offHandWeapon.ID}"
                            + $" is a {nameof(CharacterBow)}, deactivating arrows...");

                        if (_arrowInMainHandField.GetValue(characterBowOff) is IPooledInstance pooledInstanceMain
                            && pooledInstanceMain.Instance != null)
                        {
                            pooledInstanceMain.Instance.SetActive(false);
                        }

                        if (_arrowInCtrlField.GetValue(characterBowOff) is IPooledInstance pooledInstanceCtrl
                            && pooledInstanceCtrl.Instance != null)
                        {
                            pooledInstanceCtrl.Instance.SetActive(false);
                        }
                    }
                }
            }
        }
    }
}