namespace BTX_ExpansionPack
{
    public class ModSettings
    {
        public ModDebugSettings Debug { get; set; } = new ModDebugSettings();
        public GameplaySettings Gameplay { get; set; } = new GameplaySettings();
        public PerformanceSettings Performance { get; set; } = new PerformanceSettings();
        public VehicleSettings Vehicle { get; set; } = new VehicleSettings();
        public UISettings UI { get; set; } = new UISettings();
    }
    public class ModDebugSettings
    {
        public bool AllDropShipUpgrades { get; set; } = false;
        public bool MechSizeLogging { get; set; } = false;
    }

    public class GameplaySettings
    {
        public bool UseCustomDHSEngineCooling { get; set; } = true;
        public double DHSEngineCoolingMultiplier { get; set; } = 1.5;
        public bool RemoveNonStandardAmmoBins { get; set; } = false;
        public bool EnableThroughArmorCritsForGaussWeapons { get; set; } = true;
    }

    public class PerformanceSettings
    {
        public bool PreDestroyBuildingsOnUrbanMaps { get; set; } = true;
        public bool DisableCACDebugLogging { get; set; } = true;
    }

    public class VehicleSettings
    {
        public bool EnablePartialVehicleRefits { get; set; } = true;
        public bool AllowVehiclesInDuelContracts { get; set; } = false;
    }

    public class UISettings
    {
        public BattleSettings Battle { get; set; } = new BattleSettings();
        public IntelSettings ContractIntel { get; set; } = new IntelSettings();
        public MechTooltipSettings MechTooltips { get; set; } = new MechTooltipSettings();
    }

    public class BattleSettings
    {
        public bool ShortenVehicleNames { get; set; } = true;
        public bool ShowStandardVehicleTag { get; set; } = true;
        public bool ShortenSpecialAmmoNames { get; set; } = true;
    }

    public class IntelSettings
    {
        public bool ShowTargetFaction { get; set; } = true;
        public bool ShowComStarVariant { get; set; } = true;
    }

    public class MechTooltipSettings
    {
        public bool UsePastelColors { get; set; } = true;
    }
}