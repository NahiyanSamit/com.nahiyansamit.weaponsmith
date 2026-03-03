namespace Weaponsmith.Core.Models
{
    public class BlendWeight
    {
        public double Functional { get; set; }
        public double Control { get; set; }
    }

    public class BlendWeightsData
    {
        public string Description { get; set; }
        public BlendWeight Default { get; set; }
        public BlendWeight Damage { get; set; }
        public BlendWeight Penetration { get; set; }
        public BlendWeight AttackSpeed { get; set; }
        public BlendWeight StaminaCost { get; set; }
        public BlendWeight Reach { get; set; }
        public BlendWeight Stagger { get; set; }
        public BlendWeight CritChance { get; set; }
        public BlendWeight CritMultiplier { get; set; }
        public BlendWeight Durability { get; set; }
        public BlendWeight Stability { get; set; }
        public BlendWeight BlockPower { get; set; }
        public BlendWeight ManaAffinity { get; set; }
    }
}
