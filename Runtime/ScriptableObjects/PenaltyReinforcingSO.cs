using System.Collections.Generic;
using UnityEngine;
using Weaponsmith.Core.Models;

namespace Weaponsmith.Core.ScriptableObjects
{
    [CreateAssetMenu(fileName = "PenaltyReinforcing", menuName = "Weaponsmith/Data/Penalties/Reinforcing", order = 26)]
    public class PenaltyReinforcingSO : ScriptableObject
    {
        [SerializeField] private string description;
        [SerializeField] private string parameter;
        [SerializeField] private List<PenaltyReinforcingThresholdEntry> thresholds = new List<PenaltyReinforcingThresholdEntry>();

        public PenaltyReinforcingData GetData()
        {
            return new PenaltyReinforcingData
            {
                Description = description,
                Parameter = parameter,
                Thresholds = thresholds.ConvertAll(t => new PenaltyReinforcingThreshold
                {
                    MinIntegrity = t.minIntegrity,
                    Durability = t.durability,
                    Stability = t.stability,
                    BlockPower = t.blockPower
                })
            };
        }

        [System.Serializable]
        public class PenaltyReinforcingThresholdEntry
        {
            public double minIntegrity;
            public double durability;
            public double stability;
            public double blockPower;
        }
    }
}
