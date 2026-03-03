using System.Collections.Generic;
using UnityEngine;
using Weaponsmith.Core.Models;

namespace Weaponsmith.Core.ScriptableObjects
{
    [CreateAssetMenu(fileName = "PenaltySharpening", menuName = "Weaponsmith/Data/Penalties/Sharpening", order = 27)]
    public class PenaltySharpeningSO : ScriptableObject
    {
        [SerializeField] private string description;
        [SerializeField] private string parameter;
        [SerializeField] private List<PenaltySharpeningThresholdEntry> thresholds = new List<PenaltySharpeningThresholdEntry>();

        public PenaltySharpeningData GetData()
        {
            return new PenaltySharpeningData
            {
                Description = description,
                Parameter = parameter,
                Thresholds = thresholds.ConvertAll(t => new PenaltySharpeningThreshold
                {
                    MinPrecision = t.minPrecision,
                    Damage = t.damage,
                    Penetration = t.penetration,
                    CritChance = t.critChance
                })
            };
        }

        [System.Serializable]
        public class PenaltySharpeningThresholdEntry
        {
            public double minPrecision;
            public double damage;
            public double penetration;
            public double critChance;
        }
    }
}
