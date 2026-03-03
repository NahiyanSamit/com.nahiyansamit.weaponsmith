using System.Collections.Generic;
using UnityEngine;
using Weaponsmith.Core.Models;

namespace Weaponsmith.Core.ScriptableObjects
{
    [CreateAssetMenu(fileName = "PenaltyHeat", menuName = "Weaponsmith/Data/Penalties/Heat", order = 20)]
    public class PenaltyHeatSO : ScriptableObject
    {
        [SerializeField] private string description;
        [SerializeField] private List<PenaltyHeatThresholdEntry> thresholds = new List<PenaltyHeatThresholdEntry>();

        public PenaltyHeatData GetData()
        {
            return new PenaltyHeatData
            {
                Description = description,
                Thresholds = thresholds.ConvertAll(t => new PenaltyHeatThreshold
                {
                    MaxPercent = t.maxPercent,
                    Durability = t.durability,
                    Stability = t.stability
                })
            };
        }

        [System.Serializable]
        public class PenaltyHeatThresholdEntry
        {
            public double maxPercent;
            public double durability;
            public double stability;
        }
    }
}
