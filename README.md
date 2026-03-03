# Weaponsmith Core

A comprehensive weapon crafting simulation system for Unity, featuring material blending, process simulation, quality calculation, and rarity determination.

## Features

- **Pure ScriptableObject Architecture**: All data stored as Unity ScriptableObjects
- **Single Namespace API**: Only `using Weaponsmith.Core;` required
- **Instance-Based**: Create multiple smiths with different levels
- **Inspector-Friendly**: Configure all data in Unity Inspector
- **No Exceptions**: All methods return bool, check `LastError` on failure
- **Dual Material System**: Functional (blade) and Control (handle) materials
- **Process Simulation**: Heat, Shaping, Quenching, Tempering, and more
- **Quenching System**: Multiple liquids and additives with unique effects
- **Weapon Upgrades**: Replace individual parts while preserving others
- **Rarity Calculation**: Automatic rarity determination based on crafting quality
- **Hot-Reload Support**: Changes to ScriptableObjects reflected immediately in Editor

## Installation

1. Add the package via Unity Package Manager:
   - **Git URL**: `https://github.com/NahiyanSamit/weaponsmith.git`
   - **Local**: Add from disk via Package Manager UI

2. Create 17 ScriptableObject data assets: `Assets > Create > Weaponsmith > Data`
   - Materials
   - Weapons
   - Weapon Types
   - Blend Weights
   - Rarities
   - Smith Level Bonus
   - Rarity Prefixes
   - Quenching Liquids
   - Quenching Additives
   - Penalty Heat
   - Penalty Shaping
   - Penalty Quenching
   - Penalty Tempering
   - Penalty Grip Shaping
   - Penalty Treatment
   - Penalty Reinforcing
   - Penalty Sharpening

3. Populate each asset with your game data in the Inspector

4. Create config: `Assets > Create > Weaponsmith > Config`

5. Assign all 17 ScriptableObjects to the config

6. Use in your scripts:

```csharp
using Weaponsmith.Core;
using UnityEngine;

public class CraftingManager : MonoBehaviour
{
    [SerializeField] private WeaponsmithConfig config;
    
    void Start()
    {
        Forgesmith smith = config.CreateForgesmith(level: 5);
        
        // Start crafting
        smith.StartCraft("longsword");
        smith.SelectFunctionalMaterial("Steel");
        smith.SelectControlMaterial("Leather");
        
        // Execute crafting processes
        smith.ProcessHeat(2.5);
        smith.ProcessShaping(0.95);
        smith.ProcessQuenching(0.90, "Oil");
        smith.ProcessTempering(0.88);
        smith.ProcessGripShaping(0.92);
        smith.ProcessTreatment(0.85);
        smith.ProcessFunctionalReinforcing(0.90);
        smith.ProcessControlReinforcing(0.87);
        smith.ProcessAssembly();
        smith.ProcessSharpening(0.93);
        
        // Get result
        if (smith.Finalize(out CraftResult result))
        {
            Debug.Log($"Crafted: {result.DisplayName}");
        }
    }
}
```

**📖 [Full Unity Setup Guide](Documentation~/UNITY_SETUP.md)**  
**⚡ [Quick Reference](Documentation~/QuickReference.md)**  
**📝 [Example Script](Samples~/SimpleCraftingExample.cs)**

## Quick Start

```csharp
using Weaponsmith.Core;
using UnityEngine;

public class QuickStartExample : MonoBehaviour
{
    [SerializeField] private WeaponsmithConfig config;

    void Start()
    {
        // Create a smith with level 5
        Forgesmith smith = config.CreateForgesmith(level: 5);

        // Start crafting a longsword
        smith.StartCraft("longsword");

        // Select materials
        smith.SelectFunctionalMaterial("steel");
        smith.SelectControlMaterial("leather");

        // Process steps
        smith.ProcessHeat(percentDeviation: 2.5);
        smith.ProcessShaping(accuracy: 0.95);
        smith.ProcessQuenching(accuracy: 0.90, liquidId: "Oil", additiveId: "Carbon");
        smith.ProcessTempering(control: 0.88);
        smith.ProcessGripShaping(accuracy: 0.92);
        smith.ProcessTreatment(quality: 0.85);
        smith.ProcessFunctionalReinforcing(integrity: 0.90);
        smith.ProcessControlReinforcing(integrity: 0.87);
        smith.ProcessAssembly();
        smith.ProcessSharpening(precision: 0.93);

        // Finalize and get result
        if (smith.Finalize(out CraftResult result))
        {
            Debug.Log($"Weapon: {result.WeaponId}");
            Debug.Log($"Quality: {result.QualityScore:P0}");
            Debug.Log($"Rarity: {result.Rarity.Name} (Tier {result.Rarity.Tier})");
            Debug.Log($"Damage: {result.FinalStats.Damage}");
            Debug.Log($"Durability: {result.FinalStats.Durability}");
        }
        else
        {
            Debug.LogError($"Error: {smith.LastError}");
        }
    }
}
```

## API Overview

### Creating a Smith

```csharp
[SerializeField] private WeaponsmithConfig config;

Forgesmith smith = config.CreateForgesmith(level: 5);
smith.UpdateLevel(10); // Change level later
int currentLevel = smith.GetLevel(); // Get current level
```

### Session Management

```csharp
using Weaponsmith.Core.Enum;

// New weapon crafting
smith.StartCraft("longsword");
smith.SelectFunctionalMaterial("steel");
smith.SelectControlMaterial("wood");

// Or upgrade an existing weapon by replacing one part
smith.StartUpgrade(existingWeapon, PartType.Functional); // Replace blade
smith.SelectFunctionalMaterial("damascus_steel");
// Control part (handle) is preserved from existingWeapon
```

### Process Methods

- `ProcessHeat(double percentDeviation)` - Temperature control (0-100% deviation)
- `ProcessShaping(double accuracy)` - Shape the blade (0.0-1.0)
- `ProcessQuenching(double accuracy, string liquidId, string additiveId = "None")` - Rapid cooling with liquid and optional additive
- `ProcessTempering(double control)` - Stress relief (0.0-1.0)
- `ProcessGripShaping(double accuracy)` - Shape the handle (0.0-1.0)
- `ProcessTreatment(double quality)` - Surface treatment (0.0-1.0)
- `ProcessFunctionalReinforcing(double integrity)` - Strengthen blade (0.0-1.0)
- `ProcessControlReinforcing(double integrity)` - Strengthen handle (0.0-1.0)
- `ProcessSharpening(double precision)` - Sharpen edge (0.0-1.0)
- `ProcessAssembly()` - Combine parts

### Query Methods

```csharp
// Get all IDs
smith.GetAllMaterialIds(out List<string> ids);
smith.GetAllWeaponIds(out List<string> ids);
smith.GetAllLiquidIds(out List<string> liquidIds);
smith.GetAllAdditiveIds(out List<string> additiveIds);

// Get by level
smith.GetMaterialIdsByLevel(5, out List<string> ids);
smith.GetWeaponIdsByLevel(5, out List<string> ids);
smith.GetMaterialsByLevel(5, out List<Material> materials);
smith.GetWeaponsByLevel(5, out List<Weapon> weapons);
smith.GetLiquidsByLevel(5, out List<QuenchingLiquid> liquids);
smith.GetAdditivesByLevel(5, out List<QuenchingAdditive> additives);

// Get specific items
smith.GetMaterial("steel", out Material material);
smith.GetWeapon("longsword", out Weapon weapon);
smith.GetLiquid("Oil", out QuenchingLiquid liquid);
smith.GetAdditive("Carbon", out QuenchingAdditive additive);
smith.GetAllowedProcesses("steel", out List<string> processes);

// Get current session
CraftSession session = smith.GetCurrentSession();
```

### Finalization

```csharp
if (smith.Finalize(out CraftResult result))
{
    // result.FinalStats - Calculated weapon statistics
    // result.QualityScore - 0.0 to 1.0 quality rating
    // result.Rarity - Determined rarity (Common to Mythic)
    // result.ProcessResults - Individual process outcomes
    // result.FunctionalPartStats - Stats from blade
    // result.ControlPartStats - Stats from handle
}
else
{
    Debug.LogError($"Crafting failed: {smith.LastError}");
}
```

## Weapon Upgrades

Replace individual weapon parts while preserving the others:

```csharp
using Weaponsmith.Core.Enum;

// Upgrade the blade (functional part)
smith.StartUpgrade(existingWeapon, PartType.Functional);
smith.SelectFunctionalMaterial("Steel");

// Run only functional processes
smith.ProcessHeat(0.95);
smith.ProcessShaping(0.92);
smith.ProcessQuenching(0.90, "Oil");
smith.ProcessTempering(0.93);
smith.ProcessFunctionalReinforcing(0.88);
smith.ProcessSharpening(0.94);
smith.ProcessAssembly();

smith.Finalize(out CraftResult upgradedWeapon);
// upgradedWeapon has new blade stats, preserved handle stats

// Or upgrade the handle (control part)
smith.StartUpgrade(existingWeapon, PartType.Control);
smith.SelectControlMaterial("ReinforcedWood");

// Run only control processes
smith.ProcessGripShaping(0.91);
smith.ProcessTreatment(0.89);
smith.ProcessControlReinforcing(0.90);
smith.ProcessAssembly();

smith.Finalize(out CraftResult upgradedWeapon);
// upgradedWeapon has preserved blade stats, new handle stats
```

**Benefits:**
- **Targeted Improvements**: Replace worn or damaged parts without full recraft
- **Cost Effective**: Keep expensive parts, replace only what's needed
- **Iterative Enhancement**: Upgrade weapons progressively over time
- **Stat Tracking**: `FunctionalPartStats` and `ControlPartStats` tracked separately

## Rarity System

Quality Score determines rarity:

| Rarity | Threshold | Tier |
|--------|-----------|------|
| Common | 0% | 1 |
| Uncommon | 70% | 2 |
| Rare | 80% | 3 |
| Epic | 86% | 4 |
| Legendary | 92% | 5 |
| Mythic | 97% | 6 |

## Quenching System

Quenching uses different liquids and optional additives for unique effects:

```csharp
// Available quenching methods
smith.ProcessQuenching(0.90, "Water");              // Water only
smith.ProcessQuenching(0.90, "Oil", "Carbon");      // Oil with carbon additive
smith.ProcessQuenching(0.90, "Brine", "None");      // Brine, no additive

// Query available quenching options
smith.GetAllLiquidIds(out List<string> liquids);
smith.GetAllAdditiveIds(out List<string> additives);

// Get by level
smith.GetLiquidsByLevel(5, out List<QuenchingLiquid> availableLiquids);
smith.GetAdditivesByLevel(5, out List<QuenchingAdditive> availableAdditives);

// Get specific quenching data
smith.GetLiquid("Oil", out QuenchingLiquid liquid);
smith.GetAdditive("Carbon", out QuenchingAdditive additive);
```

**Quenching affects:**
- Cooling rate and uniformity
- Final hardness and durability
- Brittleness vs flexibility balance
- Statistical modifiers applied to the weapon

## Data Configuration

All crafting data is stored as ScriptableObjects:

1. **Create Data Assets**: `Assets > Create > Weaponsmith > Data`
   - Materials
   - Weapons
   - Weapon Types
   - Blend Weights
   - Rarities
   - Smith Level Bonus
   - Rarity Prefixes
   - Quenching Liquids
   - Quenching Additives
   - Penalty Heat
   - Penalty Shaping
   - Penalty Quenching
   - Penalty Tempering
   - Penalty Grip Shaping
   - Penalty Treatment
   - Penalty Reinforcing
   - Penalty Sharpening

2. **Configure in Inspector**: Edit values directly in Unity Inspector

3. **Assign to Config**: Create a WeaponsmithConfig (`Assets > Create > Weaponsmith > Config`) and assign all 17 data assets

**Benefits:**
- No JSON parsing overhead
- Type-safe editing in Inspector
- Hot-reload support in Editor
- Version control friendly
- Unity-native workflow


## Requirements

- Unity 6000.1 or later
- Newtonsoft Json (Unity.Nuget.Newtonsoft-Json)

## License

MIT License - See LICENSE file for details

## Architecture

- **Forgesmith** - Public API gateway (minimal, clean)
- **DataManager** - Internal data loading and caching
- **DataLoader** - Internal JSON file reader
- **CraftManager** - Internal session management
- **CraftEngine** - Internal calculation engine

Users only interact with `Forgesmith` class. All internal complexity is hidden.
