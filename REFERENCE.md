# Weaponsmith Reference Guide

A simple reference for all available weapons, materials, stats, and crafting options.

---

## Weapon Categories

**Sword**
- Functional Part: Blade
- Control Part: Handle

**Axe**
- Functional Part: Blade
- Control Part: Haft

**Dagger**
- Functional Part: Blade
- Control Part: Hilt

**Hammer**
- Functional Part: Head
- Control Part: Large Haft

**Shield**
- Functional Part: Boss
- Control Part: Backing

**Spear**
- Functional Part: Head
- Control Part: Haft

> **Note**: Every part affects stats independently!

---

## Weapon Stats

All weapons have the following stats:

- **Damage** - How much damage the weapon deals
- **Penetration** - Ability to pierce through armor
- **Attack Speed** - How fast you can attack
- **Stamina Cost** - Energy required per attack
- **Reach** - Attack range/distance
- **Stagger** - Ability to interrupt enemy actions
- **Crit Chance** - Chance for critical hit
- **Crit Multiplier** - Damage multiplier on critical hits
- **Durability** - How long the weapon lasts
- **Stability** - Resistance to being knocked back
- **Block Power** - Defensive capability
- **Mana Affinity** - Magical power/enchantment potential

---

## Materials

### Functional Part Materials
(Used for blades, heads, boss - the striking/functional part)

- **Stone** (Level 1-5)
- **Iron** (Level 1-5)
- **Steel** (Level 11-15)
- **Silver** (Level 16-20)
- **Gold** (Level 21-25)
- **Obsidian** (Level 26-35)
- **Mythril** (Level 26-35)
- **Adamant** (Level 36+)

### Control Part Materials
(Used for handles, hafts, hilts, backing - the grip/control part)

- **Wood** (Level 1-5)
- **Reinforced Wood** (Level 6-10)
- **Bone** (Level 6-10)
- **Iron** (Level 1-5)
- **Steel** (Level 11-15)
- **Silver** (Level 16-20)
- **Mythril** (Level 26-35)

---

## Weapon Classes

### Swords
- Machete
- Katana
- Rapier
- Longsword
- Shortsword
- Greatsword
- Scimitar
- Gladius

### Axes
- Hatchet
- Battle Axe
- War Axe
- Greataxe
- Throwing Axe

### Daggers
- Dirk
- Stiletto
- Parrying Dagger
- Main Gauche

### Hammers
- War Hammer
- Maul
- Mace
- Warhammer

### Shields
- Buckler
- Kite Shield
- Tower Shield
- Round Shield

### Spears
- Javelin
- Pike
- Lance
- Halberd

---

## Weapon Types

Each functional and control part can have a type modifier:

| Type | Effect | Trade-off |
|------|--------|-----------|
| **Heavy** | +Damage | −Speed |
| **Fast** | +Speed | −Damage |
| **Balanced** | No penalty | No bonus |
| **Magical** | Uses mana, enchants | - |
| **Cursed** | Strong but risky | Lower stability |
| **Blessed** | Anti-evil | - |
| **BrutalArmor** | Armor breaking | - |

---

## Purity System

Material purity affects quality and rarity:

- **60-75%** - Weak, unstable quality
- **75-90%** - Standard quality
- **90-100%** - Rarity bonus, higher quality

---

## Rarity Tiers

Weapons are assigned rarity based on overall crafting quality:

1. **Common** - Basic quality
2. **Uncommon** - Above average
3. **Rare** - High quality
4. **Epic** - Exceptional
5. **Legendary** - Masterwork
6. **Mythic** - Divine craftsmanship

---

## Weaponsmith Level Progression

Material availability unlocks as you level up:

| Level Range | Unlocked Materials |
|-------------|-------------------|
| **1-5** | Wood, Iron, Stone |
| **6-10** | Reinforced Wood, Bone |
| **11-15** | Steel |
| **16-20** | Silver |
| **21-25** | Gold |
| **26-35** | Mythril, Obsidian |
| **36+** | Adamant |

---

## Crafting Processes

Crafting follows these sequential steps:

1. **Selection** - Choose weapon category, class, materials, types
2. **Heating** - Heat materials to proper temperature (time/accuracy/offset)
3. **Shaping/Wielding** - Shape the weapon (accuracy-based)
4. **Quenching** - Cool the weapon (water, oil, dragon blood, etc.)
5. **Assembly** - Combine functional and control parts (type mismatch penalty!)
6. **Sharpening/Polishing** - Final refinement (accuracy-based)
7. **Finalization** - Complete the weapon

---

## Craft Session States

Track the current state of crafting:

- **None** - No active session
- **PartsSelected** - Materials and types chosen
- **Heated** - Heating phase complete
- **Shaped** - Shaping phase complete
- **Assembled** - Parts assembled together
- **Sharpened** - Final sharpening complete
- **Finalized** - Weapon crafting complete

---

## Core Functions

### Initialize
```
Initialize(smithLevel)
```
Create a new forgesmith with starting level.

### Update Level
```
UpdateLevel(increment)
```
Increase smith level by specified amount.

### Start Crafting
```
StartCraft()
```
Begin a new weapon crafting session.

### Start Upgrade
```
StartUpgrade(existingWeapon, partToReplace)
```
Begin upgrading an existing weapon by replacing one part.

### Select Materials
```
SelectFunctionalMaterial(material, purity)
SelectControlMaterial(material, purity)
```
Choose materials and their purity for each part.

### Select Types
```
SelectFunctionalType(type)
SelectControlType(type)
```
Choose type modifiers for each part.

### Run Processes
```
RunHeatingProcess(temperatureOffset, duration)
RunShapingProcess(accuracy)
RunQuenchingProcess(quenchingMaterial, accuracy)
RunTemperingProcess(control)
RunGripShapingProcess(accuracy)
RunTreatmentProcess(quality)
RunReinforcingProcess(integrity)
RunAssemblyProcess()
RunSharpeningProcess(accuracy)
```
Execute each crafting process with various parameters.

### Finalize
```
FinalizeCraft()
```
Complete the crafting and receive the finished weapon.

---

## Output Data

When crafting finishes, you receive:

- **Weapon ID** - Unique identifier
- **Weapon Name** - Generated name (e.g., "Divine Mythril Katana")
- **Category** - Sword, Axe, Dagger, etc.
- **Class** - Katana, Longsword, Battle Axe, etc.
- **Functional Type** - Heavy, Fast, Balanced, etc.
- **Control Type** - Heavy, Fast, Balanced, etc.
- **Functional Material** - Material used for blade/head
- **Control Material** - Material used for handle/haft
- **Functional Purity** - Purity percentage of functional part
- **Control Purity** - Purity percentage of control part
- **Rarity** - Common through Mythic
- **Stats** - All 12 weapon stats with final values
- **Effects** - Special effects from materials/types
- **Quality Score** - Overall crafting quality (0-100%)

---

## Data Structure Overview

### Weapon Data
```
Weapon {
  id
  category (Sword, Axe, Dagger, etc.)
  class (Katana, Longsword, etc.)
  functionalMaterials[] (allowed materials)
  controlMaterials[] (allowed materials)
  statMultipliers[] (0.0 - 2.0)
  smithLevelRequired
  effects[]
}
```

### Material Data
```
Material {
  id
  name
  baseStats[] (damage, penetration, etc.)
  effects[]
  idealTemperature
  smithLevelRequired
  isFunctional (can be used for blade/head)
  isControl (can be used for handle/haft)
}
```

### Weapon Type Data
```
WeaponType {
  id (Heavy, Fast, Balanced, etc.)
  statModifiers[] (multipliers for each stat)
}
```

### Craft Result
```
CraftResult {
  weaponId
  name
  category
  class
  functionalMaterial
  controlMaterial
  functionalType
  controlType
  functionalPurity
  controlPurity
  rarity
  qualityScore
  finalStats[]
  effects[]
}
```

---

## Usage Example

```csharp
// Create a smith
var smith = new Forgesmith(smithLevel: 20);

// Start crafting
var session = smith.StartCraft();

// Select weapon and materials
session.SelectFunctionalMaterial("Steel", purity: 0.95);
session.SelectControlMaterial("ReinforcedWood", purity: 0.88);
session.SelectFunctionalType(WeaponType.Fast);
session.SelectControlType(WeaponType.Balanced);

// Run crafting processes
session.RunHeatingProcess(temperatureOffset: 5, duration: 120);
session.RunShapingProcess(accuracy: 0.92);
session.RunQuenchingProcess("Oil", accuracy: 0.89);
session.RunAssemblyProcess();
session.RunSharpeningProcess(accuracy: 0.94);

// Finalize and get result
var weapon = session.FinalizeCraft();

// Upgrade later
var upgradeSession = smith.StartUpgrade(weapon, PartType.Functional);
upgradeSession.SelectFunctionalMaterial("Mythril", purity: 0.96);
// ... run processes ...
var upgradedWeapon = upgradeSession.FinalizeCraft();
```

---

## Quick Reference

**Best Practices:**
- Higher purity = better quality = higher rarity
- Match functional and control types to avoid assembly penalty
- Higher smith level = bonus to all stats
- Each process affects different stats - aim for high accuracy
- Functional materials primarily affect damage/penetration
- Control materials primarily affect speed/stamina/stability

**Stat Priorities by Weapon:**
- **Swords**: Balanced damage and speed
- **Axes**: High damage and stagger
- **Daggers**: High speed and crit chance
- **Hammers**: Maximum stagger and armor breaking
- **Shields**: High block power and durability
- **Spears**: High reach and penetration
