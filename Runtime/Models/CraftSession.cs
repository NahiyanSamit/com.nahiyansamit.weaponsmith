using System.Collections.Generic;
using Weaponsmith.Core.Enum;

namespace Weaponsmith.Core.Models
{
    /// <summary>
    /// Represents an active crafting session tracking all state and progress.
    /// </summary>
    public class CraftSession
    {
        public string WeaponId { get; set; }
        public int SmithLevel { get; set; }
        public Weapon Weapon { get; set; }

        // Upgrade tracking
        public bool IsUpgrade { get; set; }
        public PartType? UpgradePartType { get; set; }

        // Selected materials and types
        public Material FunctionalMaterial { get; set; }
        public Material ControlMaterial { get; set; }

        // Part stats (calculated incrementally during crafting)
        public Stats FunctionalPartStats { get; set; }
        public Stats ControlPartStats { get; set; }

        // Effects collected during crafting (from additives, etc.)
        public List<Effect> CraftingEffects { get; set; } = new List<Effect>();

        // Process state
        public int CurrentTemperature { get; set; }
        public QuenchingLiquid QuenchingLiquid { get; set; }
        public QuenchingAdditive QuenchingAdditive { get; set; }
        public Dictionary<CraftProcess, ProcessResult> ProcessResults { get; set; } = new Dictionary<CraftProcess, ProcessResult>();

        // Stored penalties
        public PenaltyHeatThreshold HeatPenalty { get; set; }
        public PenaltyShapingThreshold ShapingPenalty { get; set; }
        public PenaltyQuenchingThreshold QuenchingPenalty { get; set; }
        public PenaltyTemperingThreshold TemperingPenalty { get; set; }
        public PenaltyGripShapingThreshold GripShapingPenalty { get; set; }
        public PenaltyTreatmentThreshold TreatmentPenalty { get; set; }
        public PenaltyReinforcingThreshold FunctionalReinforcingPenalty { get; set; }
        public PenaltyReinforcingThreshold ControlReinforcingPenalty { get; set; }
        public PenaltySharpeningThreshold SharpeningPenalty { get; set; }
    }

    /// <summary>
    /// Represents the result of a single crafting process step.
    /// </summary>
    public class ProcessResult
    {
        public bool Success { get; set; }
        public double? Accuracy { get; set; }
        public int? Temperature { get; set; }
        public double? PercentDeviation { get; set; }
    }

    /// <summary>
    /// Represents the final result of a completed craft.
    /// </summary>
    public class CraftResult
    {
        public string Name { get; set; }
        public string WeaponId { get; set; }
        public string WeaponCategory { get; set; }
        public string WeaponClass { get; set; }
        public string FunctionalPartName { get; set; }
        public string ControlPartName { get; set; }
        public Stats WeaponStatMultipliers { get; set; }
        public Material FunctionalMaterial { get; set; }
        public Material ControlMaterial { get; set; }
        public DeterminedWeaponType WeaponType { get; set; }
        public Stats FunctionalPartStats { get; set; }
        public Stats ControlPartStats { get; set; }
        public Stats FinalStats { get; set; }
        public double QualityScore { get; set; }
        public Rarity Rarity { get; set; }
        public int SmithLevel { get; set; }
        public List<Effect> Effects { get; set; }
        public Dictionary<CraftProcess, ProcessResult> ProcessResults { get; set; }
        public QuenchingLiquid QuenchingLiquid { get; set; }
        public QuenchingAdditive QuenchingAdditive { get; set; }
    }
}
