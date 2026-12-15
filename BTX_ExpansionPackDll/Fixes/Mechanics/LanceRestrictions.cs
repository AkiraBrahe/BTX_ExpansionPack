using BattleTech;
using BattleTech.UI;
using CustomUnits;
using Localize;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BTX_ExpansionPack.Fixes.Mechanics
{
    internal static class LanceRestrictions
    {
        /// <summary>
        /// Prevents units with biome restrictions from being deployed in that biome.
        /// </summary>
        [HarmonyPatch(typeof(LanceConfiguratorPanel), "OnConfirmClicked")]
        public static class LanceConfiguratorPanel_OnConfirmClicked
        {
            [HarmonyPrefix]
            [HarmonyPriority(Priority.First)]
            public static bool Prefix(ref bool __runOriginal, LanceConfiguratorPanel __instance)
            {
                if ((__instance?.sim) == null || __instance.activeContract == null)
                    return true;

                var blockedUnits = new HashSet<string>();
                string forbidTag = $"NoBiome_{__instance.activeContract.ContractBiome}";
                bool badBiome = false;

                var loadoutSlots = __instance.loadoutSlots;
                if (loadoutSlots != null)
                {
                    foreach (var slot in loadoutSlots)
                    {
                        if (slot?.SelectedMech?.MechDef is MechDef mechDef)
                        {
                            if (HasForbiddenBiome(mechDef, forbidTag, out string logMessage))
                            {
                                if (blockedUnits.Add(mechDef.Name))
                                {
                                    Main.Logger.LogDebug(logMessage);
                                }
                                badBiome = true;
                            }
                        }
                    }

                    if (badBiome)
                    {
                        Text title = new("__/DROP.BAD_BIOME.TITLE/__", string.Join(", ", blockedUnits));
                        Text message = new("__/DROP.BAD_BIOME.MESSAGE/__", []);

                        var interruptQueue = __instance.sim.interruptQueue;
                        interruptQueue.QueuePauseNotification(
                            title.ToString(true),
                            message.ToString(true),
                            __instance.sim.GetCrewPortrait(SimGameCrew.Crew_Yang),
                            "notification_mechreadycomplete",
                            delegate { },
                            "Continue",
                            null,
                            null
                        );

                        __runOriginal = false;
                        return false;
                    }
                }

                return true;
            }

            private static bool HasForbiddenBiome(MechDef mechDef, string forbidTag, out string logMessage)
            {
                if (mechDef.MechTags.Contains(forbidTag))
                {
                    logMessage = $"[NoBiomeFix] {mechDef.Name} has forbidden tag: {forbidTag}, preventing deployment.";
                    return true;
                }

                foreach (var component in mechDef.Inventory)
                {
                    if (component?.Def?.ComponentTags?.Contains(forbidTag) == true)
                    {
                        logMessage = $"[NoBiomeFix] {mechDef.Name} has {component.Def.Description.Name} with forbidden tag: {forbidTag}, preventing deployment.";
                        return true;
                    }
                }

                logMessage = null;
                return false;
            }
        }

        /// <summary>
        /// Prevents vehicles from being deployed in Duel contracts.
        /// </summary>
        [HarmonyPatch(typeof(LanceConfiguratorPanel), "ValidateLance")]
        public static class LanceConfiguratorPanel_ValidateLance
        {
            [HarmonyPrefix]
            [HarmonyPriority(Priority.First)]
            public static void Prefix(ref bool __runOriginal, LanceConfiguratorPanel __instance, ref bool __result)
            {
                if (Main.Settings.Vehicle.AllowVehiclesInDuelContracts)
                    return;

                string contractID = __instance.activeContract?.Override?.ID ?? string.Empty;
                if (contractID != string.Empty && contractID.IsDuelContract())
                {
                    bool foundVehicle = false;
                    var deployedUnits = new List<MechDef>();

                    var loadoutSlots = __instance.loadoutSlots;
                    if (loadoutSlots != null)
                    {
                        foreach (var slot in loadoutSlots)
                        {
                            var mechDef = slot?.SelectedMech?.MechDef;
                            if (mechDef?.IsVehicle() == true)
                            {
                                deployedUnits.Add(mechDef);
                                foundVehicle = true;
                            }
                        }
                    }

                    if (foundVehicle)
                    {
                        __instance.lanceValid = false;
                        Text lanceErrorText = new("Vehicles are not allowed in Duel contracts.");
                        var headerWidget = __instance.headerWidget;
                        headerWidget?.RefreshLanceInfo(__instance.lanceValid, lanceErrorText, deployedUnits, deployedUnits.Count, __instance.maxUnits);
                        __result = __instance.lanceValid;
                        __runOriginal = false;
                    }
                }
            }
        }

        private static bool IsDuelContract(this string contractID) =>
            DuelContractIDs.Any(id => contractID.StartsWith(id, StringComparison.Ordinal));

        private static readonly string[] DuelContractIDs =
        [
            "SoloDuel",
            "DuoDuel",
            "BattleRoyale"
        ];
    }
}