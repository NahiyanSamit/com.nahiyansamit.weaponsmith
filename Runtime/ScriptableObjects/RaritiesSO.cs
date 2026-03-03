using System.Collections.Generic;
using UnityEngine;
using Weaponsmith.Core.Models;

namespace Weaponsmith.Core.ScriptableObjects
{
    [CreateAssetMenu(fileName = "Rarities", menuName = "Weaponsmith/Data/Rarities", order = 14)]
    public class RaritiesSO : ScriptableObject
    {
        [SerializeField] private List<RarityEntry> rarities = new List<RarityEntry>();

        public List<Rarity> GetData()
        {
            return rarities.ConvertAll(r => new Rarity
            {
                Step = r.step,
                Name = r.name,
                Threshold = r.threshold,
                Tier = r.tier
            });
        }

        [System.Serializable]
        public class RarityEntry
        {
            public int step;
            public string name;
            public double threshold;
            public int tier;
        }
    }
}
