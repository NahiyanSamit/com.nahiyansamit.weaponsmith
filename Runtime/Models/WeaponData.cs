using System.Collections.Generic;

namespace Weaponsmith.Core.Models
{
    public class WeaponCategory
    {
        public string Id { get; set; }
        public string Description { get; set; }
    }

    public class Weapon
    {
        public string Id { get; set; }
        public string Category { get; set; }
        public string Class { get; set; }
        public int SmithLevelRequired { get; set; }
        public string FunctionalPartName { get; set; }
        public string ControlPartName { get; set; }
        public List<string> FunctionalMaterials { get; set; }
        public List<string> ControlMaterials { get; set; }
        public Stats StatMultipliers { get; set; }
        public List<Effect> Effects { get; set; }
    }

    public class WeaponsData
    {
        public List<WeaponCategory> Categories { get; set; }
        public List<Weapon> Weapons { get; set; }
    }
}
