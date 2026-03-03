using UnityEngine;
using Weaponsmith.Core.ScriptableObjects;

namespace Weaponsmith.Core
{
    /// <summary>
    /// Unity ScriptableObject configuration asset for Weaponsmith.
    /// Assign all data ScriptableObjects in the Inspector,
    /// then call CreateForgesmith(level) to get a ready-to-use Forgesmith.
    ///
    /// Create via: Assets > Create > Weaponsmith > Config
    /// </summary>
    [CreateAssetMenu(fileName = "WeaponsmithConfig", menuName = "Weaponsmith/Config", order = 0)]
    public sealed class WeaponsmithConfig : ScriptableObject
    {
        [Header("Core Data")]
        public MaterialsSO materials;
        public WeaponsSO weapons;
        public WeaponTypesSO weaponTypes;
        public BlendWeightsSO blendWeights;
        public RaritiesSO rarities;
        public SmithLevelBonusSO smithLevelBonus;

        [Header("Penalty Data")]
        public PenaltyHeatSO penaltyHeat;
        public PenaltyShapingSO penaltyShaping;
        public PenaltyQuenchingSO penaltyQuenching;
        public PenaltyTemperingSO penaltyTempering;
        public PenaltyGripShapingSO penaltyGripShaping;
        public PenaltyTreatmentSO penaltyTreatment;
        public PenaltyReinforcingSO penaltyReinforcing;
        public PenaltySharpeningSO penaltySharpening;

        [Header("Rarity & Quenching")]
        public RarityPrefixesSO rarityPrefixes;
        public QuenchingLiquidsSO quenchingLiquids;
        public QuenchingAdditivesSO quenchingAdditives;

        /// <summary>
        /// Creates and returns a fully initialized Forgesmith using the ScriptableObjects
        /// assigned in this config. Returns null and logs an error if any data is missing.
        /// </summary>
        public Forgesmith CreateForgesmith(int level)
        {
            // Validate all required ScriptableObjects are assigned
            if (materials == null || weapons == null || weaponTypes == null || blendWeights == null ||
                rarities == null || smithLevelBonus == null || penaltyHeat == null || penaltyShaping == null ||
                penaltyQuenching == null || penaltyTempering == null || penaltyGripShaping == null ||
                penaltyTreatment == null || penaltyReinforcing == null || penaltySharpening == null ||
                rarityPrefixes == null || quenchingLiquids == null || quenchingAdditives == null)
            {
                Debug.LogError("[WeaponsmithConfig] One or more data ScriptableObjects are not assigned!");
                return null;
            }

            // Initialize DataManager with ScriptableObject data
            if (!DataManager.InitializeFromScriptableObjects(
                materials.GetData(),
                weapons.GetData(),
                weaponTypes.GetData(),
                blendWeights.GetData(),
                rarities.GetData(),
                smithLevelBonus.GetData(),
                penaltyHeat.GetData(),
                penaltyShaping.GetData(),
                penaltyQuenching.GetData(),
                penaltyTempering.GetData(),
                penaltyGripShaping.GetData(),
                penaltyTreatment.GetData(),
                penaltyReinforcing.GetData(),
                penaltySharpening.GetData(),
                rarityPrefixes.GetData(),
                quenchingLiquids.GetData(),
                quenchingAdditives.GetData(),
                out string error))
            {
                Debug.LogError($"[WeaponsmithConfig] Initialization failed: {error}");
                return null;
            }

            return new Forgesmith(level);
        }

        /// <summary>
        /// Clears cached data so the next CreateForgesmith call re-loads from ScriptableObjects.
        /// Call this if you hot-swap the config asset at runtime.
        /// </summary>
        public void InvalidateCache()
        {
            DataManager.Reset();
        }
    }
}
