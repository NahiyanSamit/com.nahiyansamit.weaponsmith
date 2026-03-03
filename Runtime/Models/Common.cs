namespace Weaponsmith.Core.Models
{
    /// <summary>
    /// Represents weapon statistics. Used across materials, weapons, types, and penalties.
    /// </summary>
    public class Stats
    {
        public double Damage { get; set; }
        public double Penetration { get; set; }
        public double AttackSpeed { get; set; }
        public double StaminaCost { get; set; }
        public double Reach { get; set; }
        public double Stagger { get; set; }
        public double CritChance { get; set; }
        public double CritMultiplier { get; set; }
        public double Durability { get; set; }
        public double Stability { get; set; }
        public double BlockPower { get; set; }
        public double ManaAffinity { get; set; }
    }

    /// <summary>
    /// Represents a special effect.
    /// </summary>
    public class Effect
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public double Value { get; set; }
        public string Type { get; set; }
    }
}
