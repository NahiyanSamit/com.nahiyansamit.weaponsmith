using System;
using System.Collections.Generic;
using System.Linq;
using Weaponsmith.Core.Models;

namespace Weaponsmith.Core
{
    /// <summary>
    /// Internal data manager - handles initialization and caching.
    /// </summary>
    internal static class DataManager
    {
        private static MaterialsData materialsData;
        private static WeaponsData weaponsData;
        private static WeaponTypeData weaponTypeData;
        private static BlendWeightsData blendWeightsData;
        private static List<Rarity> raritiesList;
        private static SmithLevelBonusData smithLevelBonusData;
        private static PenaltyHeatData penaltyHeatData;
        private static PenaltyShapingData penaltyShapingData;
        private static PenaltyQuenchingData penaltyQuenchingData;
        private static PenaltyTemperingData penaltyTemperingData;
        private static PenaltyGripShapingData penaltyGripShapingData;
        private static PenaltyTreatmentData penaltyTreatmentData;
        private static PenaltyReinforcingData penaltyReinforcingData;
        private static PenaltySharpeningData penaltySharpeningData;
        private static RarityPrefixesData rarityPrefixesData;
        private static QuenchingLiquidsData quenchingLiquidsData;
        private static QuenchingAdditivesData quenchingAdditivesData;

        private static bool isInitialized = false;
        private static string dataPath = null;
        private static readonly object lockObject = new object();

        /// <summary>
        /// Explicitly set the data path before initialization.
        /// Required in Unity — call this with Application.streamingAssetsPath + "/WeaponsmithData"
        /// before constructing a Forgesmith instance.
        /// </summary>
        internal static void SetDataPath(string path)
        {
            lock (lockObject)
            {
                dataPath = path;
                isInitialized = false;
            }
        }

        /// <summary>
        /// Initialize directly from JSON strings — used by WeaponsmithConfig (Unity TextAssets).
        /// After calling this, any new Forgesmith(level) will skip file discovery.
        /// </summary>
        internal static bool InitializeFromJsonStrings(
            System.Collections.Generic.IReadOnlyDictionary<string, string> jsonByFile,
            out string error)
        {
            error = null;

            lock (lockObject)
            {
                isInitialized = false;

                if (!DataLoader.LoadAllDataFromStrings(
                    jsonByFile,
                    out materialsData,
                    out weaponsData,
                    out weaponTypeData,
                    out blendWeightsData,
                    out raritiesList,
                    out smithLevelBonusData,
                    out penaltyHeatData,
                    out penaltyShapingData,
                    out penaltyQuenchingData,
                    out penaltyTemperingData,
                    out penaltyGripShapingData,
                    out penaltyTreatmentData,
                    out penaltyReinforcingData,
                    out penaltySharpeningData,
                    out rarityPrefixesData,
                    out quenchingLiquidsData,
                    out quenchingAdditivesData,
                    out error))
                {
                    return false;
                }

                isInitialized = true;
            }

            return true;
        }

    /// <summary>
    /// Initialize directly from ScriptableObjects — used by Unity WeaponsmithConfig.
    /// This is the preferred way to initialize in Unity (no JSON dependency).
    /// </summary>
    internal static bool InitializeFromScriptableObjects(
        MaterialsData materialsData,
        WeaponsData weaponsData,
        WeaponTypeData weaponTypeData,
        BlendWeightsData blendWeightsData,
        List<Rarity> raritiesList,
        SmithLevelBonusData smithLevelBonusData,
        PenaltyHeatData penaltyHeatData,
        PenaltyShapingData penaltyShapingData,
        PenaltyQuenchingData penaltyQuenchingData,
        PenaltyTemperingData penaltyTemperingData,
        PenaltyGripShapingData penaltyGripShapingData,
        PenaltyTreatmentData penaltyTreatmentData,
        PenaltyReinforcingData penaltyReinforcingData,
        PenaltySharpeningData penaltySharpeningData,
        RarityPrefixesData rarityPrefixesData,
        QuenchingLiquidsData quenchingLiquidsData,
        QuenchingAdditivesData quenchingAdditivesData,
        out string error)
    {
        error = null;

        lock (lockObject)
        {
            isInitialized = false;

            DataManager.materialsData = materialsData;
            DataManager.weaponsData = weaponsData;
            DataManager.weaponTypeData = weaponTypeData;
            DataManager.blendWeightsData = blendWeightsData;
            DataManager.raritiesList = raritiesList;
            DataManager.smithLevelBonusData = smithLevelBonusData;
            DataManager.penaltyHeatData = penaltyHeatData;
            DataManager.penaltyShapingData = penaltyShapingData;
            DataManager.penaltyQuenchingData = penaltyQuenchingData;
            DataManager.penaltyTemperingData = penaltyTemperingData;
            DataManager.penaltyGripShapingData = penaltyGripShapingData;
            DataManager.penaltyTreatmentData = penaltyTreatmentData;
            DataManager.penaltyReinforcingData = penaltyReinforcingData;
            DataManager.penaltySharpeningData = penaltySharpeningData;
            DataManager.rarityPrefixesData = rarityPrefixesData;
            DataManager.quenchingLiquidsData = quenchingLiquidsData;
            DataManager.quenchingAdditivesData = quenchingAdditivesData;

            // Validate that we have data
            if (materialsData == null || materialsData.Materials == null || materialsData.Materials.Count == 0)
            {
                error = "Materials data is missing or empty";
                return false;
            }

            if (weaponsData == null || weaponsData.Weapons == null || weaponsData.Weapons.Count == 0)
            {
                error = "Weapons data is missing or empty";
                return false;
            }

            isInitialized = true;
        }

        return true;
    }

        /// <summary>
        /// Reset cached state. Call before re-initializing with a new config.
        /// </summary>
        internal static void Reset()
        {
            lock (lockObject)
            {
                isInitialized = false;
                dataPath = null;
            }
        }

        internal static bool Initialize(out string error)
        {
            error = null;

            lock (lockObject)
            {
                if (isInitialized)
                {
                    return true;
                }

                if (string.IsNullOrEmpty(dataPath))
                {
                    if (!DiscoverDataPath(out error))
                    {
                        return false;
                    }
                }

                DataLoader.SetDataPath(dataPath);

                if (!DataLoader.LoadAllData(
                    out materialsData,
                    out weaponsData,
                    out weaponTypeData,
                    out blendWeightsData,
                    out raritiesList,
                    out smithLevelBonusData,
                    out penaltyHeatData,
                    out penaltyShapingData,
                    out penaltyQuenchingData,
                    out penaltyTemperingData,
                    out penaltyGripShapingData,
                    out penaltyTreatmentData,
                    out penaltyReinforcingData,
                    out penaltySharpeningData,
                    out rarityPrefixesData,
                    out quenchingLiquidsData,
                    out quenchingAdditivesData,
                    out error))
                {
                    return false;
                }

                isInitialized = true;
            }

            return true;
        }

        private static bool DiscoverDataPath(out string error)
        {
            error = null;

            string assemblyLocation = System.Reflection.Assembly.GetExecutingAssembly().Location;
            string directory = System.IO.Path.GetDirectoryName(assemblyLocation);

            string candidatePath = System.IO.Path.Combine(directory, "Data");
            if (System.IO.Directory.Exists(candidatePath))
            {
                dataPath = candidatePath;
                return true;
            }

            string parentDirectory = System.IO.Directory.GetParent(directory)?.FullName;
            if (parentDirectory != null)
            {
                candidatePath = System.IO.Path.Combine(parentDirectory, "Data");
                if (System.IO.Directory.Exists(candidatePath))
                {
                    dataPath = candidatePath;
                    return true;
                }

                string grandparentDirectory = System.IO.Directory.GetParent(parentDirectory)?.FullName;
                if (grandparentDirectory != null)
                {
                    candidatePath = System.IO.Path.Combine(grandparentDirectory, "Data");
                    if (System.IO.Directory.Exists(candidatePath))
                    {
                        dataPath = candidatePath;
                        return true;
                    }
                }
            }

            error = "Could not find Data folder adjacent to DLL";
            return false;
        }

        internal static MaterialsData Materials => materialsData;
        internal static WeaponsData Weapons => weaponsData;
        internal static WeaponTypeData WeaponTypes => weaponTypeData;
        internal static BlendWeightsData BlendWeights => blendWeightsData;
        internal static List<Rarity> Rarities => raritiesList;
        internal static SmithLevelBonusData SmithLevelBonus => smithLevelBonusData;
        internal static PenaltyHeatData PenaltyHeat => penaltyHeatData;
        internal static PenaltyShapingData PenaltyShaping => penaltyShapingData;
        internal static PenaltyQuenchingData PenaltyQuenching => penaltyQuenchingData;
        internal static PenaltyTemperingData PenaltyTempering => penaltyTemperingData;
        internal static PenaltyGripShapingData PenaltyGripShaping => penaltyGripShapingData;
        internal static PenaltyTreatmentData PenaltyTreatment => penaltyTreatmentData;
        internal static PenaltyReinforcingData PenaltyReinforcing => penaltyReinforcingData;
        internal static PenaltySharpeningData PenaltySharpening => penaltySharpeningData;
        internal static RarityPrefixesData RarityPrefixes => rarityPrefixesData;
        internal static QuenchingLiquidsData QuenchingLiquids => quenchingLiquidsData;
        internal static QuenchingAdditivesData QuenchingAdditives => quenchingAdditivesData;
    }
}
