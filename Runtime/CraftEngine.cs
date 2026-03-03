using System;
using System.Collections.Generic;
using Weaponsmith.Core.Enum;
using Weaponsmith.Core.Models;

namespace Weaponsmith.Core
{
    /// <summary>
    /// Internal crafting calculations engine. Not exposed to users.
    /// Handles all stat calculations, penalties, and blending logic.
    /// </summary>
    internal static class CraftEngine
    {
        internal static PenaltyHeatThreshold GetHeatPenalty(PenaltyHeatData data, double percentDeviation)
        {
            foreach (PenaltyHeatThreshold threshold in data.Thresholds)
            {
                if (percentDeviation <= threshold.MaxPercent)
                    return threshold;
            }
            return data.Thresholds[data.Thresholds.Count - 1];
        }

        internal static PenaltyShapingThreshold GetShapingPenalty(PenaltyShapingData data, double accuracy)
        {
            for (int i = data.Thresholds.Count - 1; i >= 0; i--)
            {
                if (accuracy >= data.Thresholds[i].MinAccuracy)
                    return data.Thresholds[i];
            }
            return data.Thresholds[data.Thresholds.Count - 1];
        }

        internal static PenaltyQuenchingThreshold GetQuenchingPenalty(PenaltyQuenchingData data, double accuracy)
        {
            for (int i = data.Thresholds.Count - 1; i >= 0; i--)
            {
                if (accuracy >= data.Thresholds[i].MinAccuracy)
                    return data.Thresholds[i];
            }
            return data.Thresholds[data.Thresholds.Count - 1];
        }

        internal static PenaltyTemperingThreshold GetTemperingPenalty(PenaltyTemperingData data, double control)
        {
            for (int i = data.Thresholds.Count - 1; i >= 0; i--)
            {
                if (control >= data.Thresholds[i].MinControl)
                    return data.Thresholds[i];
            }
            return data.Thresholds[data.Thresholds.Count - 1];
        }

        internal static PenaltyGripShapingThreshold GetGripShapingPenalty(PenaltyGripShapingData data, double accuracy)
        {
            for (int i = data.Thresholds.Count - 1; i >= 0; i--)
            {
                if (accuracy >= data.Thresholds[i].MinAccuracy)
                    return data.Thresholds[i];
            }
            return data.Thresholds[data.Thresholds.Count - 1];
        }

        internal static PenaltyTreatmentThreshold GetTreatmentPenalty(PenaltyTreatmentData data, double quality)
        {
            for (int i = data.Thresholds.Count - 1; i >= 0; i--)
            {
                if (quality >= data.Thresholds[i].MinQuality)
                    return data.Thresholds[i];
            }
            return data.Thresholds[data.Thresholds.Count - 1];
        }

        internal static PenaltyReinforcingThreshold GetReinforcingPenalty(PenaltyReinforcingData data, double integrity)
        {
            for (int i = data.Thresholds.Count - 1; i >= 0; i--)
            {
                if (integrity >= data.Thresholds[i].MinIntegrity)
                    return data.Thresholds[i];
            }
            return data.Thresholds[data.Thresholds.Count - 1];
        }

        internal static PenaltySharpeningThreshold GetSharpeningPenalty(PenaltySharpeningData data, double precision)
        {
            for (int i = data.Thresholds.Count - 1; i >= 0; i--)
            {
                if (precision >= data.Thresholds[i].MinPrecision)
                    return data.Thresholds[i];
            }
            return data.Thresholds[data.Thresholds.Count - 1];
        }

        internal static DeterminedWeaponType DetermineWeaponType(Stats finalStats, WeaponTypeData categoryData, Material functionalMaterial, Material controlMaterial)
        {
            var result = new DeterminedWeaponType
            {
                Alignment = "None"
            };

            // Check if any material is holy - if so, weapon must be blessed and cannot be cursed
            bool hasHolyMaterial = (functionalMaterial?.IsHoly == true) || (controlMaterial?.IsHoly == true);

            // Determine Combat Style (Required - pick best match)
            foreach (var style in categoryData.CombatStyles)
            {
                bool matches = true;

                if (style.MinDamage.HasValue && finalStats.Damage < style.MinDamage.Value)
                    matches = false;
                if (style.MaxDamage.HasValue && finalStats.Damage > style.MaxDamage.Value)
                    matches = false;
                if (style.MinAttackSpeed.HasValue && finalStats.AttackSpeed < style.MinAttackSpeed.Value)
                    matches = false;
                if (style.MaxAttackSpeed.HasValue && finalStats.AttackSpeed > style.MaxAttackSpeed.Value)
                    matches = false;
                if (style.MinStaminaCost.HasValue && finalStats.StaminaCost < style.MinStaminaCost.Value)
                    matches = false;
                if (style.MaxStaminaCost.HasValue && finalStats.StaminaCost > style.MaxStaminaCost.Value)
                    matches = false;

                if (matches)
                {
                    result.CombatStyle = style.Id;
                    break;
                }
            }

            // Default to Balanced if no match
            if (string.IsNullOrEmpty(result.CombatStyle))
            {
                result.CombatStyle = "Balanced";
            }

            // Determine Special Traits (Multiple possible)
            foreach (var trait in categoryData.SpecialTraits)
            {
                bool qualifies = true;

                if (trait.MinManaAffinity.HasValue && finalStats.ManaAffinity < trait.MinManaAffinity.Value)
                    qualifies = false;
                if (trait.MinPenetration.HasValue && finalStats.Penetration < trait.MinPenetration.Value)
                    qualifies = false;

                if (qualifies)
                {
                    result.SpecialTraits.Add(trait.Id);
                }
            }

            // Determine Alignment (Pick one)
            // If any material is holy, force Blessed alignment
            if (hasHolyMaterial)
            {
                result.Alignment = "Blessed";
            }
            else
            {
                foreach (var alignment in categoryData.Alignments)
                {
                    if (alignment.Id == "None")
                        continue;

                    bool qualifies = true;

                if (alignment.MinDamageOrPenetration.HasValue)
                {
                    if (finalStats.Damage < alignment.MinDamageOrPenetration.Value &&
                        finalStats.Penetration < alignment.MinDamageOrPenetration.Value)
                    {
                        qualifies = false;
                    }
                }

                if (alignment.MaxStability.HasValue && finalStats.Stability > alignment.MaxStability.Value)
                    qualifies = false;
                if (alignment.MinStability.HasValue && finalStats.Stability < alignment.MinStability.Value)
                    qualifies = false;

                    if (qualifies)
                    {
                        result.Alignment = alignment.Id;
                        break;
                    }
                }
            }

            return result;
        }

        internal static Stats CalculateBaseStats(CraftSession session, BlendWeightsData weights)
        {
            Stats functional = session.FunctionalMaterial.MaxStats;
            Stats control = session.ControlMaterial.MaxStats;

            return new Stats
            {
                Damage = BlendStat(functional.Damage, control.Damage, weights.Damage),
                Penetration = BlendStat(functional.Penetration, control.Penetration, weights.Penetration),
                AttackSpeed = BlendStat(functional.AttackSpeed, control.AttackSpeed, weights.AttackSpeed),
                StaminaCost = BlendStat(functional.StaminaCost, control.StaminaCost, weights.StaminaCost),
                Reach = BlendStat(functional.Reach, control.Reach, weights.Reach),
                Stagger = BlendStat(functional.Stagger, control.Stagger, weights.Stagger),
                CritChance = BlendStat(functional.CritChance, control.CritChance, weights.CritChance),
                CritMultiplier = BlendStat(functional.CritMultiplier, control.CritMultiplier, weights.CritMultiplier),
                Durability = BlendStat(functional.Durability, control.Durability, weights.Durability),
                Stability = BlendStat(functional.Stability, control.Stability, weights.Stability),
                BlockPower = BlendStat(functional.BlockPower, control.BlockPower, weights.BlockPower),
                ManaAffinity = BlendStat(functional.ManaAffinity, control.ManaAffinity, weights.ManaAffinity)
            };
        }

        internal static double BlendStat(double functionalValue, double controlValue, BlendWeight weight)
        {
            return (functionalValue * weight.Functional) + (controlValue * weight.Control);
        }

        internal static Stats CreateFunctionalPartStats(Material material, Stats weaponMultipliers, BlendWeightsData weights)
        {
            Stats materialStats = material.MaxStats;

            return new Stats
            {
                Damage = materialStats.Damage * weaponMultipliers.Damage * weights.Damage.Functional,
                Penetration = materialStats.Penetration * weaponMultipliers.Penetration * weights.Penetration.Functional,
                AttackSpeed = materialStats.AttackSpeed * weaponMultipliers.AttackSpeed * weights.AttackSpeed.Functional,
                StaminaCost = materialStats.StaminaCost * weaponMultipliers.StaminaCost * weights.StaminaCost.Functional,
                Reach = materialStats.Reach * weaponMultipliers.Reach * weights.Reach.Functional,
                Stagger = materialStats.Stagger * weaponMultipliers.Stagger * weights.Stagger.Functional,
                CritChance = materialStats.CritChance * weaponMultipliers.CritChance * weights.CritChance.Functional,
                CritMultiplier = materialStats.CritMultiplier * weaponMultipliers.CritMultiplier * weights.CritMultiplier.Functional,
                Durability = materialStats.Durability * weaponMultipliers.Durability * weights.Durability.Functional,
                Stability = materialStats.Stability * weaponMultipliers.Stability * weights.Stability.Functional,
                BlockPower = materialStats.BlockPower * weaponMultipliers.BlockPower * weights.BlockPower.Functional,
                ManaAffinity = materialStats.ManaAffinity * weaponMultipliers.ManaAffinity * weights.ManaAffinity.Functional
            };
        }

        internal static Stats CreateControlPartStats(Material material, Stats weaponMultipliers, BlendWeightsData weights)
        {
            Stats materialStats = material.MaxStats;

            return new Stats
            {
                Damage = materialStats.Damage * weaponMultipliers.Damage * weights.Damage.Control,
                Penetration = materialStats.Penetration * weaponMultipliers.Penetration * weights.Penetration.Control,
                AttackSpeed = materialStats.AttackSpeed * weaponMultipliers.AttackSpeed * weights.AttackSpeed.Control,
                StaminaCost = materialStats.StaminaCost * weaponMultipliers.StaminaCost * weights.StaminaCost.Control,
                Reach = materialStats.Reach * weaponMultipliers.Reach * weights.Reach.Control,
                Stagger = materialStats.Stagger * weaponMultipliers.Stagger * weights.Stagger.Control,
                CritChance = materialStats.CritChance * weaponMultipliers.CritChance * weights.CritChance.Control,
                CritMultiplier = materialStats.CritMultiplier * weaponMultipliers.CritMultiplier * weights.CritMultiplier.Control,
                Durability = materialStats.Durability * weaponMultipliers.Durability * weights.Durability.Control,
                Stability = materialStats.Stability * weaponMultipliers.Stability * weights.Stability.Control,
                BlockPower = materialStats.BlockPower * weaponMultipliers.BlockPower * weights.BlockPower.Control,
                ManaAffinity = materialStats.ManaAffinity * weaponMultipliers.ManaAffinity * weights.ManaAffinity.Control
            };
        }

        internal static Stats CombinePartStats(Stats functionalPart, Stats controlPart)
        {
            return new Stats
            {
                Damage = functionalPart.Damage + controlPart.Damage,
                Penetration = functionalPart.Penetration + controlPart.Penetration,
                AttackSpeed = functionalPart.AttackSpeed + controlPart.AttackSpeed,
                StaminaCost = functionalPart.StaminaCost + controlPart.StaminaCost,
                Reach = functionalPart.Reach + controlPart.Reach,
                Stagger = functionalPart.Stagger + controlPart.Stagger,
                CritChance = functionalPart.CritChance + controlPart.CritChance,
                CritMultiplier = functionalPart.CritMultiplier + controlPart.CritMultiplier,
                Durability = functionalPart.Durability + controlPart.Durability,
                Stability = functionalPart.Stability + controlPart.Stability,
                BlockPower = functionalPart.BlockPower + controlPart.BlockPower,
                ManaAffinity = functionalPart.ManaAffinity + controlPart.ManaAffinity
            };
        }

        internal static Stats CalculateFunctionalPartStats(CraftSession session, Stats weaponMultipliers)
        {
            Stats materialStats = session.FunctionalMaterial.MaxStats;

            Stats partStats = new Stats
            {
                Damage = materialStats.Damage * weaponMultipliers.Damage,
                Penetration = materialStats.Penetration * weaponMultipliers.Penetration,
                AttackSpeed = materialStats.AttackSpeed * weaponMultipliers.AttackSpeed,
                StaminaCost = materialStats.StaminaCost * weaponMultipliers.StaminaCost,
                Reach = materialStats.Reach * weaponMultipliers.Reach,
                Stagger = materialStats.Stagger * weaponMultipliers.Stagger,
                CritChance = materialStats.CritChance * weaponMultipliers.CritChance,
                CritMultiplier = materialStats.CritMultiplier * weaponMultipliers.CritMultiplier,
                Durability = materialStats.Durability * weaponMultipliers.Durability,
                Stability = materialStats.Stability * weaponMultipliers.Stability,
                BlockPower = materialStats.BlockPower * weaponMultipliers.BlockPower,
                ManaAffinity = materialStats.ManaAffinity * weaponMultipliers.ManaAffinity
            };

            // Apply functional-specific penalties
            if (session.HeatPenalty != null)
            {
                partStats.Durability *= session.HeatPenalty.Durability;
                partStats.Stability *= session.HeatPenalty.Stability;
            }

            if (session.ShapingPenalty != null)
            {
                partStats.Damage *= session.ShapingPenalty.Damage;
                partStats.Penetration *= session.ShapingPenalty.Penetration;
                partStats.Stagger *= session.ShapingPenalty.Stagger;
            }

            if (session.QuenchingPenalty != null)
            {
                partStats.Durability *= session.QuenchingPenalty.Durability;
                partStats.Stability *= session.QuenchingPenalty.Stability;
                partStats.Damage *= session.QuenchingPenalty.Damage;
            }

            if (session.TemperingPenalty != null)
            {
                partStats.Durability *= session.TemperingPenalty.Durability;
                partStats.Stability *= session.TemperingPenalty.Stability;
            }

            if (session.FunctionalReinforcingPenalty != null)
            {
                partStats.Durability *= session.FunctionalReinforcingPenalty.Durability;
                partStats.Stability *= session.FunctionalReinforcingPenalty.Stability;
                partStats.BlockPower *= session.FunctionalReinforcingPenalty.BlockPower;
            }

            if (session.SharpeningPenalty != null)
            {
                partStats.Damage *= session.SharpeningPenalty.Damage;
                partStats.Penetration *= session.SharpeningPenalty.Penetration;
                partStats.CritChance *= session.SharpeningPenalty.CritChance;
            }

            return partStats;
        }

        internal static Stats CalculateControlPartStats(CraftSession session, Stats weaponMultipliers)
        {
            Stats materialStats = session.ControlMaterial.MaxStats;

            Stats partStats = new Stats
            {
                Damage = materialStats.Damage * weaponMultipliers.Damage,
                Penetration = materialStats.Penetration * weaponMultipliers.Penetration,
                AttackSpeed = materialStats.AttackSpeed * weaponMultipliers.AttackSpeed,
                StaminaCost = materialStats.StaminaCost * weaponMultipliers.StaminaCost,
                Reach = materialStats.Reach * weaponMultipliers.Reach,
                Stagger = materialStats.Stagger * weaponMultipliers.Stagger,
                CritChance = materialStats.CritChance * weaponMultipliers.CritChance,
                CritMultiplier = materialStats.CritMultiplier * weaponMultipliers.CritMultiplier,
                Durability = materialStats.Durability * weaponMultipliers.Durability,
                Stability = materialStats.Stability * weaponMultipliers.Stability,
                BlockPower = materialStats.BlockPower * weaponMultipliers.BlockPower,
                ManaAffinity = materialStats.ManaAffinity * weaponMultipliers.ManaAffinity
            };

            // Apply control-specific penalties
            if (session.GripShapingPenalty != null)
            {
                partStats.AttackSpeed *= session.GripShapingPenalty.AttackSpeed;
                partStats.StaminaCost *= session.GripShapingPenalty.StaminaCost;
                partStats.Stability *= session.GripShapingPenalty.Stability;
            }

            if (session.TreatmentPenalty != null)
            {
                partStats.Durability *= session.TreatmentPenalty.Durability;
            }

            if (session.ControlReinforcingPenalty != null)
            {
                partStats.Durability *= session.ControlReinforcingPenalty.Durability;
                partStats.Stability *= session.ControlReinforcingPenalty.Stability;
                partStats.BlockPower *= session.ControlReinforcingPenalty.BlockPower;
            }

            return partStats;
        }

        internal static Stats ApplyAllPenalties(Stats stats, CraftSession session)
        {
            Stats result = new Stats
            {
                Damage = stats.Damage,
                Penetration = stats.Penetration,
                AttackSpeed = stats.AttackSpeed,
                StaminaCost = stats.StaminaCost,
                Reach = stats.Reach,
                Stagger = stats.Stagger,
                CritChance = stats.CritChance,
                CritMultiplier = stats.CritMultiplier,
                Durability = stats.Durability,
                Stability = stats.Stability,
                BlockPower = stats.BlockPower,
                ManaAffinity = stats.ManaAffinity
            };

            if (session.HeatPenalty != null)
            {
                result.Durability *= session.HeatPenalty.Durability;
                result.Stability *= session.HeatPenalty.Stability;
            }

            if (session.ShapingPenalty != null)
            {
                result.Damage *= session.ShapingPenalty.Damage;
                result.Penetration *= session.ShapingPenalty.Penetration;
                result.Stagger *= session.ShapingPenalty.Stagger;
            }

            if (session.QuenchingPenalty != null)
            {
                result.Durability *= session.QuenchingPenalty.Durability;
                result.Stability *= session.QuenchingPenalty.Stability;
                result.Damage *= session.QuenchingPenalty.Damage;
            }

            if (session.TemperingPenalty != null)
            {
                result.Durability *= session.TemperingPenalty.Durability;
                result.Stability *= session.TemperingPenalty.Stability;
            }

            if (session.GripShapingPenalty != null)
            {
                result.AttackSpeed *= session.GripShapingPenalty.AttackSpeed;
                result.StaminaCost *= session.GripShapingPenalty.StaminaCost;
                result.Stability *= session.GripShapingPenalty.Stability;
            }

            if (session.TreatmentPenalty != null)
            {
                result.Durability *= session.TreatmentPenalty.Durability;
            }

            if (session.FunctionalReinforcingPenalty != null)
            {
                result.Durability *= session.FunctionalReinforcingPenalty.Durability;
                result.Stability *= session.FunctionalReinforcingPenalty.Stability;
                result.BlockPower *= session.FunctionalReinforcingPenalty.BlockPower;
            }

            if (session.ControlReinforcingPenalty != null)
            {
                result.Durability *= session.ControlReinforcingPenalty.Durability;
                result.Stability *= session.ControlReinforcingPenalty.Stability;
                result.BlockPower *= session.ControlReinforcingPenalty.BlockPower;
            }

            if (session.SharpeningPenalty != null)
            {
                result.Damage *= session.SharpeningPenalty.Damage;
                result.Penetration *= session.SharpeningPenalty.Penetration;
                result.CritChance *= session.SharpeningPenalty.CritChance;
            }


            return result;
        }

        internal static Stats ApplySmithLevelBonus(Stats stats, int smithLevel, double bonusPerLevel)
        {
            double bonus = 1.0 + (smithLevel * bonusPerLevel);

            return new Stats
            {
                Damage = stats.Damage * bonus,
                Penetration = stats.Penetration * bonus,
                AttackSpeed = stats.AttackSpeed * bonus,
                StaminaCost = stats.StaminaCost * bonus,
                Reach = stats.Reach * bonus,
                Stagger = stats.Stagger * bonus,
                CritChance = stats.CritChance * bonus,
                CritMultiplier = stats.CritMultiplier * bonus,
                Durability = stats.Durability * bonus,
                Stability = stats.Stability * bonus,
                BlockPower = stats.BlockPower * bonus,
                ManaAffinity = stats.ManaAffinity * bonus
            };
        }

        internal static double CalculateQualityScore(Dictionary<CraftProcess, ProcessResult> processResults)
        {
            double totalScore = 0.0;
            int count = 0;

            foreach (ProcessResult result in processResults.Values)
            {
                if (result.Accuracy.HasValue)
                {
                    totalScore += result.Accuracy.Value;
                    count++;
                }
            }

            return count > 0 ? totalScore / count : 0.0;
        }

        internal static Rarity DetermineRarity(double qualityScore, List<Rarity> rarities)
        {
            Rarity bestRarity = rarities[0];

            for (int i = rarities.Count - 1; i >= 0; i--)
            {
                if (qualityScore >= rarities[i].Threshold)
                {
                    bestRarity = rarities[i];
                    break;
                }
            }

            return bestRarity;
        }

        internal static string GenerateWeaponName(string weaponClass, string functionalMaterialId, Rarity rarity, RarityPrefixesData rarityPrefixes)
        {
            string prefix = string.Empty;

            if (rarityPrefixes != null && rarityPrefixes.Prefixes != null && rarityPrefixes.Prefixes.ContainsKey(rarity.Name))
            {
                List<string> prefixOptions = rarityPrefixes.Prefixes[rarity.Name];
                if (prefixOptions != null && prefixOptions.Count > 0)
                {
                    Random random = new Random();
                    int index = random.Next(prefixOptions.Count);
                    prefix = prefixOptions[index];
                }
            }

            string materialPart = functionalMaterialId ?? "Unknown";
            string weaponPart = weaponClass ?? "Weapon";

            if (string.IsNullOrEmpty(prefix))
            {
                return $"{materialPart} {weaponPart}";
            }
            else
            {
                return $"{prefix} {materialPart} {weaponPart}";
            }
        }
    }
}
