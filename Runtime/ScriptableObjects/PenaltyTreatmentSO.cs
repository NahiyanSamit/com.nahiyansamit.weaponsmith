using System.Collections.Generic;
using UnityEngine;
using Weaponsmith.Core.Models;

namespace Weaponsmith.Core.ScriptableObjects
{
    [CreateAssetMenu(fileName = "PenaltyTreatment", menuName = "Weaponsmith/Data/Penalties/Treatment", order = 25)]
    public class PenaltyTreatmentSO : ScriptableObject
    {
        [SerializeField] private string description;
        [SerializeField] private string parameter;
        [SerializeField] private List<PenaltyTreatmentThresholdEntry> thresholds = new List<PenaltyTreatmentThresholdEntry>();

        public PenaltyTreatmentData GetData()
        {
            return new PenaltyTreatmentData
            {
                Description = description,
                Parameter = parameter,
                Thresholds = thresholds.ConvertAll(t => new PenaltyTreatmentThreshold
                {
                    MinQuality = t.minQuality,
                    Durability = t.durability
                })
            };
        }

        [System.Serializable]
        public class PenaltyTreatmentThresholdEntry
        {
            public double minQuality;
            public double durability;
        }
    }
}
