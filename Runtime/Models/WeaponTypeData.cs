using System.Collections.Generic;

namespace Weaponsmith.Core.Models
{
    public class CombatStyleThreshold
    {
        public string Id { get; set; }
        public double? MinDamage { get; set; }
        public double? MaxDamage { get; set; }
        public double? MinAttackSpeed { get; set; }
        public double? MaxAttackSpeed { get; set; }
        public double? MinStaminaCost { get; set; }
        public double? MaxStaminaCost { get; set; }
    }

    public class SpecialTraitThreshold
    {
        public string Id { get; set; }
        public double? MinManaAffinity { get; set; }
        public double? MinPenetration { get; set; }
    }

    public class AlignmentThreshold
    {
        public string Id { get; set; }
        public double? MinDamageOrPenetration { get; set; }
        public double? MaxStability { get; set; }
        public double? MinStability { get; set; }
    }

    public class WeaponTypeData
    {
        public string Description { get; set; }
        public List<CombatStyleThreshold> CombatStyles { get; set; }
        public List<SpecialTraitThreshold> SpecialTraits { get; set; }
        public List<AlignmentThreshold> Alignments { get; set; }
    }

    public class DeterminedWeaponType
    {
        public string CombatStyle { get; set; }
        public List<string> SpecialTraits { get; set; } = new List<string>();
        public string Alignment { get; set; }
    }
}
