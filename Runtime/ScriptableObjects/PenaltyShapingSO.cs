using System.Collections.Generic;
using UnityEngine;
using Weaponsmith.Core.Models;

namespace Weaponsmith.Core.ScriptableObjects
{
    [CreateAssetMenu(fileName = "PenaltyShaping", menuName = "Weaponsmith/Data/Penalties/Shaping", order = 21)]
    public class PenaltyShapingSO : ScriptableObject
    {
        [SerializeField] private string description;
        [SerializeField] private string parameter;
        [SerializeField] private List<PenaltyShapingThresholdEntry> thresholds = new List<PenaltyShapingThresholdEntry>();

        public PenaltyShapingData GetData()
        {
            return new PenaltyShapingData
            {
                Description = description,
                Parameter = parameter,
                Thresholds = thresholds.ConvertAll(t => new PenaltyShapingThreshold
                {
                    MinAccuracy = t.minAccuracy,
                    Damage = t.damage,
                    Penetration = t.penetration,
                    Stagger = t.stagger
                })
            };
        }

        [System.Serializable]
        public class PenaltyShapingThresholdEntry
        {
            public double minAccuracy;
            public double damage;
            public double penetration;
            public double stagger;
        }
    }
}
