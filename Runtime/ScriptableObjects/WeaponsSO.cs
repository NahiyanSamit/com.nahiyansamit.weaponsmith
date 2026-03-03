using System.Collections.Generic;
using UnityEngine;
using Weaponsmith.Core.Models;

namespace Weaponsmith.Core.ScriptableObjects
{
    [CreateAssetMenu(fileName = "Weapons", menuName = "Weaponsmith/Data/Weapons", order = 11)]
    public class WeaponsSO : ScriptableObject
    {
        [SerializeField] private List<WeaponCategoryEntry> categories = new List<WeaponCategoryEntry>();
        [SerializeField] private List<WeaponEntry> weapons = new List<WeaponEntry>();

        public WeaponsData GetData()
        {
            var data = new WeaponsData
            {
                Categories = new List<WeaponCategory>(),
                Weapons = new List<Weapon>()
            };

            foreach (var cat in categories)
            {
                data.Categories.Add(new WeaponCategory
                {
                    Id = cat.id,
                    Description = cat.description
                });
            }

            foreach (var weapon in weapons)
            {
                data.Weapons.Add(new Weapon
                {
                    Id = weapon.id,
                    Category = weapon.category,
                    Class = weapon.weaponClass,
                    SmithLevelRequired = weapon.smithLevelRequired,
                    FunctionalPartName = weapon.functionalPartName,
                    ControlPartName = weapon.controlPartName,
                    FunctionalMaterials = new List<string>(weapon.functionalMaterials),
                    ControlMaterials = new List<string>(weapon.controlMaterials),
                    StatMultipliers = weapon.statMultipliers.GetStats(),
                    Effects = weapon.effects.ConvertAll(e => e.GetEffect())
                });
            }

            return data;
        }

        [System.Serializable]
        public class WeaponCategoryEntry
        {
            public string id;
            public string description;
        }

        [System.Serializable]
        public class WeaponEntry
        {
            public string id;
            public string category;
            public string weaponClass;
            public int smithLevelRequired;
            public string functionalPartName;
            public string controlPartName;
            public List<string> functionalMaterials = new List<string>();
            public List<string> controlMaterials = new List<string>();
            public MaterialsSO.StatsEntry statMultipliers = new MaterialsSO.StatsEntry();
            public List<MaterialsSO.EffectEntry> effects = new List<MaterialsSO.EffectEntry>();
        }
    }
}
