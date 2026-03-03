using System.Collections.Generic;
using UnityEngine;
using Weaponsmith.Core.Models;

namespace Weaponsmith.Core.ScriptableObjects
{
    [CreateAssetMenu(fileName = "Materials", menuName = "Weaponsmith/Data/Materials", order = 10)]
    public class MaterialsSO : ScriptableObject
    {
        [SerializeField] private List<MaterialEntry> materials = new List<MaterialEntry>();

        public MaterialsData GetData()
        {
            var data = new MaterialsData
            {
                Materials = new List<Models.Material>()
            };

            foreach (var entry in materials)
            {
                data.Materials.Add(new Models.Material
                {
                    Id = entry.id,
                    SmithLevelRequired = entry.smithLevelRequired,
                    IsFunctional = entry.isFunctional,
                    IsControl = entry.isControl,
                    IsBrittle = entry.isBrittle,
                    IsHoly = entry.isHoly,
                    MaterialCategory = entry.materialCategory,
                    IdealTemp = entry.idealTemp,
                    AllowedProcesses = new List<string>(entry.allowedProcesses),
                    MaxStats = entry.maxStats.GetStats(),
                    Effects = entry.effects.ConvertAll(e => e.GetEffect())
                });
            }

            return data;
        }

        [System.Serializable]
        public class MaterialEntry
        {
            public string id;
            public int smithLevelRequired;
            public bool isFunctional;
            public bool isControl;
            public bool isBrittle;
            public bool isHoly;
            public string materialCategory;
            public int idealTemp;
            public List<string> allowedProcesses = new List<string>();
            public StatsEntry maxStats = new StatsEntry();
            public List<EffectEntry> effects = new List<EffectEntry>();
        }

        [System.Serializable]
        public class StatsEntry
        {
            public double damage;
            public double penetration;
            public double attackSpeed;
            public double staminaCost;
            public double reach;
            public double stagger;
            public double critChance;
            public double critMultiplier;
            public double durability;
            public double stability;
            public double blockPower;
            public double manaAffinity;

            public Stats GetStats()
            {
                return new Stats
                {
                    Damage = damage,
                    Penetration = penetration,
                    AttackSpeed = attackSpeed,
                    StaminaCost = staminaCost,
                    Reach = reach,
                    Stagger = stagger,
                    CritChance = critChance,
                    CritMultiplier = critMultiplier,
                    Durability = durability,
                    Stability = stability,
                    BlockPower = blockPower,
                    ManaAffinity = manaAffinity
                };
            }
        }

        [System.Serializable]
        public class EffectEntry
        {
            public string name;
            public string description;
            public double value;
            public string type;

            public Effect GetEffect()
            {
                return new Effect
                {
                    Name = name,
                    Description = description,
                    Value = value,
                    Type = type
                };
            }
        }
    }
}
