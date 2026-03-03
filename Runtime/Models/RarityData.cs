using System.Collections.Generic;

namespace Weaponsmith.Core.Models
{
    public class Rarity
    {
        public int Step { get; set; }
        public string Name { get; set; }
        public double Threshold { get; set; }
        public int Tier { get; set; }
    }

    public class RarityPrefixesData
    {
        public string Description { get; set; }
        public Dictionary<string, List<string>> Prefixes { get; set; }
    }
}
