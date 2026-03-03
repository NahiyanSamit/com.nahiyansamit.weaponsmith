using System.Collections.Generic;

namespace Weaponsmith.Core.Models
{
    /// <summary>
    /// Represents a quenching liquid used in the quenching process.
    /// </summary>
    public class QuenchingLiquid
    {
        public string Id { get; set; }
        public int SmithLevelRequired { get; set; }
        public List<string> CompatibleCategories { get; set; }
        public List<string> IncompatibleCategories { get; set; }
        public Dictionary<string, double> StatModifiers { get; set; }
        public Dictionary<string, double> IncompatibleStatModifiers { get; set; }
    }

    /// <summary>
    /// Represents an additive that can be mixed with quenching liquids.
    /// </summary>
    public class QuenchingAdditive
    {
        public string Id { get; set; }
        public int SmithLevelRequired { get; set; }
        public Dictionary<string, double> StatModifiers { get; set; }
        public List<Effect> Effects { get; set; }
    }

    /// <summary>
    /// Container for quenching liquids data loaded from JSON.
    /// </summary>
    public class QuenchingLiquidsData
    {
        public List<QuenchingLiquid> Liquids { get; set; }
    }

    /// <summary>
    /// Container for quenching additives data loaded from JSON.
    /// </summary>
    public class QuenchingAdditivesData
    {
        public List<QuenchingAdditive> Additives { get; set; }
    }
}
