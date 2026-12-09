using BattleTech;
using CustomAmmoCategoriesPatches;

namespace BTX_ExpansionPack.Features.Combat
{
    /// <summary>
    /// Applies instability to the firing mech when firing gauss and artillery weapons.
    /// </summary>
    internal class SelfKnockdown
    {
        public static class WeaponInfo
        {
            public static bool ShouldApplySelfInstability { get; set; } = false;
            public static float SelfInstabilityBase { get; set; } = 0f;
        }

        [HarmonyPatch(typeof(Weapon), "InitStats")]
        public static class Weapon_InitStats
        {
            [HarmonyPostfix]
            public static void Postfix(Weapon __instance) =>
                __instance.SelfKnockdown = __instance.IsSelfKnockdownWeapon();
        }

        [HarmonyPatch(typeof(Weapon), "ProcessOnFiredFloatieEffects")]
        public static class Weapon_ProcessOnFiredFloatieEffects
        {
            [HarmonyPrefix]
            public static void Prefix(Weapon __instance)
            {
                if (__instance?.parent is not Mech mech)
                    return;

                WeaponInfo.ShouldApplySelfInstability = mech.isHasStability() && __instance.SelfKnockdown;
                WeaponInfo.SelfInstabilityBase = WeaponInfo.ShouldApplySelfInstability ? __instance.tonnage * 1.5f : 0f;
            }
        }

        [HarmonyPatch(typeof(AttackDirector), "OnAttackComplete")]
        public static class AttackDirector_OnAttackComplete
        {
            [HarmonyPrefix]
            public static void Prefix(AttackDirector __instance, MessageCenterMessage message)
            {
                if (WeaponInfo.ShouldApplySelfInstability)
                {
                    WeaponInfo.ShouldApplySelfInstability = false;

                    if (message is not AttackCompleteMessage attackCompleteMessage)
                        return;

                    int sequenceId = attackCompleteMessage.sequenceId;
                    var attackSequence = __instance.GetAttackSequence(sequenceId);
                    if (attackSequence?.attacker is Mech mech && mech.isHasStability())
                    {
                        float selfInstability = WeaponInfo.SelfInstabilityBase;
                        float instabilityToApply = (!mech.BracedLastRound || mech.DistMovedThisRound > 20f) ?
                            selfInstability :
                            selfInstability / 2f;

                        mech.AddAbsoluteInstability(instabilityToApply, StabilityChangeSource.Effect, mech.GUID);

                        if (!mech.NeedsInstabilityCheck) return;
                        mech.CheckForInstability();

                        if (!mech.IsFlaggedForKnockdown) return;
                        mech.HandleKnockdown(-1, $"{mech.DisplayName}_FromSelfInstability", mech.CurrentPosition, null);
                        mech.DoneWithActor();
                        mech.OnActivationEnd(mech.GUID, -1);
                    }
                }
            }
        }
    }
}