using System.Collections.Generic;
using Weaponsmith.Core.Models;

namespace Weaponsmith.Core
{
    /// <summary>
    /// Main gateway for the Weaponsmith library.
    /// Only public API - users only need: using Weaponsmith.Core;
    /// </summary>
    public class Forgesmith
    {
        private readonly CraftManager manager;

        public string LastError { get; private set; }

        /// <summary>
        /// Create a new Forgesmith with specified level.
        /// Data path is auto-discovered from the DLL location (standard .NET use).
        /// </summary>
        public Forgesmith(int level)
        {
            if (!DataManager.Initialize(out string error))
            {
                LastError = error;
                return;
            }

            manager = new CraftManager(level);
            LastError = null;
        }

        /// <summary>
        /// Create a new Forgesmith with an explicit data path.
        /// Use this in Unity: pass System.IO.Path.Combine(Application.streamingAssetsPath, "WeaponsmithData")
        /// </summary>
        public Forgesmith(int level, string dataPath)
        {
            DataManager.SetDataPath(dataPath);

            if (!DataManager.Initialize(out string error))
            {
                LastError = error;
                return;
            }

            manager = new CraftManager(level);
            LastError = null;
        }

        /// <summary>
        /// Get current smith level.
        /// </summary>
        public int GetLevel()
        {
            return manager.GetLevel();
        }

        /// <summary>
        /// Update the smith level.
        /// </summary>
        public void UpdateLevel(int level)
        {
            manager.UpdateLevel(level);
        }

        /// <summary>
        /// Start a new crafting session.
        /// </summary>
        public bool StartCraft(string weaponId)
        {
            bool result = manager.StartCraft(weaponId, out string error);
            LastError = error;
            return result;
        }

        /// <summary>
        /// Start an upgrade session to replace one part of an existing weapon.
        /// Reuses all existing crafting methods - just select material/type for the part being replaced.
        /// </summary>
        /// <param name="existingWeapon">The weapon to upgrade</param>
        /// <param name="upgradeType">Which part to replace (Functional or Control)</param>
        /// <returns>True if upgrade session started successfully</returns>
        public bool StartUpgrade(CraftResult existingWeapon, Enum.PartType upgradeType)
        {
            bool result = manager.StartUpgrade(existingWeapon, upgradeType, out string error);
            LastError = error;
            return result;
        }

        /// <summary>
        /// Select functional material.
        /// </summary>
        public bool SelectFunctionalMaterial(string materialId)
        {
            bool result = manager.SelectFunctionalMaterial(materialId, out string error);
            LastError = error;
            return result;
        }

        /// <summary>
        /// Select control material.
        /// </summary>
        public bool SelectControlMaterial(string materialId)
        {
            bool result = manager.SelectControlMaterial(materialId, out string error);
            LastError = error;
            return result;
        }

        /// <summary>
        /// Process heat step.
        /// </summary>
        public bool ProcessHeat(double percentDeviation)
        {
            bool result = manager.ProcessHeat(percentDeviation, out string error);
            LastError = error;
            return result;
        }

        /// <summary>
        /// Process shaping step.
        /// </summary>
        public bool ProcessShaping(double accuracy)
        {
            bool result = manager.ProcessShaping(accuracy, out string error);
            LastError = error;
            return result;
        }

        /// <summary>
        /// Process quenching step with liquid and optional additive.
        /// </summary>
        /// <param name="accuracy">Player accuracy (0.0 to 1.0)</param>
        /// <param name="liquidId">Required: ID of quenching liquid to use</param>
        /// <param name="additiveId">Optional: ID of additive to mix (use "None" or null for no additive)</param>
        public bool ProcessQuenching(double accuracy, string liquidId, string additiveId = "None")
        {
            bool result = manager.ProcessQuenching(accuracy, liquidId, additiveId, out string error);
            LastError = error;
            return result;
        }

        /// <summary>
        /// Process tempering step.
        /// </summary>
        public bool ProcessTempering(double control)
        {
            bool result = manager.ProcessTempering(control, out string error);
            LastError = error;
            return result;
        }

        /// <summary>
        /// Process grip shaping step.
        /// </summary>
        public bool ProcessGripShaping(double accuracy)
        {
            bool result = manager.ProcessGripShaping(accuracy, out string error);
            LastError = error;
            return result;
        }

        /// <summary>
        /// Process treatment step.
        /// </summary>
        public bool ProcessTreatment(double quality)
        {
            bool result = manager.ProcessTreatment(quality, out string error);
            LastError = error;
            return result;
        }

        /// <summary>
        /// Process functional reinforcing step.
        /// </summary>
        public bool ProcessFunctionalReinforcing(double integrity)
        {
            bool result = manager.ProcessFunctionalReinforcing(integrity, out string error);
            LastError = error;
            return result;
        }

        /// <summary>
        /// Process control reinforcing step.
        /// </summary>
        public bool ProcessControlReinforcing(double integrity)
        {
            bool result = manager.ProcessControlReinforcing(integrity, out string error);
            LastError = error;
            return result;
        }

        /// <summary>
        /// Process sharpening step (functional part only).
        /// </summary>
        public bool ProcessSharpening(double precision)
        {
            bool result = manager.ProcessSharpening(precision, out string error);
            LastError = error;
            return result;
        }

        /// <summary>
        /// Process assembly step.
        /// </summary>
        public bool ProcessAssembly()
        {
            bool result = manager.ProcessAssembly(out string error);
            LastError = error;
            return result;
        }

        /// <summary>
        /// Finalize and get result.
        /// </summary>
        public bool Finalize(out CraftResult result)
        {
            bool success = manager.Finalize(out result, out string error);
            LastError = error;
            return success;
        }

        /// <summary>
        /// Get all material IDs.
        /// </summary>
        public bool GetAllMaterialIds(out List<string> ids)
        {
            ids = manager.GetAllMaterialIds();
            LastError = null;
            return true;
        }

        /// <summary>
        /// Get all weapon IDs.
        /// </summary>
        public bool GetAllWeaponIds(out List<string> ids)
        {
            ids = manager.GetAllWeaponIds();
            LastError = null;
            return true;
        }

        /// <summary>
        /// Get material by ID.
        /// </summary>
        public bool GetMaterial(string materialId, out Material material)
        {
            bool result = manager.GetMaterial(materialId, out material, out string error);
            LastError = error;
            return result;
        }

        /// <summary>
        /// Get allowed processes for a material.
        /// </summary>
        public bool GetAllowedProcesses(string materialId, out List<string> allowedProcesses)
        {
            bool result = manager.GetAllowedProcesses(materialId, out allowedProcesses, out string error);
            LastError = error;
            return result;
        }

        /// <summary>
        /// Get weapon by ID.
        /// </summary>
        public bool GetWeapon(string weaponId, out Weapon weapon)
        {
            bool result = manager.GetWeapon(weaponId, out weapon, out string error);
            LastError = error;
            return result;
        }

        /// <summary>
        /// Get current session.
        /// </summary>
        public CraftSession GetCurrentSession()
        {
            return manager.GetCurrentSession();
        }

        /// <summary>
        /// Get material IDs available at the specified smith level.
        /// </summary>
        public bool GetMaterialIdsByLevel(int level, out List<string> ids)
        {
            ids = manager.GetMaterialIdsByLevel(level);
            LastError = null;
            return true;
        }

        /// <summary>
        /// Get weapon IDs available at the specified smith level.
        /// </summary>
        public bool GetWeaponIdsByLevel(int level, out List<string> ids)
        {
            ids = manager.GetWeaponIdsByLevel(level);
            LastError = null;
            return true;
        }

        /// <summary>
        /// Get materials available at the specified smith level.
        /// </summary>
        public bool GetMaterialsByLevel(int level, out List<Material> materials)
        {
            materials = manager.GetMaterialsByLevel(level);
            LastError = null;
            return true;
        }

        /// <summary>
        /// Get weapons available at the specified smith level.
        /// </summary>
        public bool GetWeaponsByLevel(int level, out List<Weapon> weapons)
        {
            weapons = manager.GetWeaponsByLevel(level);
            LastError = null;
            return true;
        }

        /// <summary>
        /// Get all quenching liquid IDs.
        /// </summary>
        public bool GetAllLiquidIds(out List<string> ids)
        {
            ids = manager.GetAllLiquidIds();
            LastError = null;
            return true;
        }

        /// <summary>
        /// Get all quenching additive IDs.
        /// </summary>
        public bool GetAllAdditiveIds(out List<string> ids)
        {
            ids = manager.GetAllAdditiveIds();
            LastError = null;
            return true;
        }

        /// <summary>
        /// Get quenching liquid by ID.
        /// </summary>
        public bool GetLiquid(string liquidId, out QuenchingLiquid liquid)
        {
            bool result = manager.GetLiquid(liquidId, out liquid, out string error);
            LastError = error;
            return result;
        }

        /// <summary>
        /// Get quenching additive by ID.
        /// </summary>
        public bool GetAdditive(string additiveId, out QuenchingAdditive additive)
        {
            bool result = manager.GetAdditive(additiveId, out additive, out string error);
            LastError = error;
            return result;
        }

        /// <summary>
        /// Get quenching liquids available at the specified smith level.
        /// </summary>
        public bool GetLiquidsByLevel(int level, out List<QuenchingLiquid> liquids)
        {
            liquids = manager.GetLiquidsByLevel(level);
            LastError = null;
            return true;
        }

        /// <summary>
        /// Get quenching additives available at the specified smith level.
        /// </summary>
        public bool GetAdditivesByLevel(int level, out List<QuenchingAdditive> additives)
        {
            additives = manager.GetAdditivesByLevel(level);
            LastError = null;
            return true;
        }
    }
}
