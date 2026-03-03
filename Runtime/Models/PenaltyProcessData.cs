using System.Collections.Generic;

namespace Weaponsmith.Core.Models
{

    // Heat
    public class PenaltyHeatData
    {
        public string Description { get; set; }
        public List<PenaltyHeatThreshold> Thresholds { get; set; }
    }

    public class PenaltyHeatThreshold
    {
        public double MaxPercent { get; set; }
        public double Durability { get; set; }
        public double Stability { get; set; }
        public double PenaltyMultiplier => System.Math.Min(Durability, Stability);
    }

    // Shaping
    public class PenaltyShapingData
    {
        public string Description { get; set; }
        public string Parameter { get; set; }
        public List<PenaltyShapingThreshold> Thresholds { get; set; }
    }

    public class PenaltyShapingThreshold
    {
        public double MinAccuracy { get; set; }
        public double Damage { get; set; }
        public double Penetration { get; set; }
        public double Stagger { get; set; }
        public double PenaltyMultiplier => System.Math.Min(System.Math.Min(Damage, Penetration), Stagger);
    }

    // Quenching
    public class PenaltyQuenchingData
    {
        public string Description { get; set; }
        public string Parameter { get; set; }
        public List<PenaltyQuenchingThreshold> Thresholds { get; set; }
    }

    public class PenaltyQuenchingThreshold
    {
        public double MinAccuracy { get; set; }
        public double Durability { get; set; }
        public double Stability { get; set; }
        public double Damage { get; set; }
        public double PenaltyMultiplier => System.Math.Min(System.Math.Min(Durability, Stability), Damage);
    }

    // Tempering
    public class PenaltyTemperingData
    {
        public string Description { get; set; }
        public string Parameter { get; set; }
        public List<PenaltyTemperingThreshold> Thresholds { get; set; }
    }

    public class PenaltyTemperingThreshold
    {
        public double MinControl { get; set; }
        public double Durability { get; set; }
        public double Stability { get; set; }
        public double PenaltyMultiplier => System.Math.Min(Durability, Stability);
    }

    // GripShaping
    public class PenaltyGripShapingData
    {
        public string Description { get; set; }
        public string Parameter { get; set; }
        public List<PenaltyGripShapingThreshold> Thresholds { get; set; }
    }

    public class PenaltyGripShapingThreshold
    {
        public double MinAccuracy { get; set; }
        public double AttackSpeed { get; set; }
        public double StaminaCost { get; set; }
        public double Stability { get; set; }
        public double PenaltyMultiplier => System.Math.Min(System.Math.Min(AttackSpeed, StaminaCost), Stability);
    }

    // Treatment
    public class PenaltyTreatmentData
    {
        public string Description { get; set; }
        public string Parameter { get; set; }
        public List<PenaltyTreatmentThreshold> Thresholds { get; set; }
    }

    public class PenaltyTreatmentThreshold
    {
        public double MinQuality { get; set; }
        public double Durability { get; set; }
        public double PenaltyMultiplier => Durability;
    }

    // Reinforcing
    public class PenaltyReinforcingData
    {
        public string Description { get; set; }
        public string Parameter { get; set; }
        public List<PenaltyReinforcingThreshold> Thresholds { get; set; }
    }

    public class PenaltyReinforcingThreshold
    {
        public double MinIntegrity { get; set; }
        public double Durability { get; set; }
        public double Stability { get; set; }
        public double BlockPower { get; set; }
        public double PenaltyMultiplier => System.Math.Min(System.Math.Min(Durability, Stability), BlockPower);
    }

    // Sharpening
    public class PenaltySharpeningData
    {
        public string Description { get; set; }
        public string Parameter { get; set; }
        public List<PenaltySharpeningThreshold> Thresholds { get; set; }
    }

    public class PenaltySharpeningThreshold
    {
        public double MinPrecision { get; set; }
        public double Damage { get; set; }
        public double Penetration { get; set; }
        public double CritChance { get; set; }
        public double PenaltyMultiplier => System.Math.Min(System.Math.Min(Damage, Penetration), CritChance);
    }
}
