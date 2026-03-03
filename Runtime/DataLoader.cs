using System;
using System.Collections.Generic;
using System.IO;
using Unity.Plastic.Newtonsoft.Json;
using Weaponsmith.Core.Models;

namespace Weaponsmith.Core
{
    /// <summary>
    /// Internal data loader for JSON files. Not exposed to users.
    /// Called internally by Forgesmith.
    /// </summary>
    internal static class DataLoader
    {
        private static string _dataPath;
        private static readonly JsonSerializerSettings _options = new JsonSerializerSettings
        {
            MissingMemberHandling = MissingMemberHandling.Ignore
        };

        internal static void SetDataPath(string dataPath)
        {
            _dataPath = dataPath;
        }

        internal static bool LoadAllData(
            out MaterialsData materials,
            out WeaponsData weapons,
            out WeaponTypeData weaponTypes,
            out BlendWeightsData blendWeights,
            out List<Rarity> rarities,
            out SmithLevelBonusData smithLevelBonus,
            out PenaltyHeatData penaltyHeat,
            out PenaltyShapingData penaltyShaping,
            out PenaltyQuenchingData penaltyQuenching,
            out PenaltyTemperingData penaltyTempering,
            out PenaltyGripShapingData penaltyGripShaping,
            out PenaltyTreatmentData penaltyTreatment,
            out PenaltyReinforcingData penaltyReinforcing,
            out PenaltySharpeningData penaltySharpening,
            out RarityPrefixesData rarityPrefixes,
            out QuenchingLiquidsData quenchingLiquids,
            out QuenchingAdditivesData quenchingAdditives,
            out string error)
        {
            materials = null;
            weapons = null;
            weaponTypes = null;
            blendWeights = null;
            rarities = null;
            smithLevelBonus = null;
            penaltyHeat = null;
            penaltyShaping = null;
            penaltyQuenching = null;
            penaltyTempering = null;
            penaltyGripShaping = null;
            penaltyTreatment = null;
            penaltyReinforcing = null;
            penaltySharpening = null;
            rarityPrefixes = null;
            quenchingLiquids = null;
            quenchingAdditives = null;
            error = string.Empty;

            materials = Load<MaterialsData>("materials.json", out error);
            if (materials == null) return false;

            weapons = Load<WeaponsData>("weapons.json", out error);
            if (weapons == null) return false;

            weaponTypes = Load<WeaponTypeData>("weapon_types.json", out error);
            if (weaponTypes == null) return false;

            blendWeights = Load<BlendWeightsData>("blend_weights.json", out error);
            if (blendWeights == null) return false;

            rarities = Load<List<Rarity>>("rarities.json", out error);
            if (rarities == null) return false;

            smithLevelBonus = Load<SmithLevelBonusData>("smith_level_bonus.json", out error);
            if (smithLevelBonus == null) return false;

            penaltyHeat = Load<PenaltyHeatData>("penalty_heat.json", out error);
            if (penaltyHeat == null) return false;

            penaltyShaping = Load<PenaltyShapingData>("penalty_shaping.json", out error);
            if (penaltyShaping == null) return false;

            penaltyQuenching = Load<PenaltyQuenchingData>("penalty_quenching.json", out error);
            if (penaltyQuenching == null) return false;

            penaltyTempering = Load<PenaltyTemperingData>("penalty_tempering.json", out error);
            if (penaltyTempering == null) return false;

            penaltyGripShaping = Load<PenaltyGripShapingData>("penalty_gripshaping.json", out error);
            if (penaltyGripShaping == null) return false;

            penaltyTreatment = Load<PenaltyTreatmentData>("penalty_treatment.json", out error);
            if (penaltyTreatment == null) return false;

            penaltyReinforcing = Load<PenaltyReinforcingData>("penalty_reinforcing.json", out error);
            if (penaltyReinforcing == null) return false;

            penaltySharpening = Load<PenaltySharpeningData>("penalty_sharpening.json", out error);
            if (penaltySharpening == null) return false;

            rarityPrefixes = Load<RarityPrefixesData>("rarity_prefixes.json", out error);
            if (rarityPrefixes == null) return false;

            quenchingLiquids = Load<QuenchingLiquidsData>("quenching_liquids.json", out error);
            if (quenchingLiquids == null) return false;

            quenchingAdditives = Load<QuenchingAdditivesData>("quenching_additives.json", out error);
            if (quenchingAdditives == null) return false;

            return true;
        }

        private static T Load<T>(string filename, out string error) where T : class
        {
            error = string.Empty;
            string filePath = Path.Combine(_dataPath, filename);

            if (!File.Exists(filePath))
            {
                error = $"Data file not found: {filePath}";
                return null;
            }

            string json = File.ReadAllText(filePath);
            T result = JsonConvert.DeserializeObject<T>(json, _options);

            if (result == null)
            {
                error = $"Failed to deserialize: {filePath}";
                return null;
            }

            return result;
        }

        // ── String-based loading (Unity TextAsset / in-memory JSON) ──────────

        internal static bool LoadAllDataFromStrings(
            System.Collections.Generic.IReadOnlyDictionary<string, string> jsonByFile,
            out MaterialsData materials,
            out WeaponsData weapons,
            out WeaponTypeData weaponTypes,
            out BlendWeightsData blendWeights,
            out List<Rarity> rarities,
            out SmithLevelBonusData smithLevelBonus,
            out PenaltyHeatData penaltyHeat,
            out PenaltyShapingData penaltyShaping,
            out PenaltyQuenchingData penaltyQuenching,
            out PenaltyTemperingData penaltyTempering,
            out PenaltyGripShapingData penaltyGripShaping,
            out PenaltyTreatmentData penaltyTreatment,
            out PenaltyReinforcingData penaltyReinforcing,
            out PenaltySharpeningData penaltySharpening,
            out RarityPrefixesData rarityPrefixes,
            out QuenchingLiquidsData quenchingLiquids,
            out QuenchingAdditivesData quenchingAdditives,
            out string error)
        {
            materials = null; weapons = null; weaponTypes = null; blendWeights = null;
            rarities = null; smithLevelBonus = null; penaltyHeat = null;
            penaltyShaping = null; penaltyQuenching = null; penaltyTempering = null;
            penaltyGripShaping = null; penaltyTreatment = null; penaltyReinforcing = null;
            penaltySharpening = null; rarityPrefixes = null; quenchingLiquids = null;
            quenchingAdditives = null; error = string.Empty;

            materials        = LoadFromString<MaterialsData>("materials.json", jsonByFile, out error);         if (materials == null)        return false;
            weapons          = LoadFromString<WeaponsData>("weapons.json", jsonByFile, out error);             if (weapons == null)          return false;
            weaponTypes      = LoadFromString<WeaponTypeData>("weapon_types.json", jsonByFile, out error);     if (weaponTypes == null)      return false;
            blendWeights     = LoadFromString<BlendWeightsData>("blend_weights.json", jsonByFile, out error);  if (blendWeights == null)     return false;
            rarities         = LoadFromString<List<Rarity>>("rarities.json", jsonByFile, out error);           if (rarities == null)         return false;
            smithLevelBonus  = LoadFromString<SmithLevelBonusData>("smith_level_bonus.json", jsonByFile, out error); if (smithLevelBonus == null) return false;
            penaltyHeat      = LoadFromString<PenaltyHeatData>("penalty_heat.json", jsonByFile, out error);    if (penaltyHeat == null)      return false;
            penaltyShaping   = LoadFromString<PenaltyShapingData>("penalty_shaping.json", jsonByFile, out error); if (penaltyShaping == null) return false;
            penaltyQuenching = LoadFromString<PenaltyQuenchingData>("penalty_quenching.json", jsonByFile, out error); if (penaltyQuenching == null) return false;
            penaltyTempering = LoadFromString<PenaltyTemperingData>("penalty_tempering.json", jsonByFile, out error); if (penaltyTempering == null) return false;
            penaltyGripShaping = LoadFromString<PenaltyGripShapingData>("penalty_gripshaping.json", jsonByFile, out error); if (penaltyGripShaping == null) return false;
            penaltyTreatment   = LoadFromString<PenaltyTreatmentData>("penalty_treatment.json", jsonByFile, out error); if (penaltyTreatment == null) return false;
            penaltyReinforcing = LoadFromString<PenaltyReinforcingData>("penalty_reinforcing.json", jsonByFile, out error); if (penaltyReinforcing == null) return false;
            penaltySharpening  = LoadFromString<PenaltySharpeningData>("penalty_sharpening.json", jsonByFile, out error); if (penaltySharpening == null) return false;
            rarityPrefixes     = LoadFromString<RarityPrefixesData>("rarity_prefixes.json", jsonByFile, out error); if (rarityPrefixes == null) return false;
            quenchingLiquids   = LoadFromString<QuenchingLiquidsData>("quenching_liquids.json", jsonByFile, out error); if (quenchingLiquids == null) return false;
            quenchingAdditives = LoadFromString<QuenchingAdditivesData>("quenching_additives.json", jsonByFile, out error); if (quenchingAdditives == null) return false;

            return true;
        }

        private static T LoadFromString<T>(string filename,
            System.Collections.Generic.IReadOnlyDictionary<string, string> jsonByFile,
            out string error) where T : class
        {
            error = string.Empty;

            if (!jsonByFile.TryGetValue(filename, out string json) || string.IsNullOrEmpty(json))
            {
                error = $"JSON for '{filename}' is missing or empty in WeaponsmithConfig.";
                return null;
            }

            T result = JsonConvert.DeserializeObject<T>(json, _options);

            if (result == null)
            {
                error = $"Failed to deserialize '{filename}' from TextAsset.";
                return null;
            }

            return result;
        }
    }
}
