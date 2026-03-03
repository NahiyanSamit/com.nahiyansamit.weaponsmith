using System.Collections.Generic;

namespace Weaponsmith.Core.Models
{
    public class Material
    {
        public string Id { get; set; }
        public int SmithLevelRequired { get; set; }
        public bool IsFunctional { get; set; }
        public bool IsControl { get; set; }
        public bool IsBrittle { get; set; }
        public bool IsHoly { get; set; }
        public string MaterialCategory { get; set; }
        public int IdealTemp { get; set; }
        public List<string> AllowedProcesses { get; set; }
        public Stats MaxStats { get; set; }
        public List<Effect> Effects { get; set; }
    }

    public class MaterialsData
    {
        public List<Material> Materials { get; set; }
    }
}
