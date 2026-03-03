using System.Collections.Generic;
using UnityEngine;
using Weaponsmith.Core.Models;

namespace Weaponsmith.Core.ScriptableObjects
{
    [CreateAssetMenu(fileName = "PenaltyGripShaping", menuName = "Weaponsmith/Data/Penalties/Grip Shaping", order = 24)]
    public class PenaltyGripShapingSO : ScriptableObject
    {
        [SerializeField] private string description;
        [SerializeField] private string parameter;
        [SerializeField] private List<PenaltyGripShapingThresholdEntry> thresholds = new List<PenaltyGripShapingThresholdEntry>();

        public PenaltyGripShapingData GetData()
        {
            return new PenaltyGripShapingData
            {
                Description = description,
                Parameter = parameter,
                Thresholds = thresholds.ConvertAll(t => new PenaltyGripShapingThreshold
                {
                    MinAccuracy = t.minAccuracy,
                    AttackSpeed = t.attackSpeed,
                    StaminaCost = t.staminaCost,
                    Stability = t.stability
                })
            };
        }

        [System.Serializable]
        public class PenaltyGripShapingThresholdEntry
        {
            public double minAccuracy;
            public double attackSpeed;
            public double staminaCost;
            public double stability;
        }
    }
}
