using UnityEngine;
using Weaponsmith.Core;
using Weaponsmith.Core.Models;
using System.Collections.Generic;

namespace Weaponsmith.Examples
{
    /// <summary>
    /// Simple example script demonstrating Weaponsmith usage in Unity.
    /// Attach to any GameObject, assign the config, and press Play.
    /// Use Context Menu items (right-click component) to test different features.
    /// </summary>
    public class SimpleCraftingExample : MonoBehaviour
    {
        [Header("Required Configuration")]
        [Tooltip("Assign your WeaponsmithConfig asset here")]
        [SerializeField] private WeaponsmithConfig config;
        
        [Header("Crafting Settings")]
        [SerializeField] private int smithLevel = 5;
        [SerializeField] private string weaponToCraft = "longsword";
        [SerializeField] private string bladeMaterial = "Steel";
        [SerializeField] private string handleMaterial = "Leather";
        [SerializeField] private string quenchingLiquid = "Oil";
        
        private Forgesmith smith;

        void Start()
        {
            InitializeForgesmith();
        }

        /// <summary>
        /// Initialize the Forgesmith system.
        /// </summary>
        private void InitializeForgesmith()
        {
            if (config == null)
            {
                Debug.LogError("❌ WeaponsmithConfig not assigned! Drag a config asset into the Inspector.");
                return;
            }

            smith = config.CreateForgesmith(smithLevel);

            if (smith == null)
            {
                Debug.LogError("❌ Failed to create Forgesmith. Check that all ScriptableObjects are assigned in config.");
                return;
            }

            Debug.Log($"✓ Weaponsmith initialized at level {smithLevel}");
            LogAvailableContent();
        }

        /// <summary>
        /// Log what materials and weapons are available.
        /// </summary>
        private void LogAvailableContent()
        {
            smith.GetMaterialsByLevel(smithLevel, out var materials);
            smith.GetWeaponsByLevel(smithLevel, out var weapons);
            
            Debug.Log($"📦 {materials.Count} materials available");
            Debug.Log($"⚔️ {weapons.Count} weapons available");
        }

        /// <summary>
        /// Right-click component in Inspector and select this to craft a weapon.
        /// </summary>
        [ContextMenu("🔨 Craft Weapon")]
        public void CraftWeapon()
        {
            if (smith == null)
            {
                Debug.LogError("Smith not initialized!");
                return;
            }

            Debug.Log("━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            Debug.Log("🔨 Starting Weapon Craft");
            Debug.Log("━━━━━━━━━━━━━━━━━━━━━━━━━━━━");

            // Start crafting
            if (!smith.StartCraft(weaponToCraft))
            {
                Debug.LogError($"❌ Failed to start craft: {smith.LastError}");
                return;
            }

            // Select materials
            if (!smith.SelectFunctionalMaterial(bladeMaterial))
            {
                Debug.LogError($"❌ Invalid blade material: {smith.LastError}");
                return;
            }

            if (!smith.SelectControlMaterial(handleMaterial))
            {
                Debug.LogError($"❌ Invalid handle material: {smith.LastError}");
                return;
            }

            Debug.Log($"📦 Selected: {bladeMaterial} blade + {handleMaterial} handle");

            // Execute crafting processes (high quality crafting)
            smith.ProcessHeat(percentDeviation: 2.0);
            smith.ProcessShaping(accuracy: 0.95);
            smith.ProcessQuenching(accuracy: 0.92, liquidId: quenchingLiquid);
            smith.ProcessTempering(control: 0.90);
            smith.ProcessGripShaping(accuracy: 0.93);
            smith.ProcessTreatment(quality: 0.88);
            smith.ProcessFunctionalReinforcing(integrity: 0.91);
            smith.ProcessControlReinforcing(integrity: 0.89);
            smith.ProcessAssembly();
            smith.ProcessSharpening(precision: 0.94);

            // Get result
            if (smith.Finalize(out CraftResult result))
            {
                DisplayResult(result);
            }
            else
            {
                Debug.LogError($"❌ Crafting failed: {smith.LastError}");
            }
        }

        /// <summary>
        /// Display crafting result in a readable format.
        /// </summary>
        private void DisplayResult(CraftResult result)
        {
            Debug.Log("━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            Debug.Log("✨ CRAFTING COMPLETE ✨");
            Debug.Log("━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            Debug.Log($"🗡️  Name: {result.DisplayName}");
            Debug.Log($"💎 Rarity: {result.Rarity.Name} (Tier {result.Rarity.Tier})");
            Debug.Log($"⭐ Quality: {result.QualityScore:P2}");
            Debug.Log("");
            Debug.Log("📊 Stats:");
            Debug.Log($"  ⚔️  Damage: {result.FinalStats.Damage:F1}");
            Debug.Log($"  🗡️  Penetration: {result.FinalStats.Penetration:F1}");
            Debug.Log($"  ⚡ Attack Speed: {result.FinalStats.AttackSpeed:F2}");
            Debug.Log($"  💪 Durability: {result.FinalStats.Durability:F1}");
            Debug.Log($"  🛡️  Stability: {result.FinalStats.Stability:F1}");
            Debug.Log($"  🎯 Crit Chance: {result.FinalStats.CritChance:F2}");
            Debug.Log("");
            Debug.Log($"🎭 Type: {result.DeterminedType.CombatStyle}");
            if (result.DeterminedType.SpecialTraits.Count > 0)
            {
                Debug.Log($"✨ Traits: {string.Join(", ", result.DeterminedType.SpecialTraits)}");
            }
            Debug.Log($"⚖️  Alignment: {result.DeterminedType.Alignment}");
            Debug.Log("━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
        }

        /// <summary>
        /// Right-click component and select to see available materials.
        /// </summary>
        [ContextMenu("📦 List Available Materials")]
        public void ListMaterials()
        {
            if (smith == null) return;

            smith.GetMaterialsByLevel(smithLevel, out var materials);
            
            Debug.Log($"━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            Debug.Log($"📦 Materials (Level {smithLevel})");
            Debug.Log($"━━━━━━━━━━━━━━━━━━━━━━━━━━━━");

            foreach (var mat in materials)
            {
                string type = mat.IsFunctional && mat.IsControl ? "Both" :
                             mat.IsFunctional ? "Blade" : "Handle";
                
                Debug.Log($"• {mat.Id} ({type}) - Lv.{mat.SmithLevelRequired}");
                Debug.Log($"  Damage: {mat.MaxStats.Damage}, Durability: {mat.MaxStats.Durability}");
            }
            Debug.Log($"━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
        }

        /// <summary>
        /// Right-click component and select to see available weapons.
        /// </summary>
        [ContextMenu("⚔️ List Available Weapons")]
        public void ListWeapons()
        {
            if (smith == null) return;

            smith.GetWeaponsByLevel(smithLevel, out var weapons);
            
            Debug.Log($"━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            Debug.Log($"⚔️ Weapons (Level {smithLevel})");
            Debug.Log($"━━━━━━━━━━━━━━━━━━━━━━━━━━━━");

            foreach (var weapon in weapons)
            {
                Debug.Log($"• {weapon.Id} - Lv.{weapon.SmithLevelRequired}");
                Debug.Log($"  Category: {weapon.Category}, Class: {weapon.Class}");
                Debug.Log($"  Parts: {weapon.FunctionalPartName} + {weapon.ControlPartName}");
            }
            Debug.Log($"━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
        }

        /// <summary>
        /// Right-click component and select to see available quenching liquids.
        /// </summary>
        [ContextMenu("💧 List Quenching Liquids")]
        public void ListQuenchingLiquids()
        {
            if (smith == null) return;

            smith.GetLiquidsByLevel(smithLevel, out var liquids);
            
            Debug.Log($"━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            Debug.Log($"💧 Quenching Liquids (Level {smithLevel})");
            Debug.Log($"━━━━━━━━━━━━━━━━━━━━━━━━━━━━");

            foreach (var liquid in liquids)
            {
                Debug.Log($"• {liquid.Id} - Lv.{liquid.SmithLevelRequired}");
                if (liquid.CompatibleCategories != null && liquid.CompatibleCategories.Count > 0)
                {
                    Debug.Log($"  Compatible: {string.Join(", ", liquid.CompatibleCategories)}");
                }
            }
            Debug.Log($"━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
        }
    }
}
