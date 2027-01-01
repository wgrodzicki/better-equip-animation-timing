using BepInEx;
using Awaken.TG.Main.Animations.FSM.Heroes.Base;
using Awaken.TG.Main.Heroes.Combat;
using Awaken.TG.Main.Animations.FSM.Heroes.States.Shared;
using HarmonyLib;
using UnityEngine;
using System;

namespace Rosynant.BetterEquipAnimationTiming;

public sealed partial class BetterEquipAnimationTiming : BaseUnityPlugin
{
    private const float _HideWeaponTimePoint = 0.7f;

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
}