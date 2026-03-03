namespace Weaponsmith.Core.Enum
{
    /// <summary>
    /// Represents the crafting processes available during weapon creation.
    /// Processes are applied in sequence during the crafting workflow.
    /// </summary>
    public enum CraftProcess
    {
        /// <summary>
        /// Heating (Functional) - Sets the initial temperature. The "start" step.
        /// Parameter: temperatureOffset
        /// </summary>
        Heating,

        /// <summary>
        /// Shaping (Functional) - Primary skill-based shaping step.
        /// Parameter: shapingAccuracy
        /// Affects: damage, penetration, stagger
        /// </summary>
        Shaping,

        /// <summary>
        /// Quenching (Functional) - Risk/reward step with high penalty potential.
        /// Parameter: timingAccuracy
        /// Affects: durability, stability, damage
        /// </summary>
        Quenching,

        /// <summary>
        /// Tempering (Functional) - Balances the quench; essential for realism.
        /// Parameter: tempControl
        /// Affects: durability, stability
        /// </summary>
        Tempering,

        /// <summary>
        /// GripShaping (Control) - Work on the handle/grip.
        /// Parameter: ergonomicAccuracy
        /// Affects: attackSpeed, staminaCost, stability
        /// </summary>
        GripShaping,

        /// <summary>
        /// Treatment (Control) - Covers oiling, staining, and protection.
        /// Parameter: coverageQuality
        /// Affects: durability
        /// </summary>
        Treatment,

        /// <summary>
        /// FunctionalReinforcing - Adds stat buffs or structural upgrades to functional part.
        /// Parameter: structuralIntegrity
        /// Affects: durability, stability, blockPower
        /// </summary>
        FunctionalReinforcing,

        /// <summary>
        /// ControlReinforcing - Adds stat buffs or structural upgrades to control part.
        /// Parameter: structuralIntegrity
        /// Affects: durability, stability, blockPower
        /// </summary>
        ControlReinforcing,

        /// <summary>
        /// Assembly (Both) - Mandatory merge step combining functional and control parts.
        /// Parameter: fitPrecision
        /// </summary>
        Assembly,

        /// <summary>
        /// Sharpening - Final quality check before use.
        /// Parameter: edgePrecision
        /// Affects: damage, penetration, critChance
        /// </summary>
        Sharpening
    }
}
