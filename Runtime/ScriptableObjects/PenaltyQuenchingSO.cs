using System.Collections.Generic;
using UnityEngine;
using Weaponsmith.Core.Models;

namespace Weaponsmith.Core.ScriptableObjects
{
    [CreateAssetMenu(fileName = "PenaltyQuenching", menuName = "Weaponsmith/Data/Penalties/Quenching", order = 22)]
    public class PenaltyQuenchingSO : ScriptableObject
    {
        [SerializeField] private string description;
        [SerializeField] private string parameter;
        [SerializeField] private List<PenaltyQuenchingThresholdEntry> thresholds = new List<PenaltyQuenchingThresholdEntry>();

        public PenaltyQuenchingData GetData()
        {
            return new PenaltyQuenchingData
            {
                Description = description,
                Parameter = parameter,
                Thresholds = thresholds.ConvertAll(t => new PenaltyQuenchingThreshold
                {
                    MinAccuracy = t.minAccuracy,
                    Durability = t.durability,
                    Stability = t.stability,
                    Damage = t.damage
                })
            };
        }

        [System.Serializable]
        public class PenaltyQuenchingThresholdEntry
        {
            public double minAccuracy;
            public double durability;
            public double stability;
            public double damage;
        }
    }
}
