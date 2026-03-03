using System.Collections.Generic;
using UnityEngine;
using Weaponsmith.Core.Models;

namespace Weaponsmith.Core.ScriptableObjects
{
    [CreateAssetMenu(fileName = "QuenchingLiquids", menuName = "Weaponsmith/Data/Quenching Liquids", order = 17)]
    public class QuenchingLiquidsSO : ScriptableObject
    {
        [SerializeField] private List<QuenchingLiquidEntry> liquids = new List<QuenchingLiquidEntry>();

        public QuenchingLiquidsData GetData()
        {
            var data = new QuenchingLiquidsData
            {
                Liquids = new List<QuenchingLiquid>()
            };

            foreach (var entry in liquids)
            {
                data.Liquids.Add(new QuenchingLiquid
                {
                    Id = entry.id,
                    SmithLevelRequired = entry.smithLevelRequired,
                    CompatibleCategories = new List<string>(entry.compatibleCategories),
                    IncompatibleCategories = new List<string>(entry.incompatibleCategories),
                    StatModifiers = new Dictionary<string, double>(entry.statModifiers.GetDictionary()),
                    IncompatibleStatModifiers = new Dictionary<string, double>(entry.incompatibleStatModifiers.GetDictionary())
                });
            }

            return data;
        }

        [System.Serializable]
        public class QuenchingLiquidEntry
        {
            public string id;
            public int smithLevelRequired;
            public List<string> compatibleCategories = new List<string>();
            public List<string> incompatibleCategories = new List<string>();
            public StatModifierEntry statModifiers = new StatModifierEntry();
            public StatModifierEntry incompatibleStatModifiers = new StatModifierEntry();
        }

        [System.Serializable]
        public class StatModifierEntry
        {
            public List<StatModifierPair> modifiers = new List<StatModifierPair>();

            public Dictionary<string, double> GetDictionary()
            {
                var dict = new Dictionary<string, double>();
                foreach (var pair in modifiers)
                {
                    dict[pair.statName] = pair.value;
                }
                return dict;
            }
        }

        [System.Serializable]
        public class StatModifierPair
        {
            public string statName;
            public double value;
        }
    }
}
