using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Weaponsmith.Core.Models;
using Weaponsmith.Core.ScriptableObjects;

namespace Weaponsmith.Core.Editor
{
    /// <summary>
    /// One-time conversion tool to migrate JSON data files to ScriptableObject assets.
    /// Reads from package Data folder, creates ScriptableObjects in Assets/Data folder.
    /// </summary>
    public class JsonToScriptableObjectConverter : EditorWindow
    {
        private string outputFolder = "Assets/Data/Weaponsmith";
        private bool createSubfolders = true;
        private Vector2 scrollPosition;

        [MenuItem("Weaponsmith/Convert JSON to ScriptableObjects")]
        public static void ShowWindow()
        {
            var window = GetWindow<JsonToScriptableObjectConverter>("JSON Converter");
            window.minSize = new Vector2(400, 300);
        }

        private void OnGUI()
        {
            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);

            GUILayout.Label("JSON to ScriptableObject Converter", EditorStyles.boldLabel);
            EditorGUILayout.Space();

            EditorGUILayout.HelpBox(
                "This tool converts JSON files from the package Data folder to ScriptableObject assets.\n" +
                "This is a ONE-TIME operation for initial setup.",
                MessageType.Info);

            EditorGUILayout.Space();

            outputFolder = EditorGUILayout.TextField("Output Folder:", outputFolder);
            createSubfolders = EditorGUILayout.Toggle("Create Subfolders:", createSubfolders);

            EditorGUILayout.Space();

            if (GUILayout.Button("Convert All JSON Files", GUILayout.Height(40)))
            {
                ConvertAllJsonFiles();
            }

            EditorGUILayout.Space();

            EditorGUILayout.HelpBox(
                "Source: Package Data folder\n" +
                "Output: " + outputFolder + "\n\n" +
                "Creates 17 ScriptableObject assets:\n" +
                "• 6 Core Data assets\n" +
                "• 8 Penalty assets\n" +
                "• 3 Quenching/Rarity assets",
                MessageType.None);

            EditorGUILayout.EndScrollView();
        }

        private void ConvertAllJsonFiles()
        {
            // Find package Data folder
            string packagePath = GetPackageDataPath();
            if (string.IsNullOrEmpty(packagePath))
            {
                EditorUtility.DisplayDialog("Error",
                    "Could not find package Data folder. Make sure the Weaponsmith package is installed.",
                    "OK");
                return;
            }

            Debug.Log($"Found package data at: {packagePath}");

            // Create output directories
            CreateOutputDirectories();

            int successCount = 0;
            int totalCount = 17;

            try
            {
                EditorUtility.DisplayProgressBar("Converting JSON", "Starting conversion...", 0f);

                // Convert Core Data
                successCount += ConvertMaterials(packagePath) ? 1 : 0;
                EditorUtility.DisplayProgressBar("Converting JSON", "Materials...", 1f / totalCount);

                successCount += ConvertWeapons(packagePath) ? 1 : 0;
                EditorUtility.DisplayProgressBar("Converting JSON", "Weapons...", 2f / totalCount);

                successCount += ConvertWeaponTypes(packagePath) ? 1 : 0;
                EditorUtility.DisplayProgressBar("Converting JSON", "Weapon Types...", 3f / totalCount);

                successCount += ConvertBlendWeights(packagePath) ? 1 : 0;
                EditorUtility.DisplayProgressBar("Converting JSON", "Blend Weights...", 4f / totalCount);

                successCount += ConvertRarities(packagePath) ? 1 : 0;
                EditorUtility.DisplayProgressBar("Converting JSON", "Rarities...", 5f / totalCount);

                successCount += ConvertSmithLevelBonus(packagePath) ? 1 : 0;
                EditorUtility.DisplayProgressBar("Converting JSON", "Smith Level Bonus...", 6f / totalCount);

                // Convert Penalties
                successCount += ConvertPenaltyHeat(packagePath) ? 1 : 0;
                EditorUtility.DisplayProgressBar("Converting JSON", "Penalty Heat...", 7f / totalCount);

                successCount += ConvertPenaltyShaping(packagePath) ? 1 : 0;
                EditorUtility.DisplayProgressBar("Converting JSON", "Penalty Shaping...", 8f / totalCount);

                successCount += ConvertPenaltyQuenching(packagePath) ? 1 : 0;
                EditorUtility.DisplayProgressBar("Converting JSON", "Penalty Quenching...", 9f / totalCount);

                successCount += ConvertPenaltyTempering(packagePath) ? 1 : 0;
                EditorUtility.DisplayProgressBar("Converting JSON", "Penalty Tempering...", 10f / totalCount);

                successCount += ConvertPenaltyGripShaping(packagePath) ? 1 : 0;
                EditorUtility.DisplayProgressBar("Converting JSON", "Penalty Grip Shaping...", 11f / totalCount);

                successCount += ConvertPenaltyTreatment(packagePath) ? 1 : 0;
                EditorUtility.DisplayProgressBar("Converting JSON", "Penalty Treatment...", 12f / totalCount);

                successCount += ConvertPenaltyReinforcing(packagePath) ? 1 : 0;
                EditorUtility.DisplayProgressBar("Converting JSON", "Penalty Reinforcing...", 13f / totalCount);

                successCount += ConvertPenaltySharpening(packagePath) ? 1 : 0;
                EditorUtility.DisplayProgressBar("Converting JSON", "Penalty Sharpening...", 14f / totalCount);

                // Convert Rarity & Quenching
                successCount += ConvertRarityPrefixes(packagePath) ? 1 : 0;
                EditorUtility.DisplayProgressBar("Converting JSON", "Rarity Prefixes...", 15f / totalCount);

                successCount += ConvertQuenchingLiquids(packagePath) ? 1 : 0;
                EditorUtility.DisplayProgressBar("Converting JSON", "Quenching Liquids...", 16f / totalCount);

                successCount += ConvertQuenchingAdditives(packagePath) ? 1 : 0;
                EditorUtility.DisplayProgressBar("Converting JSON", "Quenching Additives...", 17f / totalCount);

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();

                EditorUtility.ClearProgressBar();

                EditorUtility.DisplayDialog("Conversion Complete!",
                    $"Successfully converted {successCount}/{totalCount} JSON files to ScriptableObjects!\n\n" +
                    $"Output location: {outputFolder}\n\n" +
                    "Next steps:\n" +
                    "1. Create a WeaponsmithConfig asset\n" +
                    "2. Assign all ScriptableObjects to the config\n" +
                    "3. Use config.CreateForgesmith() in your scripts",
                    "OK");

                // Ping the output folder
                var folder = AssetDatabase.LoadAssetAtPath<Object>(outputFolder);
                if (folder != null)
                {
                    EditorGUIUtility.PingObject(folder);
                }
            }
            catch (System.Exception e)
            {
                EditorUtility.ClearProgressBar();
                EditorUtility.DisplayDialog("Conversion Error",
                    $"Error during conversion:\n\n{e.Message}\n\nCheck Console for details.",
                    "OK");
                Debug.LogError($"Conversion error: {e}");
            }
        }

        private string GetPackageDataPath()
        {
            // Try to find the package Data folder
            string[] guids = AssetDatabase.FindAssets("materials t:TextAsset");
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (path.Contains("Weaponsmith") && path.EndsWith(".json"))
                {
                    return Path.GetDirectoryName(path);
                }
            }

            // Fallback: check common package locations
            string[] possiblePaths = new string[]
            {
                "Packages/com.weaponsmith.core/Data",
                "Assets/Weaponsmith/Data",
                "Assets/Packages/Weaponsmith/Data"
            };

            foreach (string path in possiblePaths)
            {
                if (Directory.Exists(path))
                {
                    return path;
                }
            }

            return null;
        }

        private void CreateOutputDirectories()
        {
            if (!Directory.Exists(outputFolder))
            {
                Directory.CreateDirectory(outputFolder);
            }

            if (createSubfolders)
            {
                Directory.CreateDirectory(Path.Combine(outputFolder, "Core"));
                Directory.CreateDirectory(Path.Combine(outputFolder, "Penalties"));
                Directory.CreateDirectory(Path.Combine(outputFolder, "Quenching"));
            }
        }

        private string GetOutputPath(string filename, string subfolder = null)
        {
            if (createSubfolders && !string.IsNullOrEmpty(subfolder))
            {
                return Path.Combine(outputFolder, subfolder, filename);
            }
            return Path.Combine(outputFolder, filename);
        }

        // Conversion methods for each data type

        private bool ConvertMaterials(string sourcePath)
        {
            string jsonPath = Path.Combine(sourcePath, "materials.json");
            if (!File.Exists(jsonPath)) return false;

            string json = File.ReadAllText(jsonPath);
            var data = JsonConvert.DeserializeObject<MaterialsData>(json);

            var asset = ScriptableObject.CreateInstance<MaterialsSO>();
            var materialsField = typeof(MaterialsSO).GetField("materials",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            var materialsList = new List<MaterialsSO.MaterialEntry>();
            foreach (var mat in data.Materials)
            {
                var entry = new MaterialsSO.MaterialEntry
                {
                    id = mat.Id,
                    smithLevelRequired = mat.SmithLevelRequired,
                    isFunctional = mat.IsFunctional,
                    isControl = mat.IsControl,
                    isBrittle = mat.IsBrittle,
                    isHoly = mat.IsHoly,
                    materialCategory = mat.MaterialCategory,
                    idealTemp = mat.IdealTemp,
                    allowedProcesses = mat.AllowedProcesses ?? new List<string>(),
                    maxStats = ConvertStats(mat.MaxStats),
                    effects = mat.Effects?.Select(e => ConvertEffect(e)).ToList() ?? new List<MaterialsSO.EffectEntry>()
                };
                materialsList.Add(entry);
            }

            materialsField.SetValue(asset, materialsList);

            string assetPath = GetOutputPath("Materials.asset", "Core");
            AssetDatabase.CreateAsset(asset, assetPath);
            Debug.Log($"✓ Created: {assetPath}");
            return true;
        }

        private bool ConvertWeapons(string sourcePath)
        {
            string jsonPath = Path.Combine(sourcePath, "weapons.json");
            if (!File.Exists(jsonPath)) return false;

            string json = File.ReadAllText(jsonPath);
            var data = JsonConvert.DeserializeObject<WeaponsData>(json);

            var asset = ScriptableObject.CreateInstance<WeaponsSO>();

            var categoriesField = typeof(WeaponsSO).GetField("categories",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var weaponsField = typeof(WeaponsSO).GetField("weapons",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            var categoriesList = data.Categories?.Select(c => new WeaponsSO.WeaponCategoryEntry
            {
                id = c.Id,
                description = c.Description
            }).ToList() ?? new List<WeaponsSO.WeaponCategoryEntry>();

            var weaponsList = data.Weapons?.Select(w => new WeaponsSO.WeaponEntry
            {
                id = w.Id,
                category = w.Category,
                weaponClass = w.Class,
                smithLevelRequired = w.SmithLevelRequired,
                functionalPartName = w.FunctionalPartName,
                controlPartName = w.ControlPartName,
                functionalMaterials = w.FunctionalMaterials ?? new List<string>(),
                controlMaterials = w.ControlMaterials ?? new List<string>(),
                statMultipliers = ConvertStats(w.StatMultipliers),
                effects = w.Effects?.Select(e => ConvertEffect(e)).ToList() ?? new List<MaterialsSO.EffectEntry>()
            }).ToList() ?? new List<WeaponsSO.WeaponEntry>();

            categoriesField.SetValue(asset, categoriesList);
            weaponsField.SetValue(asset, weaponsList);

            string assetPath = GetOutputPath("Weapons.asset", "Core");
            AssetDatabase.CreateAsset(asset, assetPath);
            Debug.Log($"✓ Created: {assetPath}");
            return true;
        }

        private bool ConvertWeaponTypes(string sourcePath)
        {
            string jsonPath = Path.Combine(sourcePath, "weapon_types.json");
            if (!File.Exists(jsonPath)) return false;

            string json = File.ReadAllText(jsonPath);
            var data = JsonConvert.DeserializeObject<WeaponTypeData>(json);

            var asset = ScriptableObject.CreateInstance<WeaponTypesSO>();

            var descField = typeof(WeaponTypesSO).GetField("description",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var combatField = typeof(WeaponTypesSO).GetField("combatStyles",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var traitsField = typeof(WeaponTypesSO).GetField("specialTraits",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var alignField = typeof(WeaponTypesSO).GetField("alignments",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            var combatList = data.CombatStyles?.Select(c => new WeaponTypesSO.CombatStyleEntry
            {
                id = c.Id,
                hasMinDamage = c.MinDamage.HasValue,
                minDamage = c.MinDamage ?? 0,
                hasMaxDamage = c.MaxDamage.HasValue,
                maxDamage = c.MaxDamage ?? 0,
                hasMinAttackSpeed = c.MinAttackSpeed.HasValue,
                minAttackSpeed = c.MinAttackSpeed ?? 0,
                hasMaxAttackSpeed = c.MaxAttackSpeed.HasValue,
                maxAttackSpeed = c.MaxAttackSpeed ?? 0,
                hasMinStaminaCost = c.MinStaminaCost.HasValue,
                minStaminaCost = c.MinStaminaCost ?? 0,
                hasMaxStaminaCost = c.MaxStaminaCost.HasValue,
                maxStaminaCost = c.MaxStaminaCost ?? 0
            }).ToList() ?? new List<WeaponTypesSO.CombatStyleEntry>();

            var traitsList = data.SpecialTraits?.Select(s => new WeaponTypesSO.SpecialTraitEntry
            {
                id = s.Id,
                hasMinManaAffinity = s.MinManaAffinity.HasValue,
                minManaAffinity = s.MinManaAffinity ?? 0,
                hasMinPenetration = s.MinPenetration.HasValue,
                minPenetration = s.MinPenetration ?? 0
            }).ToList() ?? new List<WeaponTypesSO.SpecialTraitEntry>();

            var alignList = data.Alignments?.Select(a => new WeaponTypesSO.AlignmentEntry
            {
                id = a.Id,
                hasMinDamageOrPenetration = a.MinDamageOrPenetration.HasValue,
                minDamageOrPenetration = a.MinDamageOrPenetration ?? 0,
                hasMaxStability = a.MaxStability.HasValue,
                maxStability = a.MaxStability ?? 0,
                hasMinStability = a.MinStability.HasValue,
                minStability = a.MinStability ?? 0
            }).ToList() ?? new List<WeaponTypesSO.AlignmentEntry>();

            descField.SetValue(asset, data.Description);
            combatField.SetValue(asset, combatList);
            traitsField.SetValue(asset, traitsList);
            alignField.SetValue(asset, alignList);

            string assetPath = GetOutputPath("WeaponTypes.asset", "Core");
            AssetDatabase.CreateAsset(asset, assetPath);
            Debug.Log($"✓ Created: {assetPath}");
            return true;
        }

        private bool ConvertBlendWeights(string sourcePath)
        {
            string jsonPath = Path.Combine(sourcePath, "blend_weights.json");
            if (!File.Exists(jsonPath)) return false;

            string json = File.ReadAllText(jsonPath);
            var data = JsonConvert.DeserializeObject<BlendWeightsData>(json);

            var asset = ScriptableObject.CreateInstance<BlendWeightsSO>();

            SetBlendWeightFields(asset, data);

            string assetPath = GetOutputPath("BlendWeights.asset", "Core");
            AssetDatabase.CreateAsset(asset, assetPath);
            Debug.Log($"✓ Created: {assetPath}");
            return true;
        }

        private void SetBlendWeightFields(BlendWeightsSO asset, BlendWeightsData data)
        {
            var type = typeof(BlendWeightsSO);

            type.GetField("description", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(asset, data.Description);

            type.GetField("defaultWeight", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(asset, ConvertBlendWeight(data.Default));
            type.GetField("damage", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(asset, ConvertBlendWeight(data.Damage));
            type.GetField("penetration", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(asset, ConvertBlendWeight(data.Penetration));
            type.GetField("attackSpeed", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(asset, ConvertBlendWeight(data.AttackSpeed));
            type.GetField("staminaCost", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(asset, ConvertBlendWeight(data.StaminaCost));
            type.GetField("reach", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(asset, ConvertBlendWeight(data.Reach));
            type.GetField("stagger", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(asset, ConvertBlendWeight(data.Stagger));
            type.GetField("critChance", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(asset, ConvertBlendWeight(data.CritChance));
            type.GetField("critMultiplier", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(asset, ConvertBlendWeight(data.CritMultiplier));
            type.GetField("durability", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(asset, ConvertBlendWeight(data.Durability));
            type.GetField("stability", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(asset, ConvertBlendWeight(data.Stability));
            type.GetField("blockPower", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(asset, ConvertBlendWeight(data.BlockPower));
            type.GetField("manaAffinity", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(asset, ConvertBlendWeight(data.ManaAffinity));
        }

        private bool ConvertRarities(string sourcePath)
        {
            string jsonPath = Path.Combine(sourcePath, "rarities.json");
            if (!File.Exists(jsonPath)) return false;

            string json = File.ReadAllText(jsonPath);
            var data = JsonConvert.DeserializeObject<List<Rarity>>(json);

            var asset = ScriptableObject.CreateInstance<RaritiesSO>();

            var raritiesField = typeof(RaritiesSO).GetField("rarities",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            var raritiesList = data?.Select(r => new RaritiesSO.RarityEntry
            {
                step = r.Step,
                name = r.Name,
                threshold = r.Threshold,
                tier = r.Tier
            }).ToList() ?? new List<RaritiesSO.RarityEntry>();

            raritiesField.SetValue(asset, raritiesList);

            string assetPath = GetOutputPath("Rarities.asset", "Core");
            AssetDatabase.CreateAsset(asset, assetPath);
            Debug.Log($"✓ Created: {assetPath}");
            return true;
        }

        private bool ConvertSmithLevelBonus(string sourcePath)
        {
            string jsonPath = Path.Combine(sourcePath, "smith_level_bonus.json");
            if (!File.Exists(jsonPath)) return false;

            string json = File.ReadAllText(jsonPath);
            var data = JsonConvert.DeserializeObject<SmithLevelBonusData>(json);

            var asset = ScriptableObject.CreateInstance<SmithLevelBonusSO>();

            var type = typeof(SmithLevelBonusSO);
            type.GetField("description", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(asset, data.Description);
            type.GetField("bonusPerLevel", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(asset, data.BonusPerLevel);

            string assetPath = GetOutputPath("SmithLevelBonus.asset", "Core");
            AssetDatabase.CreateAsset(asset, assetPath);
            Debug.Log($"✓ Created: {assetPath}");
            return true;
        }

        // Penalty conversions
        private bool ConvertPenaltyHeat(string sourcePath)
        {
            string jsonPath = Path.Combine(sourcePath, "penalty_heat.json");
            if (!File.Exists(jsonPath)) return false;

            string json = File.ReadAllText(jsonPath);
            var data = JsonConvert.DeserializeObject<PenaltyHeatData>(json);

            var asset = ScriptableObject.CreateInstance<PenaltyHeatSO>();

            var type = typeof(PenaltyHeatSO);
            type.GetField("description", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(asset, data.Description);

            var thresholds = data.Thresholds?.Select(t => new PenaltyHeatSO.PenaltyHeatThresholdEntry
            {
                maxPercent = t.MaxPercent,
                durability = t.Durability,
                stability = t.Stability
            }).ToList() ?? new List<PenaltyHeatSO.PenaltyHeatThresholdEntry>();

            type.GetField("thresholds", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(asset, thresholds);

            string assetPath = GetOutputPath("PenaltyHeat.asset", "Penalties");
            AssetDatabase.CreateAsset(asset, assetPath);
            Debug.Log($"✓ Created: {assetPath}");
            return true;
        }

        private bool ConvertPenaltyShaping(string sourcePath)
        {
            string jsonPath = Path.Combine(sourcePath, "penalty_shaping.json");
            if (!File.Exists(jsonPath)) return false;

            string json = File.ReadAllText(jsonPath);
            var data = JsonConvert.DeserializeObject<PenaltyShapingData>(json);

            var asset = ScriptableObject.CreateInstance<PenaltyShapingSO>();

            var type = typeof(PenaltyShapingSO);
            type.GetField("description", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(asset, data.Description);
            type.GetField("parameter", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(asset, data.Parameter);

            var thresholds = data.Thresholds?.Select(t => new PenaltyShapingSO.PenaltyShapingThresholdEntry
            {
                minAccuracy = t.MinAccuracy,
                damage = t.Damage,
                penetration = t.Penetration,
                stagger = t.Stagger
            }).ToList() ?? new List<PenaltyShapingSO.PenaltyShapingThresholdEntry>();

            type.GetField("thresholds", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(asset, thresholds);

            string assetPath = GetOutputPath("PenaltyShaping.asset", "Penalties");
            AssetDatabase.CreateAsset(asset, assetPath);
            Debug.Log($"✓ Created: {assetPath}");
            return true;
        }

        private bool ConvertPenaltyQuenching(string sourcePath)
        {
            string jsonPath = Path.Combine(sourcePath, "penalty_quenching.json");
            if (!File.Exists(jsonPath)) return false;

            string json = File.ReadAllText(jsonPath);
            var data = JsonConvert.DeserializeObject<PenaltyQuenchingData>(json);

            var asset = ScriptableObject.CreateInstance<PenaltyQuenchingSO>();

            var type = typeof(PenaltyQuenchingSO);
            type.GetField("description", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(asset, data.Description);
            type.GetField("parameter", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(asset, data.Parameter);

            var thresholds = data.Thresholds?.Select(t => new PenaltyQuenchingSO.PenaltyQuenchingThresholdEntry
            {
                minAccuracy = t.MinAccuracy,
                durability = t.Durability,
                stability = t.Stability,
                damage = t.Damage
            }).ToList() ?? new List<PenaltyQuenchingSO.PenaltyQuenchingThresholdEntry>();

            type.GetField("thresholds", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(asset, thresholds);

            string assetPath = GetOutputPath("PenaltyQuenching.asset", "Penalties");
            AssetDatabase.CreateAsset(asset, assetPath);
            Debug.Log($"✓ Created: {assetPath}");
            return true;
        }

        private bool ConvertPenaltyTempering(string sourcePath)
        {
            string jsonPath = Path.Combine(sourcePath, "penalty_tempering.json");
            if (!File.Exists(jsonPath)) return false;

            string json = File.ReadAllText(jsonPath);
            var data = JsonConvert.DeserializeObject<PenaltyTemperingData>(json);

            var asset = ScriptableObject.CreateInstance<PenaltyTemperingSO>();

            var type = typeof(PenaltyTemperingSO);
            type.GetField("description", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(asset, data.Description);
            type.GetField("parameter", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(asset, data.Parameter);

            var thresholds = data.Thresholds?.Select(t => new PenaltyTemperingSO.PenaltyTemperingThresholdEntry
            {
                minControl = t.MinControl,
                durability = t.Durability,
                stability = t.Stability
            }).ToList() ?? new List<PenaltyTemperingSO.PenaltyTemperingThresholdEntry>();

            type.GetField("thresholds", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(asset, thresholds);

            string assetPath = GetOutputPath("PenaltyTempering.asset", "Penalties");
            AssetDatabase.CreateAsset(asset, assetPath);
            Debug.Log($"✓ Created: {assetPath}");
            return true;
        }

        private bool ConvertPenaltyGripShaping(string sourcePath)
        {
            string jsonPath = Path.Combine(sourcePath, "penalty_gripshaping.json");
            if (!File.Exists(jsonPath)) return false;

            string json = File.ReadAllText(jsonPath);
            var data = JsonConvert.DeserializeObject<PenaltyGripShapingData>(json);

            var asset = ScriptableObject.CreateInstance<PenaltyGripShapingSO>();

            var type = typeof(PenaltyGripShapingSO);
            type.GetField("description", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(asset, data.Description);
            type.GetField("parameter", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(asset, data.Parameter);

            var thresholds = data.Thresholds?.Select(t => new PenaltyGripShapingSO.PenaltyGripShapingThresholdEntry
            {
                minAccuracy = t.MinAccuracy,
                attackSpeed = t.AttackSpeed,
                staminaCost = t.StaminaCost,
                stability = t.Stability
            }).ToList() ?? new List<PenaltyGripShapingSO.PenaltyGripShapingThresholdEntry>();

            type.GetField("thresholds", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(asset, thresholds);

            string assetPath = GetOutputPath("PenaltyGripShaping.asset", "Penalties");
            AssetDatabase.CreateAsset(asset, assetPath);
            Debug.Log($"✓ Created: {assetPath}");
            return true;
        }

        private bool ConvertPenaltyTreatment(string sourcePath)
        {
            string jsonPath = Path.Combine(sourcePath, "penalty_treatment.json");
            if (!File.Exists(jsonPath)) return false;

            string json = File.ReadAllText(jsonPath);
            var data = JsonConvert.DeserializeObject<PenaltyTreatmentData>(json);

            var asset = ScriptableObject.CreateInstance<PenaltyTreatmentSO>();

            var type = typeof(PenaltyTreatmentSO);
            type.GetField("description", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(asset, data.Description);
            type.GetField("parameter", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(asset, data.Parameter);

            var thresholds = data.Thresholds?.Select(t => new PenaltyTreatmentSO.PenaltyTreatmentThresholdEntry
            {
                minQuality = t.MinQuality,
                durability = t.Durability
            }).ToList() ?? new List<PenaltyTreatmentSO.PenaltyTreatmentThresholdEntry>();

            type.GetField("thresholds", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(asset, thresholds);

            string assetPath = GetOutputPath("PenaltyTreatment.asset", "Penalties");
            AssetDatabase.CreateAsset(asset, assetPath);
            Debug.Log($"✓ Created: {assetPath}");
            return true;
        }

        private bool ConvertPenaltyReinforcing(string sourcePath)
        {
            string jsonPath = Path.Combine(sourcePath, "penalty_reinforcing.json");
            if (!File.Exists(jsonPath)) return false;

            string json = File.ReadAllText(jsonPath);
            var data = JsonConvert.DeserializeObject<PenaltyReinforcingData>(json);

            var asset = ScriptableObject.CreateInstance<PenaltyReinforcingSO>();

            var type = typeof(PenaltyReinforcingSO);
            type.GetField("description", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(asset, data.Description);
            type.GetField("parameter", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(asset, data.Parameter);

            var thresholds = data.Thresholds?.Select(t => new PenaltyReinforcingSO.PenaltyReinforcingThresholdEntry
            {
                minIntegrity = t.MinIntegrity,
                durability = t.Durability,
                stability = t.Stability,
                blockPower = t.BlockPower
            }).ToList() ?? new List<PenaltyReinforcingSO.PenaltyReinforcingThresholdEntry>();

            type.GetField("thresholds", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(asset, thresholds);

            string assetPath = GetOutputPath("PenaltyReinforcing.asset", "Penalties");
            AssetDatabase.CreateAsset(asset, assetPath);
            Debug.Log($"✓ Created: {assetPath}");
            return true;
        }

        private bool ConvertPenaltySharpening(string sourcePath)
        {
            string jsonPath = Path.Combine(sourcePath, "penalty_sharpening.json");
            if (!File.Exists(jsonPath)) return false;

            string json = File.ReadAllText(jsonPath);
            var data = JsonConvert.DeserializeObject<PenaltySharpeningData>(json);

            var asset = ScriptableObject.CreateInstance<PenaltySharpeningSO>();

            var type = typeof(PenaltySharpeningSO);
            type.GetField("description", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(asset, data.Description);
            type.GetField("parameter", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(asset, data.Parameter);

            var thresholds = data.Thresholds?.Select(t => new PenaltySharpeningSO.PenaltySharpeningThresholdEntry
            {
                minPrecision = t.MinPrecision,
                damage = t.Damage,
                penetration = t.Penetration,
                critChance = t.CritChance
            }).ToList() ?? new List<PenaltySharpeningSO.PenaltySharpeningThresholdEntry>();

            type.GetField("thresholds", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(asset, thresholds);

            string assetPath = GetOutputPath("PenaltySharpening.asset", "Penalties");
            AssetDatabase.CreateAsset(asset, assetPath);
            Debug.Log($"✓ Created: {assetPath}");
            return true;
        }

        private bool ConvertRarityPrefixes(string sourcePath)
        {
            string jsonPath = Path.Combine(sourcePath, "rarity_prefixes.json");
            if (!File.Exists(jsonPath)) return false;

            string json = File.ReadAllText(jsonPath);
            var data = JsonConvert.DeserializeObject<RarityPrefixesData>(json);

            var asset = ScriptableObject.CreateInstance<RarityPrefixesSO>();

            var type = typeof(RarityPrefixesSO);
            type.GetField("description", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(asset, data.Description);

            var prefixesList = data.Prefixes?.Select(kvp => new RarityPrefixesSO.RarityPrefixEntry
            {
                rarityName = kvp.Key,
                prefixList = kvp.Value ?? new List<string>()
            }).ToList() ?? new List<RarityPrefixesSO.RarityPrefixEntry>();

            type.GetField("prefixes", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(asset, prefixesList);

            string assetPath = GetOutputPath("RarityPrefixes.asset", "Quenching");
            AssetDatabase.CreateAsset(asset, assetPath);
            Debug.Log($"✓ Created: {assetPath}");
            return true;
        }

        private bool ConvertQuenchingLiquids(string sourcePath)
        {
            string jsonPath = Path.Combine(sourcePath, "quenching_liquids.json");
            if (!File.Exists(jsonPath)) return false;

            string json = File.ReadAllText(jsonPath);
            var data = JsonConvert.DeserializeObject<QuenchingLiquidsData>(json);

            var asset = ScriptableObject.CreateInstance<QuenchingLiquidsSO>();

            var liquidsList = data.Liquids?.Select(l => new QuenchingLiquidsSO.QuenchingLiquidEntry
            {
                id = l.Id,
                smithLevelRequired = l.SmithLevelRequired,
                compatibleCategories = l.CompatibleCategories ?? new List<string>(),
                incompatibleCategories = l.IncompatibleCategories ?? new List<string>(),
                statModifiers = ConvertStatModifiers(l.StatModifiers),
                incompatibleStatModifiers = ConvertStatModifiers(l.IncompatibleStatModifiers)
            }).ToList() ?? new List<QuenchingLiquidsSO.QuenchingLiquidEntry>();

            var field = typeof(QuenchingLiquidsSO).GetField("liquids",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            field?.SetValue(asset, liquidsList);

            string assetPath = GetOutputPath("QuenchingLiquids.asset", "Quenching");
            AssetDatabase.CreateAsset(asset, assetPath);
            Debug.Log($"✓ Created: {assetPath}");
            return true;
        }

        private bool ConvertQuenchingAdditives(string sourcePath)
        {
            string jsonPath = Path.Combine(sourcePath, "quenching_additives.json");
            if (!File.Exists(jsonPath)) return false;

            string json = File.ReadAllText(jsonPath);
            var data = JsonConvert.DeserializeObject<QuenchingAdditivesData>(json);

            var asset = ScriptableObject.CreateInstance<QuenchingAdditivesSO>();

            var additivesList = data.Additives?.Select(a => new QuenchingAdditivesSO.QuenchingAdditiveEntry
            {
                id = a.Id,
                smithLevelRequired = a.SmithLevelRequired,
                statModifiers = ConvertStatModifiers(a.StatModifiers),
                effects = a.Effects?.Select(e => ConvertEffect(e)).ToList() ?? new List<MaterialsSO.EffectEntry>()
            }).ToList() ?? new List<QuenchingAdditivesSO.QuenchingAdditiveEntry>();

            var field = typeof(QuenchingAdditivesSO).GetField("additives",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            field?.SetValue(asset, additivesList);

            string assetPath = GetOutputPath("QuenchingAdditives.asset", "Quenching");
            AssetDatabase.CreateAsset(asset, assetPath);
            Debug.Log($"✓ Created: {assetPath}");
            return true;
        }

        // Helper conversion methods

        private MaterialsSO.StatsEntry ConvertStats(Stats stats)
        {
            if (stats == null) return new MaterialsSO.StatsEntry();

            return new MaterialsSO.StatsEntry
            {
                damage = stats.Damage,
                penetration = stats.Penetration,
                attackSpeed = stats.AttackSpeed,
                staminaCost = stats.StaminaCost,
                reach = stats.Reach,
                stagger = stats.Stagger,
                critChance = stats.CritChance,
                critMultiplier = stats.CritMultiplier,
                durability = stats.Durability,
                stability = stats.Stability,
                blockPower = stats.BlockPower,
                manaAffinity = stats.ManaAffinity
            };
        }

        private MaterialsSO.EffectEntry ConvertEffect(Effect effect)
        {
            if (effect == null) return new MaterialsSO.EffectEntry();

            return new MaterialsSO.EffectEntry
            {
                name = effect.Name,
                description = effect.Description,
                value = effect.Value,
                type = effect.Type
            };
        }

        private BlendWeightsSO.BlendWeightEntry ConvertBlendWeight(BlendWeight weight)
        {
            if (weight == null) return new BlendWeightsSO.BlendWeightEntry();

            return new BlendWeightsSO.BlendWeightEntry
            {
                functional = weight.Functional,
                control = weight.Control
            };
        }

        private QuenchingLiquidsSO.StatModifierEntry ConvertStatModifiers(Dictionary<string, double> modifiers)
        {
            var entry = new QuenchingLiquidsSO.StatModifierEntry();

            if (modifiers != null)
            {
                entry.modifiers = modifiers.Select(kvp => new QuenchingLiquidsSO.StatModifierPair
                {
                    statName = kvp.Key,
                    value = kvp.Value
                }).ToList();
            }

            return entry;
        }
    }
}
