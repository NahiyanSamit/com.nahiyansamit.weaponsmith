using System.Collections.Generic;
using UnityEngine;
using Weaponsmith.Core.Models;

namespace Weaponsmith.Core.ScriptableObjects
{
    [CreateAssetMenu(fileName = "WeaponTypes", menuName = "Weaponsmith/Data/Weapon Types", order = 12)]
    public class WeaponTypesSO : ScriptableObject
    {
        [SerializeField] private string description;
        [SerializeField] private List<CombatStyleEntry> combatStyles = new List<CombatStyleEntry>();
        [SerializeField] private List<SpecialTraitEntry> specialTraits = new List<SpecialTraitEntry>();
        [SerializeField] private List<AlignmentEntry> alignments = new List<AlignmentEntry>();

        public WeaponTypeData GetData()
        {
            return new WeaponTypeData
            {
                Description = description,
                CombatStyles = combatStyles.ConvertAll(c => new CombatStyleThreshold
                {
                    Id = c.id,
                    MinDamage = c.hasMinDamage ? c.minDamage : (double?)null,
                    MaxDamage = c.hasMaxDamage ? c.maxDamage : (double?)null,
                    MinAttackSpeed = c.hasMinAttackSpeed ? c.minAttackSpeed : (double?)null,
                    MaxAttackSpeed = c.hasMaxAttackSpeed ? c.maxAttackSpeed : (double?)null,
                    MinStaminaCost = c.hasMinStaminaCost ? c.minStaminaCost : (double?)null,
                    MaxStaminaCost = c.hasMaxStaminaCost ? c.maxStaminaCost : (double?)null
                }),
                SpecialTraits = specialTraits.ConvertAll(s => new SpecialTraitThreshold
                {
                    Id = s.id,
                    MinManaAffinity = s.hasMinManaAffinity ? s.minManaAffinity : (double?)null,
                    MinPenetration = s.hasMinPenetration ? s.minPenetration : (double?)null
                }),
                Alignments = alignments.ConvertAll(a => new AlignmentThreshold
                {
                    Id = a.id,
                    MinDamageOrPenetration = a.hasMinDamageOrPenetration ? a.minDamageOrPenetration : (double?)null,
                    MaxStability = a.hasMaxStability ? a.maxStability : (double?)null,
                    MinStability = a.hasMinStability ? a.minStability : (double?)null
                })
            };
        }

        [System.Serializable]
        public class CombatStyleEntry
        {
            public string id;
            public bool hasMinDamage;
            public double minDamage;
            public bool hasMaxDamage;
            public double maxDamage;
            public bool hasMinAttackSpeed;
            public double minAttackSpeed;
            public bool hasMaxAttackSpeed;
            public double maxAttackSpeed;
            public bool hasMinStaminaCost;
            public double minStaminaCost;
            public bool hasMaxStaminaCost;
            public double maxStaminaCost;
        }

        [System.Serializable]
        public class SpecialTraitEntry
        {
            public string id;
            public bool hasMinManaAffinity;
            public double minManaAffinity;
            public bool hasMinPenetration;
            public double minPenetration;
        }

        [System.Serializable]
        public class AlignmentEntry
        {
            public string id;
            public bool hasMinDamageOrPenetration;
            public double minDamageOrPenetration;
            public bool hasMaxStability;
            public double maxStability;
            public bool hasMinStability;
            public double minStability;
        }
    }
}
