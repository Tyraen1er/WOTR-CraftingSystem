# Wilcer Workshop \- Crafting System

Wilcer Workshop is an immersive crafting, enchantment and item customization system for Pathfinder: Wrath of the Righteous. This mod bridges the gap between the CRPG and the original Pathfinder 1st Edition tabletop rules, turning Wilcer Garms from a simple vendor into a master artisan capable of tailoring your equipment to your exact needs.

Languages : English, French, Russian, Simplified Chinese
---

## **Key Features**

Hybrid Enchantment System

* **Universal Compatibility:** The mod automatically scans the game's blueprint index to detect all available enchantments, including those from DLCs and other installed mods.  
* **Intelligent Upgrades:** The system recognizes enchantment tiers (such as Enhancement bonuses or Energy Resistances). When upgrading an item, you are only charged the price difference between the current rank and the new one.  
* **Manual Overrides:** Users can manually add external enchantments via GUID or adjust specific properties—such as gold costs, point values, crafting duration, slot restrictions, and epic status—within the provided configuration files.

Custom Enchantments

* **Spells on Equipment:** Infuse accessories (rings, belts, amulets, boots, gloves, goggles) with any spell detected in your game, and set the charges per day (1 to 5), caster level (up to 20), spell level (0 to 9), and save DC (10 to 40).  
* **Tabletop Pricing:** Spell Level \* Caster Level \* 1,800 \* Charges / 5 gp.  
* **More Families:** Energy resistance, weapon enhancement (+1 to +10), physical and mental ability scores, saving throws, armor class, skill bonuses, extra energy damage dice on a weapon (+1d6 to +5d6), and spell DC.

Consumables Workshop

* **Scrolls, Potions, and Wands:** Dedicated workshops using the official Pathfinder 1e formulas. Scrolls: 25 \* Spell Level \* Caster Level gp (minimum 13 gp). Potions: 50 \* Spell Level \* Caster Level gp (minimum 25 gp). Wands (50 charges): 375 \* Spell Level \* Caster Level gp.  
* **Caster Level Rules:** Caster levels follow the wizard and cleric minimum level rules (for example, Spell Level \* 2 - 1).  
* **Metamagic Rods:** Craft your own lesser, normal, or greater rods.

Item Management

* **One Stop Shop:** Buy weapons (from +0 to +5), armors, shields, and blank accessories (50 gp each) straight from the workshop, then enchant them on the spot.  
* **Full Customization:** Rename your equipment to fit your character's journey, write your own description, and pick any icon. An automatic name generator suggests titles based on the item's current magical properties.  
* **Enchantment Removal:** Strip custom enchantments from your items for free via the "Applied Enchantments" interface. Enchantments that are part of the base item cannot be removed.  
* **Time-based Crafting:** By default, crafting takes 1 day per 1,000 gp of work (minimum 1 day) and progresses whenever you open or interact with the workshop. For players who prefer a faster pace, an "Instant Crafting" toggle is available in the settings.

Authenticity and Balance (Pathfinder 1e Rules)  
The mod dynamically calculates costs based on official TTRPG formulas to maintain game balance:

* **Weapons:** (Bonus squared) \* 2,000 gp.  
* **Armor and Shields:** (Bonus squared) \* 1,000 gp.  
* **Wondrous Items:** Standardized formulas with customizable factors.  
* **Slot Penalties:** A 50% surcharge is applied if an enchantment is placed on a non-traditional item type (e.g., adding a stat boost to a ring instead of a belt).  
* **Multiple Capacities:** Adding new effects to a wondrous item that already possesses magical properties increases the cost of the new effect by 50%, following tabletop logic.  
* **Epic Scaling:** High-level enchantments marked as "Epic" trigger a x10 cost multiplier to reflect their immense power.

---

## **Installation and Usage**

1. **Installation:** Use **ModFinder** to install the mod, or install the archive with **Unity Mod Manager** as usual.  
2. **Access:** Speak to **Wilcer Garms** in the War Camp or Drezen to open the workshop interface. In Act 4, you can talk to the NPC of the **Mage Tower**. You can also open the workshop at any time from the **UMM** menu or with a hotkey set in the mod's **UMM** panel.  
3. **Configuration:** In game, the **Cheats** button of the workshop window opens the settings: cost multiplier, instant crafting, Pathfinder rules toggles, slot and epic penalties, bonus limits. In **UMM**, the mod's panel sets the hotkeys and the window scale and size.

> **Warning:** This mod modifies item data. Once a save file has used these crafting features, the mod cannot be safely uninstalled without potentially breaking that specific save.  

---

## **FAQ**

* **Can I install it in the middle of a playthrough?** Yes, on any save. From your first workshop dialogue onward, the save depends on the mod, even before you craft anything.  
* **Do I need .NET to play?** No. The mod only needs Unity Mod Manager. The .NET Desktop Runtime 8.0 that ModFinder asks for is ModFinder's own requirement, not the mod's.  
* **An equipped item does not show up in the workshop.** The hand-over window only lists items from your shared inventory. Unequip the item first, hand it over, then open the enchantment menu.  
* **The workshop window is too large for my screen.** In the mod's **UMM** panel, block "Positionnement & Dimensions IMGUI": lower the "Scale Modifier" slider, or "IMGUI Window Width" and "IMGUI Window Height". "Reset" brings the scale back to 1.00x.  
* **Renaming does not work.** The "Dynamic Item Naming" tweak of Tabletop Tweaks Base rewrites the names of weapons and armors and can override yours. Disable it, then restart the game if the names do not update.

---

## **Requirements and Compatibility**

* Requires the latest version of **Unity Mod Manager**.  
* Compatible with major mods (like ToyBox) and custom enchantment packs: the enchantments they add are detected automatically.

---

## **Reporting Issues**

* Please use the **Bugs** tab and attach your **Player.log** along with your mod list: logs help a lot.

---

## **Credits**

* **Cabarius:** For the scanner logic and the renaming system utilized from ToyBox.  
* **Paladingineer:** For the Woljif Romance Mod, which provided the framework for the dialogue management system.  
* **Tyrtyt21:** For the help with bug reports, the Russian translation, and feature suggestions.  
* **NoFires:** For the Simplified Chinese translation and the localization fixes.  
* **tommas666:** For the detailed Spellstrike report and fix proposal.  
* And everyone who reports bugs and answers questions on the **Posts** page.

---

Github: [https\://github.com/Tyraen1er/WOTR-CraftingSystem](https://github.com/Tyraen1er/WOTR-CraftingSystem)   
