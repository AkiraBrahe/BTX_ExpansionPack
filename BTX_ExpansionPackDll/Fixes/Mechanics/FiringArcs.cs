using BattleTech;
using CustAmmoCategories;
using CustomUnits;
using UnityEngine;

namespace BTX_ExpansionPack.Fixes.Mechanics
{
    /// <summary>
    /// Overrides mech and vehicle firing-arc checks using initialized actor stats and mech quirks.
    /// </summary>
    internal class FiringArcs
    {
        #region Main Logic

        /// <summary>
        /// Overrides the default firing-arc check for mechs.
        /// </summary>
        [HarmonyPatch(typeof(Mech), "IsTargetPositionInFiringArc")]
        public static class Mech_IsTargetPositionInFiringArc
        {
            [HarmonyPrefix]
            [HarmonyPriority(Priority.First)]
            public static bool Prefix(ref bool __runOriginal, Mech __instance, ICombatant targetUnit, Vector3 attackPosition, Quaternion attackRotation, Vector3 targetPosition, ref bool __result)
            {
                // Standing on building
                if (targetUnit.Type == TaggedObjectType.Building &&
                    targetUnit is BattleTech.Building building &&
                    !string.IsNullOrEmpty(__instance.standingOnBuildingGuid))
                {
                    string text = __instance.standingOnBuildingGuid + ".Building";
                    if (__instance.standingOnBuildingGuid == building.GUID || text == building.GUID)
                    {
                        __result = true;
                        __runOriginal = false;
                        return false;
                    }
                }

                float firingArc = __instance.FiringArc();
                if (firingArc <= 0f)
                    return true;

                if (firingArc >= 360f) // Full firing arc
                {
                    __result = true;
                    __runOriginal = false;
                    return false;
                }
                else
                {
                    var settings = CustomUnits.Core.Settings;
                    float distance = Vector3.Distance(attackPosition, targetUnit.CurrentPosition);
                    // Apply minimum firing arc for close-range targets
                    if (distance <= settings.CloseRangeFiringArcDistance)
                        firingArc = Mathf.Max(firingArc, settings.CloseRangeFiringArc);
                }


                float currentAngle = Mathf.Abs(Mathf.DeltaAngle(
                    PathingUtil.GetAngle(attackRotation * Vector3.forward),
                    PathingUtil.GetAngle(targetPosition - attackPosition)));
                __result = currentAngle < firingArc;
                __runOriginal = false;
                return false;
            }
        }

        /// <summary>
        /// Overrides the default firing-arc check for vehicles.
        /// </summary>
        [HarmonyPatch(typeof(Vehicle), "IsTargetPositionInFiringArc")]
        public static class Vehicle_IsTargetPositionInFiringArc
        {
            [HarmonyPrefix]
            [HarmonyPriority(Priority.First)]
            public static bool Prefix(ref bool __runOriginal, Vehicle __instance, ICombatant targetUnit, Vector3 attackPosition, Quaternion attackRotation, Vector3 targetPosition, ref bool __result)
            {
                float firingArc = __instance.FiringArc();
                if (firingArc <= 0f)
                    return true;

                if (firingArc >= 360f) // Full firing arc
                {
                    __result = true;
                    __runOriginal = false;
                    return false;
                }

                float currentAngle = Mathf.Abs(Mathf.DeltaAngle(
                    PathingUtil.GetAngle(attackRotation * Vector3.forward),
                    PathingUtil.GetAngle(targetPosition - attackPosition)));
                __result = currentAngle < firingArc;
                __runOriginal = false;
                return false;
            }
        }

        #endregion

        #region Patches

        /// <summary>
        /// Initializes firing-arc stat on mechs based on chassis quirks.
        /// </summary>
        [HarmonyPatch(typeof(AbstractActor), "InitEffectStats")]
        public static class AbstractActor_InitEffectStats
        {
            [HarmonyPostfix]
            [HarmonyPriority(Priority.Last)]
            public static void Postfix(AbstractActor __instance)
            {
                if (__instance is not Mech mech || mech is FakeVehicleMech || mech.FiringArc() > 0f)
                    return;

                float firingArc = mech.Combat.Constants.ToHit.FiringArcDegrees; // 60° by default
                if (mech is not TrooperSquad)
                {
                    // Resolve chassis quirks once; firing-arc checks read the actor stat.
                    var tags = mech.MechDef.Chassis.ChassisTags;
                    if (tags.Contains(QuirkTags.DIRECTIONAL_TORSO_MOUNT))
                        firingArc = 360f;
                    else if (tags.Contains(QuirkTags.NO_TORSO_TWIST))
                        firingArc /= 2f;
                    else if (tags.Contains(QuirkTags.EXTENDED_TORSO_TWIST))
                        firingArc *= 2f;
                }

                mech.FiringArc(firingArc);
            }
        }

        #endregion
    }
}