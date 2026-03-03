using UnityEngine;
using Weaponsmith.Core.Models;

namespace Weaponsmith.Core.ScriptableObjects
{
    [CreateAssetMenu(fileName = "SmithLevelBonus", menuName = "Weaponsmith/Data/Smith Level Bonus", order = 15)]
    public class SmithLevelBonusSO : ScriptableObject
    {
        [SerializeField] private string description;
        [SerializeField] private double bonusPerLevel = 0.01;

        public SmithLevelBonusData GetData()
        {
            return new SmithLevelBonusData
            {
                Description = description,
                BonusPerLevel = bonusPerLevel
            };
        }
    }
}
