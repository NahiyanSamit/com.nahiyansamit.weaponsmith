using System;
using System.Collections.Generic;
using System.Linq;
using Weaponsmith.Core.Models;
using Weaponsmith.Core.Enum;

namespace Weaponsmith.Core
{
    /// <summary>
    /// Internal craft manager - handles all session operations.
    /// </summary>
    internal class CraftManager
    {
        private CraftSession session;
        private int smithLevel;

        internal CraftManager(int level)
        {
            smithLevel = level;
            session = null;
        }

        internal int GetLevel()
        {
            return smithLevel;
        }

        internal void UpdateLevel(int level)
        {
            smithLevel = level;
            if (session != null)
            {
                session.SmithLevel = level;
            }
        }

        internal bool StartCraft(string weaponId, out string error)
        {
            error = null;

            if (string.IsNullOrWhiteSpace(weaponId))
            {
                error = "Weapon ID cannot be empty";
                return false;
            }

            Weapon weapon = DataManager.Weapons.Weapons.FirstOrDefault(w => w.Id == weaponId);
            if (weapon == null)
            {
                error = $"Weapon not found: {weaponId}";
                return false;
            }

            session = new CraftSession
            {
                WeaponId = weaponId,
                Weapon = weapon,
                SmithLevel = smithLevel,
                CurrentTemperature = 0
            };

            return true;
        }

        internal bool StartUpgrade(CraftResult existingWeapon, PartType upgradeType, out string error)
        {
            error = null;

            if (existingWeapon == null)
            {
                error = "Existing weapon cannot be null";
                return false;
            }

            Weapon weapon = DataManager.Weapons.Weapons.FirstOrDefault(w => w.Id == existingWeapon.WeaponId);
            if (weapon == null)
            {
                error = $"Weapon not found: {existingWeapon.WeaponId}";
                return false;
            }

            session = new CraftSession
            {
                WeaponId = existingWeapon.WeaponId,
                Weapon = weapon,
                SmithLevel = existingWeapon.SmithLevel,
                CurrentTemperature = 0,
                IsUpgrade = true,
                UpgradePartType = upgradeType
            };

            // Copy the part we're NOT replacing from the existing weapon
            if (upgradeType == PartType.Functional)
            {
                // Replacing functional part, keep control part from existing weapon
                session.ControlMaterial = existingWeapon.ControlMaterial;
                session.ControlPartStats = existingWeapon.ControlPartStats;
            }
            else // PartType.Control
            {
                // Replacing control part, keep functional part from existing weapon
                session.FunctionalMaterial = existingWeapon.FunctionalMaterial;
                session.FunctionalPartStats = existingWeapon.FunctionalPartStats;
            }

            return true;
        }

        internal bool SelectFunctionalMaterial(string materialId, out string error)
        {
            error = null;

            if (session == null)
            {
                error = "No active session. Call StartCraft first";
                return false;
            }

            // In upgrade mode, validate we're upgrading the correct part
            if (session.IsUpgrade && session.UpgradePartType != PartType.Functional)
            {
                error = "Cannot select functional material when upgrading control part";
                return false;
            }

            if (string.IsNullOrWhiteSpace(materialId))
            {
                error = "Material ID cannot be empty";
                return false;
            }

            Material material = DataManager.Materials.Materials.FirstOrDefault(m => m.Id == materialId);
            if (material == null)
            {
                error = $"Material not found: {materialId}";
                return false;
            }

            if (!material.IsFunctional)
            {
                error = $"Material {materialId} cannot be used as functional material";
                return false;
            }

            session.FunctionalMaterial = material;

            // Calculate functional part stats immediately
            session.FunctionalPartStats = CraftEngine.CreateFunctionalPartStats(
                material,
                session.Weapon.StatMultipliers,
                DataManager.BlendWeights);

            return true;
        }

        internal bool SelectControlMaterial(string materialId, out string error)
        {
            error = null;

            if (session == null)
            {
                error = "No active session. Call StartCraft first";
                return false;
            }

            // In upgrade mode, validate we're upgrading the correct part
            if (session.IsUpgrade && session.UpgradePartType != PartType.Control)
            {
                error = "Cannot select control material when upgrading functional part";
                return false;
            }

            if (string.IsNullOrWhiteSpace(materialId))
            {
                error = "Material ID cannot be empty";
                return false;
            }

            Material material = DataManager.Materials.Materials.FirstOrDefault(m => m.Id == materialId);
            if (material == null)
            {
                error = $"Material not found: {materialId}";
                return false;
            }

            if (!material.IsControl)
            {
                error = $"Material {materialId} cannot be used as control material";
                return false;
            }

            session.ControlMaterial = material;

            // Calculate control part stats immediately
            session.ControlPartStats = CraftEngine.CreateControlPartStats(
                material,
                session.Weapon.StatMultipliers,
                DataManager.BlendWeights);

            return true;
        }

        internal bool ProcessHeat(double percentDeviation, out string error)
        {
            error = null;

            if (session == null)
            {
                error = "No active session. Call StartCraft first";
                return false;
            }

            if (session.FunctionalPartStats == null)
            {
                error = "Functional material must be selected first";
                return false;
            }

            PenaltyHeatThreshold penalty = CraftEngine.GetHeatPenalty(DataManager.PenaltyHeat, percentDeviation);

            // Apply penalty directly to functional part stats
            session.FunctionalPartStats.Durability *= penalty.Durability;
            session.FunctionalPartStats.Stability *= penalty.Stability;

            ProcessResult result = new ProcessResult
            {
                Success = penalty.PenaltyMultiplier >= 0.9,
                PercentDeviation = percentDeviation
            };
            session.ProcessResults[CraftProcess.Heating] = result;

            return true;
        }

        internal bool ProcessShaping(double accuracy, out string error)
        {
            error = null;

            if (session == null)
            {
                error = "No active session. Call StartCraft first";
                return false;
            }

            if (session.FunctionalPartStats == null)
            {
                error = "Functional material must be selected first";
                return false;
            }

            PenaltyShapingThreshold penalty = CraftEngine.GetShapingPenalty(DataManager.PenaltyShaping, accuracy);

            // Apply penalty directly to functional part stats
            session.FunctionalPartStats.Damage *= penalty.Damage;
            session.FunctionalPartStats.Penetration *= penalty.Penetration;
            session.FunctionalPartStats.Stagger *= penalty.Stagger;

            ProcessResult result = new ProcessResult
            {
                Success = penalty.PenaltyMultiplier >= 0.9,
                Accuracy = accuracy
            };
            session.ProcessResults[CraftProcess.Shaping] = result;

            return true;
        }

        internal bool ProcessQuenching(double accuracy, string liquidId, string additiveId, out string error)
        {
            error = null;

            if (session == null)
            {
                error = "No active session. Call StartCraft first";
                return false;
            }

            if (session.FunctionalPartStats == null)
            {
                error = "Functional material must be selected first";
                return false;
            }

            // Validate and get liquid
            QuenchingLiquid liquid = DataManager.QuenchingLiquids.Liquids.Find(l => l.Id == liquidId);
            if (liquid == null)
            {
                error = $"Liquid '{liquidId}' not found";
                return false;
            }

            if (liquid.SmithLevelRequired > session.SmithLevel)
            {
                error = $"Liquid '{liquidId}' requires smith level {liquid.SmithLevelRequired}";
                return false;
            }

            // Validate and get additive (if provided)
            QuenchingAdditive additive = null;
            if (!string.IsNullOrEmpty(additiveId) && additiveId != "None")
            {
                additive = DataManager.QuenchingAdditives.Additives.Find(a => a.Id == additiveId);
                if (additive == null)
                {
                    error = $"Additive '{additiveId}' not found";
                    return false;
                }

                if (additive.SmithLevelRequired > session.SmithLevel)
                {
                    error = $"Additive '{additiveId}' requires smith level {additive.SmithLevelRequired}";
                    return false;
                }
            }

            // Step 1: Apply accuracy penalty (existing logic)
            PenaltyQuenchingThreshold penalty = CraftEngine.GetQuenchingPenalty(DataManager.PenaltyQuenching, accuracy);

            // Apply penalty directly to functional part stats
            session.FunctionalPartStats.Durability *= penalty.Durability;
            session.FunctionalPartStats.Stability *= penalty.Stability;
            session.FunctionalPartStats.Damage *= penalty.Damage;

            // Store liquid and additive in session
            session.QuenchingLiquid = liquid;
            session.QuenchingAdditive = additive;

            // Step 2: Apply liquid modifiers
            string materialCategory = session.FunctionalMaterial.MaterialCategory;
            bool isIncompatible = liquid.IncompatibleCategories != null && liquid.IncompatibleCategories.Contains(materialCategory);

            if (isIncompatible && liquid.IncompatibleStatModifiers != null)
            {
                // Use explicit incompatible modifiers
                ApplyStatModifiers(session.FunctionalPartStats, liquid.IncompatibleStatModifiers, 1.0);
            }
            else if (liquid.StatModifiers != null)
            {
                // Use standard modifiers for compatible materials
                ApplyStatModifiers(session.FunctionalPartStats, liquid.StatModifiers, 1.0);
            }

            // Step 3: Apply additive modifiers and effects
            if (additive != null && additive.StatModifiers != null)
            {
                ApplyStatModifiers(session.FunctionalPartStats, additive.StatModifiers, 1.0);

                // Add additive effects to session
                if (additive.Effects != null && additive.Effects.Count > 0)
                {
                    session.CraftingEffects.AddRange(additive.Effects);
                }
            }

            ProcessResult result = new ProcessResult
            {
                Success = penalty.PenaltyMultiplier >= 0.9,
                Accuracy = accuracy
            };
            session.ProcessResults[CraftProcess.Quenching] = result;

            return true;
        }

        private void ApplyStatModifiers(Stats stats, Dictionary<string, double> modifiers, double multiplier)
        {
            foreach (var kvp in modifiers)
            {
                double modifier = kvp.Value * multiplier;
                
                switch (kvp.Key.ToLower())
                {
                    case "damage":
                        stats.Damage *= modifier;
                        break;
                    case "penetration":
                        stats.Penetration *= modifier;
                        break;
                    case "attackspeed":
                        stats.AttackSpeed *= modifier;
                        break;
                    case "staminacost":
                        stats.StaminaCost *= modifier;
                        break;
                    case "reach":
                        stats.Reach *= modifier;
                        break;
                    case "stagger":
                        stats.Stagger *= modifier;
                        break;
                    case "critchance":
                        stats.CritChance *= modifier;
                        break;
                    case "critmultiplier":
                        stats.CritMultiplier *= modifier;
                        break;
                    case "durability":
                        stats.Durability *= modifier;
                        break;
                    case "stability":
                        stats.Stability *= modifier;
                        break;
                    case "blockpower":
                        stats.BlockPower *= modifier;
                        break;
                    case "manaaffinity":
                        stats.ManaAffinity *= modifier;
                        break;
                }
            }
        }

        internal bool ProcessTempering(double control, out string error)
        {
            error = null;

            if (session == null)
            {
                error = "No active session. Call StartCraft first";
                return false;
            }

            if (session.FunctionalPartStats == null)
            {
                error = "Functional material must be selected first";
                return false;
            }

            PenaltyTemperingThreshold penalty = CraftEngine.GetTemperingPenalty(DataManager.PenaltyTempering, control);

            // Apply penalty directly to functional part stats
            session.FunctionalPartStats.Durability *= penalty.Durability;
            session.FunctionalPartStats.Stability *= penalty.Stability;

            ProcessResult result = new ProcessResult
            {
                Success = penalty.PenaltyMultiplier >= 0.9
            };
            session.ProcessResults[CraftProcess.Tempering] = result;

            return true;
        }

        internal bool ProcessGripShaping(double accuracy, out string error)
        {
            error = null;

            if (session == null)
            {
                error = "No active session. Call StartCraft first";
                return false;
            }

            if (session.ControlPartStats == null)
            {
                error = "Control material must be selected first";
                return false;
            }

            PenaltyGripShapingThreshold penalty = CraftEngine.GetGripShapingPenalty(DataManager.PenaltyGripShaping, accuracy);

            // Apply penalty directly to control part stats
            session.ControlPartStats.AttackSpeed *= penalty.AttackSpeed;
            session.ControlPartStats.StaminaCost *= penalty.StaminaCost;
            session.ControlPartStats.Stability *= penalty.Stability;

            ProcessResult result = new ProcessResult
            {
                Success = penalty.PenaltyMultiplier >= 0.9,
                Accuracy = accuracy
            };
            session.ProcessResults[CraftProcess.GripShaping] = result;

            return true;
        }

        internal bool ProcessTreatment(double quality, out string error)
        {
            error = null;

            if (session == null)
            {
                error = "No active session. Call StartCraft first";
                return false;
            }

            if (session.ControlPartStats == null)
            {
                error = "Control material must be selected first";
                return false;
            }

            PenaltyTreatmentThreshold penalty = CraftEngine.GetTreatmentPenalty(DataManager.PenaltyTreatment, quality);

            // Apply penalty directly to control part stats
            session.ControlPartStats.Durability *= penalty.Durability;

            ProcessResult result = new ProcessResult
            {
                Success = penalty.PenaltyMultiplier >= 0.9
            };
            session.ProcessResults[CraftProcess.Treatment] = result;

            return true;
        }

        internal bool ProcessFunctionalReinforcing(double integrity, out string error)
        {
            error = null;

            if (session == null)
            {
                error = "No active session. Call StartCraft first";
                return false;
            }

            if (session.FunctionalPartStats == null)
            {
                error = "Functional material must be selected first";
                return false;
            }

            PenaltyReinforcingThreshold penalty = CraftEngine.GetReinforcingPenalty(DataManager.PenaltyReinforcing, integrity);

            // Apply penalty directly to functional part stats
            session.FunctionalPartStats.Durability *= penalty.Durability;
            session.FunctionalPartStats.Stability *= penalty.Stability;
            session.FunctionalPartStats.BlockPower *= penalty.BlockPower;

            ProcessResult result = new ProcessResult
            {
                Success = penalty.PenaltyMultiplier >= 0.9
            };
            session.ProcessResults[CraftProcess.FunctionalReinforcing] = result;

            return true;
        }

        internal bool ProcessControlReinforcing(double integrity, out string error)
        {
            error = null;

            if (session == null)
            {
                error = "No active session. Call StartCraft first";
                return false;
            }

            if (session.ControlPartStats == null)
            {
                error = "Control material must be selected first";
                return false;
            }

            PenaltyReinforcingThreshold penalty = CraftEngine.GetReinforcingPenalty(DataManager.PenaltyReinforcing, integrity);

            // Apply penalty directly to control part stats
            session.ControlPartStats.Durability *= penalty.Durability;
            session.ControlPartStats.Stability *= penalty.Stability;
            session.ControlPartStats.BlockPower *= penalty.BlockPower;

            ProcessResult result = new ProcessResult
            {
                Success = penalty.PenaltyMultiplier >= 0.9
            };
            session.ProcessResults[CraftProcess.ControlReinforcing] = result;

            return true;
        }

        internal bool ProcessSharpening(double precision, out string error)
        {
            error = null;

            if (session == null)
            {
                error = "No active session. Call StartCraft first";
                return false;
            }

            if (session.FunctionalPartStats == null)
            {
                error = "Functional material must be selected first";
                return false;
            }

            PenaltySharpeningThreshold penalty = CraftEngine.GetSharpeningPenalty(DataManager.PenaltySharpening, precision);

            // Apply penalty directly to functional part stats
            session.FunctionalPartStats.Damage *= penalty.Damage;
            session.FunctionalPartStats.Penetration *= penalty.Penetration;
            session.FunctionalPartStats.CritChance *= penalty.CritChance;

            ProcessResult result = new ProcessResult
            {
                Success = penalty.PenaltyMultiplier >= 0.9
            };
            session.ProcessResults[CraftProcess.Sharpening] = result;

            return true;
        }

        internal bool ProcessAssembly(out string error)
        {
            error = null;

            if (session == null)
            {
                error = "No active session. Call StartCraft first";
                return false;
            }

            if (session.FunctionalPartStats == null || session.ControlPartStats == null)
            {
                error = "Both functional and control materials must be selected first";
                return false;
            }

            ProcessResult result = new ProcessResult
            {
                Success = true
            };
            session.ProcessResults[CraftProcess.Assembly] = result;

            return true;
        }

        internal bool Finalize(out CraftResult result, out string error)
        {
            result = null;
            error = null;

            if (session == null)
            {
                error = "No active session. Call StartCraft first";
                return false;
            }

            if (session.FunctionalMaterial == null)
            {
                error = "Functional material not selected";
                return false;
            }

            if (session.ControlMaterial == null)
            {
                error = "Control material not selected";
                return false;
            }

            if (session.FunctionalPartStats == null || session.ControlPartStats == null)
            {
                error = "Part stats not calculated. Ensure materials and types are selected";
                return false;
            }

            // Combine part stats (penalties already applied during crafting processes)
            Stats combinedStats = CraftEngine.CombinePartStats(session.FunctionalPartStats, session.ControlPartStats);
            
            // Apply smith level bonus to final stats
            Stats finalStats = CraftEngine.ApplySmithLevelBonus(combinedStats, session.SmithLevel, DataManager.SmithLevelBonus.BonusPerLevel);
            
            // Calculate quality and rarity
            double qualityScore = CraftEngine.CalculateQualityScore(session.ProcessResults);
            Rarity rarity = CraftEngine.DetermineRarity(qualityScore, DataManager.Rarities);

            DeterminedWeaponType weaponType = CraftEngine.DetermineWeaponType(finalStats, DataManager.WeaponTypes, session.FunctionalMaterial, session.ControlMaterial);

            // Collect all effects from weapon and materials
            List<Effect> allEffects = new List<Effect>();
            if (session.Weapon?.Effects != null)
                allEffects.AddRange(session.Weapon.Effects);
            if (session.FunctionalMaterial?.Effects != null)
                allEffects.AddRange(session.FunctionalMaterial.Effects);
            if (session.ControlMaterial?.Effects != null)
                allEffects.AddRange(session.ControlMaterial.Effects);
            // Add effects from crafting processes (e.g., quenching additives)
            if (session.CraftingEffects != null && session.CraftingEffects.Count > 0)
                allEffects.AddRange(session.CraftingEffects);

            // Generate weapon name
            string weaponName = CraftEngine.GenerateWeaponName(
                session.Weapon?.Class,
                session.FunctionalMaterial?.Id,
                rarity,
                DataManager.RarityPrefixes);

            result = new CraftResult
            {
                Name = weaponName,
                WeaponId = session.WeaponId,
                WeaponCategory = session.Weapon?.Category,
                WeaponClass = session.Weapon?.Class,
                FunctionalPartName = session.Weapon?.FunctionalPartName,
                ControlPartName = session.Weapon?.ControlPartName,
                WeaponStatMultipliers = session.Weapon?.StatMultipliers,
                FunctionalMaterial = session.FunctionalMaterial,
                ControlMaterial = session.ControlMaterial,
                WeaponType = weaponType,
                FunctionalPartStats = session.FunctionalPartStats,
                ControlPartStats = session.ControlPartStats,
                FinalStats = finalStats,
                QualityScore = qualityScore,
                Rarity = rarity,
                SmithLevel = session.SmithLevel,
                Effects = allEffects,
                ProcessResults = session.ProcessResults,
                QuenchingLiquid = session.QuenchingLiquid,
                QuenchingAdditive = session.QuenchingAdditive
            };

            return true;
        }

        internal CraftSession GetCurrentSession()
        {
            return session;
        }

        internal List<string> GetAllMaterialIds()
        {
            return DataManager.Materials.Materials.Select(m => m.Id).ToList();
        }

        internal List<string> GetAllWeaponIds()
        {
            return DataManager.Weapons.Weapons.Select(w => w.Id).ToList();
        }

        internal bool GetMaterial(string materialId, out Material material, out string error)
        {
            error = null;
            material = DataManager.Materials.Materials.FirstOrDefault(m => m.Id == materialId);
            
            if (material == null)
            {
                error = $"Material not found: {materialId}";
                return false;
            }

            return true;
        }

        internal bool GetAllowedProcesses(string materialId, out List<string> allowedProcesses, out string error)
        {
            error = null;
            allowedProcesses = null;

            Material material = DataManager.Materials.Materials.FirstOrDefault(m => m.Id == materialId);
            
            if (material == null)
            {
                error = $"Material not found: {materialId}";
                return false;
            }

            allowedProcesses = material.AllowedProcesses;
            return true;
        }

        internal bool GetWeapon(string weaponId, out Weapon weapon, out string error)
        {
            error = null;
            weapon = DataManager.Weapons.Weapons.FirstOrDefault(w => w.Id == weaponId);
            
            if (weapon == null)
            {
                error = $"Weapon not found: {weaponId}";
                return false;
            }

            return true;
        }


        internal List<string> GetMaterialIdsByLevel(int level)
        {
            return DataManager.Materials.Materials
                .Where(m => m.SmithLevelRequired <= level)
                .Select(m => m.Id)
                .ToList();
        }

        internal List<string> GetWeaponIdsByLevel(int level)
        {
            return DataManager.Weapons.Weapons
                .Where(w => w.SmithLevelRequired <= level)
                .Select(w => w.Id)
                .ToList();
        }

        internal List<Material> GetMaterialsByLevel(int level)
        {
            return DataManager.Materials.Materials
                .Where(m => m.SmithLevelRequired <= level)
                .ToList();
        }

        internal List<Weapon> GetWeaponsByLevel(int level)
        {
            return DataManager.Weapons.Weapons
                .Where(w => w.SmithLevelRequired <= level)
                .ToList();
        }

        internal List<string> GetAllLiquidIds()
        {
            return DataManager.QuenchingLiquids.Liquids.Select(l => l.Id).ToList();
        }

        internal List<string> GetAllAdditiveIds()
        {
            return DataManager.QuenchingAdditives.Additives.Select(a => a.Id).ToList();
        }

        internal bool GetLiquid(string liquidId, out QuenchingLiquid liquid, out string error)
        {
            error = null;
            liquid = DataManager.QuenchingLiquids.Liquids.FirstOrDefault(l => l.Id == liquidId);
            
            if (liquid == null)
            {
                error = $"Liquid not found: {liquidId}";
                return false;
            }

            return true;
        }

        internal bool GetAdditive(string additiveId, out QuenchingAdditive additive, out string error)
        {
            error = null;
            additive = DataManager.QuenchingAdditives.Additives.FirstOrDefault(a => a.Id == additiveId);
            
            if (additive == null)
            {
                error = $"Additive not found: {additiveId}";
                return false;
            }

            return true;
        }

        internal List<QuenchingLiquid> GetLiquidsByLevel(int level)
        {
            return DataManager.QuenchingLiquids.Liquids
                .Where(l => l.SmithLevelRequired <= level)
                .ToList();
        }

        internal List<QuenchingAdditive> GetAdditivesByLevel(int level)
        {
            return DataManager.QuenchingAdditives.Additives
                .Where(a => a.SmithLevelRequired <= level)
                .ToList();
        }
    }
}
