using System;
using System.Reflection;
using Kingmaker.Blueprints;
using Kingmaker.Blueprints.Items;
using Kingmaker.Blueprints.Items.Equipment;
using UnityEngine;

namespace CraftingSystem
{
    public static class CustomItemBuilder
    {
        public static void BuildBlankAccessories()
        {
            try
            {
                Main.ModEntry.Logger.Log("[CustomItemBuilder] Initializing blank accessories creation...");

                // Template GUIDs:
                // Belt: Belt of Incredible Dexterity +2: "b6af4c1834999e74497b41588d1071cd"
                // Gloves: Gloves of Dexterity +2: "6555965e6540c3b48b9a352214ecba41"
                // Goggles/Glasses: Eyes of the Eagle: "f780cd67dd4e4bce9044d8ebc550cf65"

                var templateBelt = ResourcesLibrary.TryGetBlueprint<BlueprintItemEquipmentBelt>(BlueprintGuid.Parse("b6af4c1834999e74497b41588d1071cd"));
                var templateGloves = ResourcesLibrary.TryGetBlueprint<BlueprintItemEquipmentGloves>(BlueprintGuid.Parse("6555965e6540c3b48b9a352214ecba41"));
                var templateGlasses = ResourcesLibrary.TryGetBlueprint<BlueprintItemEquipmentGlasses>(BlueprintGuid.Parse("f780cd67dd4e4bce9044d8ebc550cf65"));

                if (templateBelt == null) Main.ModEntry.Logger.Error("[CustomItemBuilder] Failed to find template belt b6af4c1834999e74497b41588d1071cd.");
                if (templateGloves == null) Main.ModEntry.Logger.Error("[CustomItemBuilder] Failed to find template gloves 6555965e6540c3b48b9a352214ecba41.");
                if (templateGlasses == null) Main.ModEntry.Logger.Error("[CustomItemBuilder] Failed to find template glasses f780cd67dd4e4bce9044d8ebc550cf65.");

                if (templateBelt != null)
                {
                    CloneSimpleAccessory(
                        templateBelt,
                        "c0010000000000000000000000000001",
                        "BlankBeltItem",
                        "ui_item_blank_belt_name",
                        "Simple Belt",
                        "ui_item_blank_belt_desc",
                        "A simple, non-magical leather belt, ready for custom enchantments."
                    );
                }

                if (templateGloves != null)
                {
                    CloneSimpleAccessory(
                        templateGloves,
                        "c0010000000000000000000000000002",
                        "BlankGlovesItem",
                        "ui_item_blank_gloves_name",
                        "Simple Gloves",
                        "ui_item_blank_gloves_desc",
                        "Simple, non-magical leather gloves, ready for custom enchantments."
                    );
                }

                if (templateGlasses != null)
                {
                    CloneSimpleAccessory(
                        templateGlasses,
                        "c0010000000000000000000000000003",
                        "BlankGlassesItem",
                        "ui_item_blank_glasses_name",
                        "Simple Goggles",
                        "ui_item_blank_glasses_desc",
                        "Simple, non-magical lenses, ready for custom enchantments."
                    );
                }

                Main.ModEntry.Logger.Log("[CustomItemBuilder] Blank accessories creation completed successfully.");
            }
            catch (Exception ex)
            {
                Main.ModEntry.Logger.Error($"[CustomItemBuilder] Exception during blank accessories registration: {ex}");
            }
        }

        private static T CloneSimpleAccessory<T>(
            T template,
            string newGuid,
            string name,
            string displayNameKey,
            string defaultDisplayName,
            string descKey,
            string defaultDesc) where T : BlueprintItemEquipmentSimple, new()
        {
            var bp = Helpers.CreateBlueprint<T>(newGuid, name);

            var itemType = typeof(BlueprintItem);
            var equipSimpleType = typeof(BlueprintItemEquipmentSimple);
            var equipType = typeof(BlueprintItemEquipment);

            // Copy fields from BlueprintItem
            CopyFieldOrLog(itemType, "m_Icon", template, bp, name);

            CopyFieldOrLog(itemType, "m_Weight", template, bp, name);

            CopyFieldOrLog(itemType, "m_InventoryPutSound", template, bp, name);

            CopyFieldOrLog(itemType, "m_InventoryTakeSound", template, bp, name);

            // Copy fields from BlueprintItemEquipmentSimple
            CopyFieldOrLog(equipSimpleType, "m_InventoryEquipSound", template, bp, name);

            // Clear enchantments
            CustomEnchantmentsBuilder.SetFieldOrLog(equipSimpleType, "m_Enchantments", bp, new BlueprintEquipmentEnchantmentReference[0], blueprintName: name);

            // Copy fields from BlueprintItemEquipment
            CopyFieldOrLog(equipType, "m_EquipmentEntity", template, bp, name);

            CopyFieldOrLog(equipType, "m_EquipmentEntityAlternatives", template, bp, name);

            CopyFieldOrLog(equipType, "m_ForcedRampColorPresetIndex", template, bp, name);

            // Set custom properties
            CustomEnchantmentsBuilder.SetFieldOrLog(itemType, "m_Cost", bp, 50, blueprintName: name); // 50 gold

            CustomEnchantmentsBuilder.SetFieldOrLog(itemType, "m_DisplayNameText", bp, Helpers.CreateString(displayNameKey, defaultDisplayName), blueprintName: name);

            CustomEnchantmentsBuilder.SetFieldOrLog(itemType, "m_DescriptionText", bp, Helpers.CreateString(descKey, defaultDesc), blueprintName: name);

            // Register in the cache
            ResourcesLibrary.BlueprintsCache.AddCachedBlueprint(bp.AssetGuid, bp);

            Main.ModEntry.Logger.Log($"[CustomItemBuilder] Cloned blank accessory '{name}' (GUID: {newGuid}) from template '{template.name}'.");

            return bp;
        }

        // Copies one field of the template onto the clone; a missing field is logged as an explicit error
        // ([CUSTOM_ENCHANTS]) instead of being skipped in silence.
        private static void CopyFieldOrLog(Type type, string fieldName, object template, object target, string blueprintName)
        {
            var field = CustomEnchantmentsBuilder.GetFieldOrLog(type, fieldName, target, blueprintName: blueprintName);
            if (field != null) field.SetValue(target, field.GetValue(template));
        }
    }
}
