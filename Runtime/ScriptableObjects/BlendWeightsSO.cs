using UnityEngine;
using Weaponsmith.Core.Models;

namespace Weaponsmith.Core.ScriptableObjects
{
    [CreateAssetMenu(fileName = "BlendWeights", menuName = "Weaponsmith/Data/Blend Weights", order = 13)]
    public class BlendWeightsSO : ScriptableObject
    {
        [SerializeField] private string description;
        [SerializeField] private BlendWeightEntry defaultWeight = new BlendWeightEntry();
        [SerializeField] private BlendWeightEntry damage = new BlendWeightEntry();
        [SerializeField] private BlendWeightEntry penetration = new BlendWeightEntry();
        [SerializeField] private BlendWeightEntry attackSpeed = new BlendWeightEntry();
        [SerializeField] private BlendWeightEntry staminaCost = new BlendWeightEntry();
        [SerializeField] private BlendWeightEntry reach = new BlendWeightEntry();
        [SerializeField] private BlendWeightEntry stagger = new BlendWeightEntry();
        [SerializeField] private BlendWeightEntry critChance = new BlendWeightEntry();
        [SerializeField] private BlendWeightEntry critMultiplier = new BlendWeightEntry();
        [SerializeField] private BlendWeightEntry durability = new BlendWeightEntry();
        [SerializeField] private BlendWeightEntry stability = new BlendWeightEntry();
        [SerializeField] private BlendWeightEntry blockPower = new BlendWeightEntry();
        [SerializeField] private BlendWeightEntry manaAffinity = new BlendWeightEntry();

        public BlendWeightsData GetData()
        {
            return new BlendWeightsData
            {
                Description = description,
                Default = defaultWeight.GetBlendWeight(),
                Damage = damage.GetBlendWeight(),
                Penetration = penetration.GetBlendWeight(),
                AttackSpeed = attackSpeed.GetBlendWeight(),
                StaminaCost = staminaCost.GetBlendWeight(),
                Reach = reach.GetBlendWeight(),
                Stagger = stagger.GetBlendWeight(),
                CritChance = critChance.GetBlendWeight(),
                CritMultiplier = critMultiplier.GetBlendWeight(),
                Durability = durability.GetBlendWeight(),
                Stability = stability.GetBlendWeight(),
                BlockPower = blockPower.GetBlendWeight(),
                ManaAffinity = manaAffinity.GetBlendWeight()
            };
        }

        [System.Serializable]
        public class BlendWeightEntry
        {
            public double functional = 0.5;
            public double control = 0.5;

            public BlendWeight GetBlendWeight()
            {
                return new BlendWeight
                {
                    Functional = functional,
                    Control = control
                };
            }
        }
    }
}
