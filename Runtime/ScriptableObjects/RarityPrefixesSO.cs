using System.Collections.Generic;
using UnityEngine;
using Weaponsmith.Core.Models;

namespace Weaponsmith.Core.ScriptableObjects
{
    [CreateAssetMenu(fileName = "RarityPrefixes", menuName = "Weaponsmith/Data/Rarity Prefixes", order = 16)]
    public class RarityPrefixesSO : ScriptableObject
    {
        [SerializeField] private string description;
        [SerializeField] private List<RarityPrefixEntry> prefixes = new List<RarityPrefixEntry>();

        public RarityPrefixesData GetData()
        {
            var data = new RarityPrefixesData
            {
                Description = description,
                Prefixes = new Dictionary<string, List<string>>()
            };

            foreach (var entry in prefixes)
            {
                data.Prefixes[entry.rarityName] = new List<string>(entry.prefixList);
            }

            return data;
        }

        [System.Serializable]
        public class RarityPrefixEntry
        {
            public string rarityName;
            public List<string> prefixList = new List<string>();
        }
    }
}
