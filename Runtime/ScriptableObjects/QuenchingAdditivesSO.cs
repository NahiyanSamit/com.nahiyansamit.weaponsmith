using System.Collections.Generic;
using UnityEngine;
using Weaponsmith.Core.Models;

namespace Weaponsmith.Core.ScriptableObjects
{
    [CreateAssetMenu(fileName = "QuenchingAdditives", menuName = "Weaponsmith/Data/Quenching Additives", order = 18)]
    public class QuenchingAdditivesSO : ScriptableObject
    {
        [SerializeField] private List<QuenchingAdditiveEntry> additives = new List<QuenchingAdditiveEntry>();

        public QuenchingAdditivesData GetData()
        {
            var data = new QuenchingAdditivesData
            {
                Additives = new List<QuenchingAdditive>()
            };

            foreach (var entry in additives)
            {
                data.Additives.Add(new QuenchingAdditive
                {
                    Id = entry.id,
                    SmithLevelRequired = entry.smithLevelRequired,
                    StatModifiers = new Dictionary<string, double>(entry.statModifiers.GetDictionary()),
                    Effects = entry.effects.ConvertAll(e => e.GetEffect())
                });
            }

            return data;
        }

        [System.Serializable]
        public class QuenchingAdditiveEntry
        {
            public string id;
            public int smithLevelRequired;
            public QuenchingLiquidsSO.StatModifierEntry statModifiers = new QuenchingLiquidsSO.StatModifierEntry();
            public List<MaterialsSO.EffectEntry> effects = new List<MaterialsSO.EffectEntry>();
        }
    }
}
