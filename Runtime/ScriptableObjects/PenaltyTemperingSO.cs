using System.Collections.Generic;
using UnityEngine;
using Weaponsmith.Core.Models;

namespace Weaponsmith.Core.ScriptableObjects
{
    [CreateAssetMenu(fileName = "PenaltyTempering", menuName = "Weaponsmith/Data/Penalties/Tempering", order = 23)]
    public class PenaltyTemperingSO : ScriptableObject
    {
        [SerializeField] private string description;
        [SerializeField] private string parameter;
        [SerializeField] private List<PenaltyTemperingThresholdEntry> thresholds = new List<PenaltyTemperingThresholdEntry>();

        public PenaltyTemperingData GetData()
        {
            return new PenaltyTemperingData
            {
                Description = description,
                Parameter = parameter,
                Thresholds = thresholds.ConvertAll(t => new PenaltyTemperingThreshold
                {
                    MinControl = t.minControl,
                    Durability = t.durability,
                    Stability = t.stability
                })
            };
        }

        [System.Serializable]
        public class PenaltyTemperingThresholdEntry
        {
            public double minControl;
            public double durability;
            public double stability;
        }
    }
}
