using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Kingmaker.Blueprints;
using Kingmaker.Blueprints.Items.Ecnchantments;
using Kingmaker.Blueprints.Facts;
using Kingmaker.Modding;
using Kingmaker.UnitLogic.FactLogic;
using Kingmaker.UnitLogic.Buffs.Blueprints;
using Kingmaker.UnitLogic.Mechanics.Components;
using Kingmaker.UnitLogic.Mechanics;
using Kingmaker.Designers.Mechanics.Facts;
using Kingmaker.Designers.EventConditionActionSystem.Actions;
using Kingmaker.Designers.Mechanics.EquipmentEnchants;
using Kingmaker.UnitLogic.Abilities.Blueprints;
using Kingmaker.UnitLogic.Abilities.Components;
using Kingmaker.UnitLogic.Abilities.Components.TargetCheckers;
using Kingmaker.ElementsSystem;
using Kingmaker.UnitLogic.Alignments;
using Kingmaker.UnitLogic.Mechanics.Actions;
using Kingmaker.Utility;
using Kingmaker.Localization;
using Kingmaker.EntitySystem.Stats;
using Kingmaker.Blueprints.Classes;
using Kingmaker.Blueprints.Classes.Spells;
using Kingmaker.Blueprints.Items;
using Kingmaker.Blueprints.Items.Equipment;
using Kingmaker.Blueprints.Items.Components;
using Kingmaker.UnitLogic.ActivatableAbilities;
using Kingmaker.UnitLogic.ActivatableAbilities.Restrictions;
using Kingmaker.UI.GenericSlot;
using UnityEngine;
using System.Security.Cryptography;
using System.Text;

namespace CraftingSystem
{
    // ... rest of the file ...
    // --- Phase 2.A : ContractResolver for Private Fields ---
    public class OwlcatContractResolver : DefaultContractResolver
    {
        protected override IList<JsonProperty> CreateProperties(Type type, MemberSerialization memberSerialization)
        {
            var props = type.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
                            .Select(f => base.CreateProperty(f, memberSerialization))
                            .ToList();

            foreach (var p in props)
            {
                p.Writable = true;
                p.Readable = true;
            }
            return props;
        }


        // --- Configuration spéciale pour les objets Owlcat/Unity ---
        protected override JsonObjectContract CreateObjectContract(Type objectType)
        {
            var contract = base.CreateObjectContract(objectType);

            // Gestion de l'instanciation pour les classes sans constructeur public par défaut
            if (contract.DefaultCreator == null && !objectType.IsAbstract && !objectType.IsInterface)
            {
                if (typeof(ScriptableObject).IsAssignableFrom(objectType))
                {
                    contract.DefaultCreator = () => ScriptableObject.CreateInstance(objectType);
                }
                else
                {
                    contract.DefaultCreator = () =>
                    {
                        try
                        {
                            // On tente d'abord un constructeur non-public
                            return Activator.CreateInstance(objectType, true);
                        }
                        catch
                        {
                            // En dernier recours, on crée l'objet sans appeler de constructeur
                            return System.Runtime.Serialization.FormatterServices.GetUninitializedObject(objectType);
                        }
                    };
                }
            }

            // SÉCURITÉ : Désactiver les callbacks de désérialisation d'Owlcat qui plantent
            // car ils accèdent à des systèmes non encore initialisés (comme le LocalizationManager).
            if (typeof(BlueprintComponent).IsAssignableFrom(objectType))
            {
                contract.OnDeserializedCallbacks.Clear();
            }

            return contract;
        }
    }

    // --- Phase 2.C : BlueprintReferenceConverter ---
    public class BlueprintReferenceConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType) => typeof(BlueprintReferenceBase).IsAssignableFrom(objectType);

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            try
            {
                if (reader.TokenType == JsonToken.Null) return null;
                string guidString = reader.Value as string;
                if (string.IsNullOrEmpty(guidString)) return null;

                if (guidString.StartsWith("!bp_")) guidString = guidString.Substring(4);

                var reference = Activator.CreateInstance(objectType) as BlueprintReferenceBase;
                if (reference == null)
                {
                    // Main.ModEntry.Logger.Warning($"[DEBUG_REF] Activator.CreateInstance returned null for {objectType.Name}");
                    return null;
                }

                var guid = BlueprintGuid.Parse(guidString);

                // Important : on doit remplir à la fois le champ 'guid' (string) et 'deserializedGuid' (BlueprintGuid)
                reference.ReadGuidFromGuid(guid);

                CustomEnchantmentsBuilder.SetFieldOrLog(typeof(BlueprintReferenceBase), "guid", reference, guid.ToString(), blueprintName: guidString);

                return reference;
            }
            catch (Exception)
            {
                // Main.ModEntry.Logger.Error($"[DEBUG_REF] Error reading reference {objectType.Name}");
                return null;
            }
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            var reference = value as BlueprintReferenceBase;
            if (reference == null || reference.IsEmpty()) writer.WriteNull();
            else writer.WriteValue($"!bp_{reference.deserializedGuid}");
        }
    }

    // --- Data Classes for JSON ---
    public class EnumOverrideData : LocalizedText
    {
        public int? MaxNotEpic;
        public int? PriceFactor;
        public List<string> Slots;
        public string PointCostFormula;
        public int? Value;
        public int? MaskValue;
        public string Source; // Surcharge de la source de l'enchantement pour cette valeur d'énumération
    }

    public class DynamicParam
    {
        public string Name;
        public string Label;
        
        [JsonProperty("Type")]
        private string _type;
        public string Type 
        { 
            get => !string.IsNullOrEmpty(_type) ? _type : (!string.IsNullOrEmpty(EnumTypeName) ? "Enum" : "Slider");
            set => _type = value; 
        }

        public string EnumTypeName; // Pour Type == Enum
        public object Min = 1; // Pour Type == Slider (peut être int ou string formule)
        public object Max = 100; // Pour Type == Slider (peut être int ou string formule)
        public int Step = 1;
        public List<string> EnumOnly = null; // Optionnel : ne garder que ces valeurs d'enum
        public List<string> EnumExclude = null; // Optionnel : exclure ces valeurs d'enum
        public Dictionary<string, object> EnumOverrides = null; // Optionnel : surcharger le texte affiché (localisable) ou données groupées
        public Dictionary<string, int> EnumThresholdOverrides = null; // Optionnel : surcharger MaxNotEpic selon la valeur choisie (Legacy)
        public object DefaultValue = null; // Optionnel : valeur pré-sélectionnée par défaut (int ou string)

        // Cible pour l'injection
        public int ComponentIndex;
        public string FieldName; // ex: "Type", "Value.Value"

        public int GetMin(Dictionary<string, double> variables)
        {
            if (Min == null) return 1;
            if (Min is string str)
            {
                string formula = str.StartsWith("=") ? str.Substring(1) : str;
                return FormulaEvaluator.EvaluateInt(formula, variables);
            }
            try
            {
                return Convert.ToInt32(Min);
            }
            catch
            {
                return 1;
            }
        }

        public int GetMax(Dictionary<string, double> variables)
        {
            if (Max == null) return 100;
            if (Max is string str)
            {
                string formula = str.StartsWith("=") ? str.Substring(1) : str;
                return FormulaEvaluator.EvaluateInt(formula, variables);
            }
            try
            {
                return Convert.ToInt32(Max);
            }
            catch
            {
                return 100;
            }
        }

        public object GetDefaultValue(Dictionary<string, double> variables)
        {
            if (DefaultValue == null) return GetMin(variables);
            if (DefaultValue is string str)
            {
                if (str.StartsWith("="))
                {
                    return FormulaEvaluator.EvaluateInt(str.Substring(1), variables);
                }
                if (Type == "Enum") return str;
                if (int.TryParse(str, out int val)) return val;
                return FormulaEvaluator.EvaluateInt(str, variables);
            }
            try
            {
                if (DefaultValue is long || DefaultValue is int || DefaultValue is double || DefaultValue is float)
                {
                    return Convert.ToInt32(DefaultValue);
                }
                return DefaultValue;
            }
            catch
            {
                return DefaultValue;
            }
        }

        public static bool DependsOn(DynamicParam param, string otherName)
        {
            if (string.IsNullOrEmpty(otherName)) return false;

            bool FormulaReferences(object formulaObj)
            {
                if (formulaObj is string formulaStr)
                {
                    string pattern = @"(?<![a-zA-Z0-9_\.])" + System.Text.RegularExpressions.Regex.Escape(otherName) + @"(?![a-zA-Z0-9_\.])";
                    return System.Text.RegularExpressions.Regex.IsMatch(formulaStr, pattern);
                }
                return false;
            }

            return FormulaReferences(param.Min) || FormulaReferences(param.Max) || FormulaReferences(param.DefaultValue);
        }

        public static List<DynamicParam> SortParamsByDependency(List<DynamicParam> parameters)
        {
            var sorted = new List<DynamicParam>();
            var visited = new HashSet<string>();
            var visiting = new HashSet<string>();

            void Visit(DynamicParam p)
            {
                if (visited.Contains(p.Name)) return;
                if (visiting.Contains(p.Name))
                {
                    // Circular dependency
                    Main.ModEntry.Logger.Error($"[FORMULA] Circular dependency detected involving parameter '{p.Name}'");
                    return;
                }

                visiting.Add(p.Name);

                foreach (var other in parameters)
                {
                    if (other.Name != p.Name && DependsOn(p, other.Name))
                    {
                        Visit(other);
                    }
                }

                visiting.Remove(p.Name);
                visited.Add(p.Name);
                sorted.Add(p);
            }

            foreach (var p in parameters)
            {
                Visit(p);
            }

            return sorted;
        }
    }

    public class CustomEnchantmentData
    {
        public string Guid;
        public bool Hidden;
        public string EnchantId; // ID à 3 chiffres (ex: 001) pour le générateur dynamique
        public object BaseName;
        public object NameCompleted;
        public string Type; // WeaponEnchantment, ArmorEnchantment, Feature
        public string Source; // Filtre de source de l'interface ("TTRPG", "Owlcat", "Owlcat+", "Mod") ; sans valeur : modèle masqué et journalisé au chargement
        public string EnchantNameKey;
        public string EnchantDescKey;
        public object Prefix;
        public object Suffix;
        public int EnchantmentCost; // Utilisé si pas de formule
        public string PointCostFormula;
        public string GoldOverrideFormula;
        public string FeatureModelId; // Optionnel : ID du modèle de feature à utiliser (si différent de EnchantId)
        public int MaxNotEpic; // Seuil au-delà duquel l'enchantement devient épique
        public Dictionary<string, int> EpicThresholds; // Seuils spécifiques par paramètre
        public int PriceFactor = 2000; // Multiplicateur de prix (2000 par défaut pour les armes)
        public List<string> Slots = new List<string>(); // Liste des types d'items autorisés (Armor, Weapon, Shield...)
        public List<object> Components = new List<object>();
        public List<DynamicParam> DynamicParams = new List<DynamicParam>();
        public Dictionary<string, int> EpicParams; // Paramètres à vérifier pour le seuil épique
        public Dictionary<string, Dictionary<string, double>> PriceTables = new Dictionary<string, Dictionary<string, double>>();
    }

    // --- Phase 2.B : The Builder Engine ---
    // Binder pour gérer les changements de namespace/type dans WOTR
    public class WOTRTypeBinder : DefaultSerializationBinder
    {
        public override Type BindToType(string assemblyName, string typeName)
        {
            try {
                return base.BindToType(assemblyName, typeName);
            } catch {
                // Type du mod lui-même (composant maison) : résolu dans notre assembly, quel que soit le nom d'assembly écrit.
                var ownType = typeof(WOTRTypeBinder).Assembly.GetType(typeName);
                if (ownType != null) return ownType;

                // Si le type n'est pas trouvé, on essaie des namespaces alternatifs
                var typesToTry = new List<string> {
                    typeName,
                    typeName.Replace("Kingmaker.Designers.Mechanics.WeaponEnchants.", "Kingmaker.Designers.Mechanics.Facts."),
                    typeName.Replace("Kingmaker.Designers.Mechanics.WeaponEnchants.", "Kingmaker.UnitLogic.FactLogic."),
                    "Kingmaker.Designers.Mechanics.Facts." + typeName.Split('.').Last(),
                    "Kingmaker.UnitLogic.FactLogic." + typeName.Split('.').Last(),
                    "Kingmaker.Blueprints.Items.Ecnchantments." + typeName.Split('.').Last()
                };

                foreach (var tryType in typesToTry) {
                    try {
                        var t = base.BindToType("Assembly-CSharp", tryType);
                        if (t != null) {
                            Main.ModEntry.Logger.Log($"[CUSTOM_ENCHANTS] Binder: Redirected '{typeName}' to '{tryType}'");
                            return t;
                        }
                    } catch { }
                }
                Main.ModEntry.Logger.Error($"[CUSTOM_ENCHANTS] Binder FATAL: Could not resolve type '{typeName}'");
                return null;
            }
        }
    }

    public class CustomEnchantsFile
    {
        public Dictionary<string, object> ComponentDefinitions = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
        public List<CustomEnchantmentData> Models = new List<CustomEnchantmentData>();
    }

    public static class QuiverBlueprints
    {
        internal const string ItemId = "904";
        internal const string ToggleId = "905";
        internal const string BuffId = "906";
        internal const string ImpactId = "907";
        internal const string AllyShotId = "908";
        internal const string HinderingId = "909";
        private static readonly BlueprintGuid NativeTemplate = BlueprintGuid.Parse("25f9b5ef564cbef49a1e54c48e67dfc1");
        private static readonly (string Key, string Guid)[] weaponEffects =
        {
            ("ColdIron", "e5990dc76d2a613409916071c898eee8"), ("Silver", "9012b1095c9645e0a6152f673fc07d0a"),
            ("Adamantine", "ab39e7d59dd12f4429ffef5dca88dc7b"), ("Holy", "28a9964d81fedae44bae3ca45710c140"),
            ("Axiomatic", "0ca43051edefcad4b9b2240aa36dc8d4"), ("Unholy", "d05753b8df780fc4bb55b318f06af453"),
            ("Anarchic", "57315bc1e1f62a741be0efde688087e9"), ("Fire", "30f90becaaac51f41bf56641966c4121"),
            ("Cold", "421e54078b7719d40915ce0672511d0b"), ("Acid", "633b38ff1d11de64a91d490c683ab1c8"),
            ("Electricity", "7bda5277d36ad114f9f9fd21d0dab658"), ("Sonic", "690e762f7704e1f4aa1ac69ef0ce6a96")
        };
        private static object indexedCache;
        private static Dictionary<ulong, BlueprintGuid> effectsByFingerprint;

        public static bool IsQuiver(BlueprintItem blueprint) =>
            blueprint != null && blueprint.AssetGuid.ToString().StartsWith("c2af" + ItemId, StringComparison.OrdinalIgnoreCase);

        internal static bool IsBlueprintId(string id) =>
            id == ItemId || id == ToggleId || id == BuffId || id == ImpactId || id == AllyShotId || id == HinderingId;

        internal static bool IsAllyShot(BlueprintAbility blueprint) => blueprint != null &&
            blueprint.AssetGuid.ToString().StartsWith("c2af" + AllyShotId, StringComparison.OrdinalIgnoreCase);

        public static Kingmaker.UnitLogic.Abilities.Ability GetAllyShotAbility(Kingmaker.Items.ItemEntity quiver) =>
            quiver?.Wielder?.Abilities.Visible.FirstOrDefault(ability => ability.SourceItem == quiver && IsAllyShot(ability.Blueprint));

        public static BlueprintItemEquipmentUsable GetOrBuild(BlueprintGuid effectGuid, int capacity, int? spellLevel = null,
            int? casterLevel = null, int? difficultyClass = null)
        {
            var guid = GetItemGuid(effectGuid, capacity, spellLevel, casterLevel, difficultyClass);
            return guid == BlueprintGuid.Empty ? null :
                CustomEnchantmentsBuilder.GetOrBuildDynamicBlueprint(guid) as BlueprintItemEquipmentUsable;
        }

        public static BlueprintGuid GetItemGuid(BlueprintGuid effectGuid, int capacity, int? spellLevel = null,
            int? casterLevel = null, int? difficultyClass = null)
        {
            if (effectGuid == BlueprintGuid.Empty || capacity < 1 || capacity > 255) return BlueprintGuid.Empty;
            if (spellLevel.HasValue || casterLevel.HasValue || difficultyClass.HasValue)
            {
                if (!spellLevel.HasValue || spellLevel < 0 || spellLevel > 255 ||
                    !casterLevel.HasValue || casterLevel < 1 || casterLevel > 255 ||
                    difficultyClass < 0 || difficultyClass > 255)
                    return BlueprintGuid.Empty;

                var spell = ResourcesLibrary.TryGetBlueprint(effectGuid) as BlueprintAbility;
                if (!CanBindSpell(spell)) return BlueprintGuid.Empty;
                var parameters = FingerprintBytes(effectGuid).Concat(new[] { capacity, casterLevel.Value, difficultyClass ?? 0 }).ToArray();
                return DynamicGuidHelper.GenerateGuid(ItemId, parameters, mask: spellLevel.Value);
            }

            if (DynamicGuidHelper.TryDecodeGuid(effectGuid, out string id, out var values, out int mask))
            {
                if (values.Count < 1 || values.Count > 7 || values[0] != 0 || (IsBlueprintId(id) && id != HinderingId))
                    return BlueprintGuid.Empty;
                int modelId = Convert.ToInt32(id, 16);
                var parameters = new[] { modelId >> 8, modelId & 255, capacity }.Concat(values.Skip(1)).ToArray();
                return DynamicGuidHelper.GenerateGuid(ItemId, parameters, isFeature: true, mask: mask);
            }

            return ResourcesLibrary.TryGetBlueprint(effectGuid) is BlueprintWeaponEnchantment
                ? DynamicGuidHelper.GenerateGuid(ItemId, FingerprintBytes(effectGuid).Append(capacity).ToArray(), mask: 0)
                : BlueprintGuid.Empty;
        }

        public static IEnumerable<(BlueprintAbility Spell, int SpellLevel, int CasterLevel)> GetSpellRecipes()
        {
            var seen = new HashSet<BlueprintGuid>();
            foreach (var data in SpellScanner.AvailableSpells.Values.ToArray().OrderBy(s => s.MinLevel))
            {
                if (!Guid.TryParse(data.Guid, out _)) continue;
                var guid = BlueprintGuid.Parse(data.Guid);
                var spell = ResourcesLibrary.TryGetBlueprint(guid) as BlueprintAbility;
                if (spell == null) continue;
                foreach (var branch in GetCastableBranches(spell))
                {
                    int level = data.MinLevel;
                    if (level < 0 || level == 99)
                        level = branch.GetComponents<SpellListComponent>().Concat(spell.GetComponents<SpellListComponent>())
                            .Select(entry => entry.SpellLevel).Where(value => value >= 0).DefaultIfEmpty(0).Min();
                    if (CanBindSpell(branch) && seen.Add(branch.AssetGuid))
                        yield return (branch, level, data.MinCasterLevel < 99 ? Math.Max(1, data.MinCasterLevel) : Math.Max(1, 2 * level - 1));
                }
            }
        }

        internal static IEnumerable<QuiverRecipe> GetCatalog()
        {
            foreach (var (key, guid) in weaponEffects)
            {
                var price = QuiverPricing.GetEffect(key);
                var enchantment = ResourcesLibrary.TryGetBlueprint(BlueprintGuid.Parse(guid)) as BlueprintWeaponEnchantment;
                if (price != null && enchantment != null)
                    yield return WeaponRecipe(key, enchantment.AssetGuid, enchantment.Name, enchantment.Description, price,
                        EnchantmentScanner.GetByGuid(guid)?.Source);
            }

            var forcePrice = QuiverPricing.GetEffect("Force");
            var forceGuid = DynamicGuidHelper.GenerateGuid("113", new[] { 1, (int)Kingmaker.RuleSystem.DiceType.D6 });
            var force = EnchantmentScanner.ResolveDynamicEnchantment(forceGuid.ToString());
            if (forcePrice != null && force != null)
                yield return WeaponRecipe("Force", forceGuid, force.Name, force.Description, forcePrice, force.Source);

            var hindering = QuiverPricing.GetEffect("Hindering");
            if (hindering?.DifficultyClass is int hinderingDC && hinderingDC >= 0 && hinderingDC <= 255)
                yield return WeaponRecipe("Hindering", DynamicGuidHelper.GenerateGuid(HinderingId, new[] { hinderingDC }),
                    HinderingName, HinderingDescription, hindering, source: "Mod");

            foreach (var (spell, level, _) in GetSpellRecipes())
            {
                var delivery = GetDeliverySpell(spell);
                var projectile = delivery.GetComponent<AbilityDeliverProjectile>();
                var deliveryProfile = delivery.GetComponent<AbilityDeliverChain>() != null ? "Chain" :
                    delivery.GetComponent<AbilityTargetsAround>() != null || projectile?.IsPierceOrCone == true ? "Area" :
                    projectile?.NeedAttackRoll == true ? "Ray" : "Direct";
                var actions = FlattenActions(delivery.GetComponent<AbilityEffectRunAction>()?.Actions).ToArray();
                var negativeAffinitySpell = QuiverImpactSpell.GetNegativeAffinitySpell(delivery);
                bool canTargetEnemies = delivery.CanTargetEnemies || negativeAffinitySpell != null;
                var descriptors = delivery.SpellDescriptor;
                bool heals = negativeAffinitySpell != null || actions.Any(action => action is ContextActionHealTarget) ||
                    (descriptors & (SpellDescriptor.Cure | SpellDescriptor.RestoreHP)) != 0;
                bool damage = actions.Any(action => action is ContextActionDealDamage);
                bool kills = actions.Any(action => action is ContextActionKill);
                bool major = kills || (descriptors & (SpellDescriptor.Death | SpellDescriptor.Paralysis)) != 0;
                bool control = (descriptors & (SpellDescriptor.Stun | SpellDescriptor.Fear | SpellDescriptor.Confusion |
                    SpellDescriptor.Sleep | SpellDescriptor.Daze | SpellDescriptor.Blindness | SpellDescriptor.StatDebuff)) != 0;
                string effect = heals ? "Healing" : major ? "Major" : control ? "Control" : damage ? "Damage" :
                    delivery.CanTargetFriends && !delivery.CanTargetEnemies &&
                    delivery.GetComponent<SpellComponent>()?.School == SpellSchool.Abjuration ? "Defense" : "Utility";
                bool? savingThrow = negativeAffinitySpell != null || actions.Any(action => action is ContextActionSavingThrow) ||
                    delivery.GetComponent<AbilityEffectRunAction>() is AbilityEffectRunAction effectAction &&
                    effectAction.SavingThrowType != SavingThrowType.Unknown ? true :
                    actions.Length > 0 && actions.All(action => action is Conditional || action is ContextActionDealDamage ||
                        action is ContextActionKill || action is ContextActionHealTarget) ? (bool?)false : null;
                if (heals && negativeAffinitySpell == null && !delivery.CanTargetEnemies && savingThrow == null)
                    savingThrow = false;

                var ranks = delivery.GetComponents<ContextRankConfig>().Where(rank => rank.m_BaseValueType == ContextRankBaseValueType.CasterLevel).ToArray();
                bool spellResistance = delivery.SpellResistance || negativeAffinitySpell?.SpellResistance == true;
                string casterLevelWeight = (heals || damage || deliveryProfile == "Chain") && ranks.Length > 0 ? "Full" :
                    !spellResistance && ranks.Length == 0 && savingThrow == false && actions.Length == 1 && kills ? "None" : "Limited";
                int? lastUsefulLevel = !spellResistance && ranks.Length > 0 && ranks.All(rank => rank.m_UseMax && rank.m_Progression == ContextRankProgression.AsIs)
                    ? (int?)ranks.Max(rank => rank.m_Max) : null;
                var price = QuiverPricing.GetSpell(level, effect, deliveryProfile, GetDurationProfile(actions), casterLevelWeight,
                    canTargetEnemies, savingThrow, spellResistance, lastUsefulLevel);
                if (price?.CasterLevel == null) continue;

                var id = $"spell:{spell.AssetGuid}:{level}:{price.CasterLevel}:{price.DifficultyClass ?? 0}";
                yield return new QuiverRecipe(id, spell.Name, spell.Description, price.UnitPrice, price.MaxCapacity,
                    capacity => GetOrBuild(spell.AssetGuid, capacity, level, price.CasterLevel, price.DifficultyClass),
                    level, price.CasterLevel, price.DifficultyClass, spell.AssetGuid,
                    canTargetEnemies: canTargetEnemies, canTargetAllies: delivery.CanTargetFriends,
                    enemyRequiresNegativeAffinity: !delivery.CanTargetEnemies && negativeAffinitySpell != null);
            }
        }

        private static QuiverRecipe WeaponRecipe(string key, BlueprintGuid guid, string name, string description, QuiverPrice price,
            string source) =>
            new QuiverRecipe($"effect:{key}:{guid}", Helpers.GetString("d9_effect_" + key, string.IsNullOrEmpty(name) ? key : name), description,
                price.UnitPrice, price.MaxCapacity, capacity => GetOrBuild(guid, capacity), effectGuid: guid,
                source: string.IsNullOrWhiteSpace(source) ? "Mod" : source);

        private static string HinderingName => Helpers.GetString("d9_effect_Hindering", "Hindering");
        private static string HinderingDescription => Helpers.GetString("d9_effect_Hindering_desc", "On a hit, the target attempts a Reflex save or is slowed for 1 round.");

        private static IEnumerable<GameAction> FlattenActions(ActionList list)
        {
            if (list?.Actions == null) yield break;
            foreach (var action in list.Actions)
            {
                yield return action;
                switch (action)
                {
                    case Conditional conditional:
                        foreach (var child in FlattenActions(conditional.IfTrue).Concat(FlattenActions(conditional.IfFalse))) yield return child;
                        break;
                    case ContextActionSavingThrow save:
                        foreach (var child in FlattenActions(save.Actions)) yield return child;
                        break;
                    case ContextActionConditionalSaved result:
                        foreach (var child in FlattenActions(result.Succeed).Concat(FlattenActions(result.Failed))) yield return child;
                        break;
                }
            }
        }

        private static string GetDurationProfile(GameAction[] actions)
        {
            int rank = 0;
            foreach (var action in actions)
            {
                ContextDurationValue duration = null;
                if (action is ContextActionApplyBuff buff && !buff.ToCaster)
                {
                    if (buff.Permanent || (buff.UseDurationSeconds && buff.DurationSeconds >= 3600)) return "HoursOrPermanent";
                    if (buff.UseDurationSeconds)
                    {
                        rank = Math.Max(rank, buff.DurationSeconds >= 60 ? 2 : buff.DurationSeconds > 6 ? 1 : 0);
                        continue;
                    }
                    duration = buff.DurationValue;
                }
                else if (action is ContextActionSpawnAreaEffect area) duration = area.DurationValue;
                if (duration == null) continue;
                if (duration.Rate >= DurationRate.Hours) return "HoursOrPermanent";
                rank = Math.Max(rank, duration.Rate >= DurationRate.Minutes ? 2 : 1);
            }
            return rank == 2 ? "Minutes" : rank == 1 ? "Rounds" : "InstantOrRound";
        }

        private static IEnumerable<BlueprintAbility> GetCastableBranches(BlueprintAbility spell)
        {
            if (spell == null) yield break;
            if (!spell.HasVariants)
            {
                yield return spell;
                yield break;
            }
            foreach (var variant in spell.AbilityVariants.Variants)
                foreach (var branch in GetCastableBranches(variant))
                    yield return branch;
        }

        internal static BlueprintAbility GetDeliverySpell(BlueprintAbility spell) => spell?.StickyTouch?.TouchDeliveryAbility ?? spell;

        private static bool CanBindSpell(BlueprintAbility spell)
        {
            if (spell == null || spell.Type != AbilityType.Spell || spell.HasVariants) return false;
            var delivery = GetDeliverySpell(spell);
            return delivery.Range != AbilityRange.Personal && (delivery.CanTargetFriends || delivery.CanTargetEnemies);
        }

        internal static BlueprintScriptableObject Rebuild(BlueprintGuid guid, string id, List<int> values, int mask)
        {
            if (id == HinderingId)
                return values.Count == 2 && values[0] == 0 ? BuildHindering(guid, values[1]) : null;
            if (values.Count == 0) return null;
            bool dynamicEnchantment = values[0] == 1;
            bool spell = !dynamicEnchantment && values.Count == 10;
            BlueprintGuid effectGuid;
            int capacity;
            if (dynamicEnchantment)
            {
                if (values.Count < 4 || values[1] > 15) return null;
                string modelId = ((values[1] << 8) | values[2]).ToString("X3");
                if (IsBlueprintId(modelId) && modelId != HinderingId) return null;
                capacity = values[3];
                effectGuid = DynamicGuidHelper.GenerateGuid(modelId, values.Skip(4).ToArray(), mask: mask);
            }
            else
            {
                if (values[0] != 0 || (!spell && values.Count != 8) || (spell ? mask > 255 : mask != 0)) return null;
                effectGuid = FindEffect(GetFingerprint(values.Skip(1)));
                if (effectGuid == BlueprintGuid.Empty) return null;
                capacity = values[7];
            }
            if (capacity < 1) return null;

            var effect = dynamicEnchantment ? CustomEnchantmentsBuilder.GetOrBuildDynamicBlueprint(effectGuid) :
                ResourcesLibrary.TryGetBlueprint(effectGuid) as BlueprintScriptableObject;
            var spellBlueprint = effect as BlueprintAbility;
            var enchantment = effect as BlueprintWeaponEnchantment;
            if (spell ? !CanBindSpell(spellBlueprint) : enchantment == null) return null;

            var template = ResourcesLibrary.TryGetBlueprint(NativeTemplate) as BlueprintItemEquipmentUsable;
            var templateToggle = template?.ActivatableAbility;
            string effectName = spell ? spellBlueprint.Name : enchantment.Name;
            if (string.IsNullOrEmpty(effectName)) effectName = effect.name;
            string displayName = $"{Helpers.GetString("ui_quiver_name", "Quiver")} — {effectName}";
            int casterLevel = spell ? values[8] : 0;
            int dc = spell ? values[9] : 0;
            if (spell && casterLevel < 1) return null;
            string description = spell ? spellBlueprint.Description : enchantment.Description;
            int[] recipe = values.Skip(1).ToArray();
            BlueprintScriptableObject GetPart(string part) => CustomEnchantmentsBuilder.GetOrBuildDynamicBlueprint(
                DynamicGuidHelper.GenerateGuid(part, recipe, dynamicEnchantment, mask));

            BlueprintScriptableObject result;
            switch (id)
            {
                case ItemId:
                    var toggle = GetPart(ToggleId) as BlueprintActivatableAbility;
                    if (toggle == null) return null;
                    var item = new BlueprintItemEquipmentUsable
                    {
                        AssetGuid = guid, name = "Quiver_" + guid, Type = UsableItemType.Other,
                        SpendCharges = true, RestoreChargesOnRest = true, Charges = capacity, m_IdentifyDC = 0,
                        CasterLevel = casterLevel, DC = dc, SpellLevel = spell ? mask : 0,
                        m_ActivatableAbility = toggle.ToReference<BlueprintActivatableAbilityReference>(),
                        m_DisplayNameText = Helpers.CreateString(guid + ".Name", displayName),
                        m_DescriptionText = Helpers.CreateString(guid + ".Description", description ?? ""),
                        m_Icon = spellBlueprint?.Icon ?? template?.Icon,
                        m_Weight = template?.Weight ?? 1f,
                        m_InventoryEquipSound = template?.InventoryEquipSound
                    };
                    if (spell && GetDeliverySpell(spellBlueprint).CanTargetFriends)
                    {
                        var allyShot = GetPart(AllyShotId) as BlueprintAbility;
                        if (allyShot == null) return null;
                        item.ComponentsArray = new BlueprintComponent[]
                        {
                            new AddFactToEquipmentWielder
                            {
                                name = "$QuiverAllyShot", m_Fact = allyShot.ToReference<BlueprintUnitFactReference>()
                            }
                        };
                    }
                    CustomEnchantmentsBuilder.ApplyUsableVisuals(item, template);
                    result = item;
                    break;

                case ToggleId:
                    var buff = GetPart(BuffId) as BlueprintBuff;
                    var nativeResource = templateToggle?.GetComponent<ActivatableAbilityResourceLogic>();
                    if (buff == null || nativeResource?.Categories == null) return null;
                    result = new BlueprintActivatableAbility
                    {
                        AssetGuid = guid, name = "QuiverToggle_" + guid,
                        ActivationType = AbilityActivationType.Immediately, DeactivateImmediately = true,
                        Group = ActivatableAbilityGroup.MagicArrows, WeightInGroup = 1,
                        ResourceAssetIds = Array.Empty<string>(),
                        m_Buff = buff.ToReference<BlueprintBuffReference>(),
                        m_DisplayName = Helpers.CreateString(guid + ".Name", displayName),
                        m_Description = Helpers.CreateString(guid + ".Description", description ?? ""),
                        m_Icon = spellBlueprint?.Icon ?? templateToggle.Icon,
                        ComponentsArray = new BlueprintComponent[]
                        {
                            new RestrictionRangedWeapon { name = "$RestrictionRangedWeapon" },
                            new ActivatableAbilityResourceLogic
                            {
                                name = "$ActivatableAbilityResourceLogic", Categories = nativeResource.Categories.ToArray(),
                                SpendType = ActivatableAbilityResourceLogic.ResourceSpendType.AttackSpecificWeapon
                            }
                        }
                    };
                    break;

                case BuffId:
                    var appliedEnchantment = spell ? GetPart(ImpactId) as BlueprintWeaponEnchantment : enchantment;
                    if (appliedEnchantment == null) return null;
                    result = new BlueprintBuff
                    {
                        AssetGuid = guid, name = "QuiverBuff_" + guid,
                        ResourceAssetIds = Array.Empty<string>(),
                        m_DisplayName = Helpers.CreateString(guid + ".Name", displayName),
                        m_Description = Helpers.CreateString(guid + ".Description", description ?? ""),
                        m_Icon = spellBlueprint?.Icon ?? templateToggle?.Buff?.Icon,
                        ComponentsArray = new BlueprintComponent[]
                        {
                            new BuffEnchantWornItem
                            {
                                name = "$BuffEnchantWornItem", Slot = EquipSlotBase.SlotType.PrimaryHand,
                                m_EnchantmentBlueprint = appliedEnchantment.ToReference<BlueprintItemEnchantmentReference>()
                            }
                        }
                    };
                    break;

                case ImpactId when spell:
                    var impactAction = new QuiverImpactSpell
                    {
                        name = "$QuiverImpactSpell", Spell = GetDeliverySpell(spellBlueprint),
                        SpellLevel = mask, CasterLevel = casterLevel, DifficultyClass = dc
                    };
                    result = new BlueprintWeaponEnchantment
                    {
                        AssetGuid = guid, name = "QuiverSpell_" + guid,
                        m_EnchantName = Helpers.CreateString(guid + ".Name", displayName),
                        m_Description = Helpers.CreateString(guid + ".Description", description ?? ""),
                        ComponentsArray = new BlueprintComponent[]
                        {
                            new AddInitiatorAttackWithWeaponTrigger
                            {
                                name = "$AddInitiatorAttackWithWeaponTrigger", OnlyHit = true,
                                Action = new ActionList { Actions = new GameAction[] { impactAction } }
                            }
                        }
                    };
                    result.ElementsArray.Add(impactAction);
                    break;

                case AllyShotId when spell:
                    var supportAction = new QuiverImpactSpell
                    {
                        name = "$QuiverAllyShot", Spell = GetDeliverySpell(spellBlueprint),
                        SpellLevel = mask, CasterLevel = casterLevel, DifficultyClass = dc, IsSupportCommand = true
                    };
                    var supportComponents = new List<BlueprintComponent>
                    {
                        new QuiverSupportRestriction { name = "$QuiverSupportRestriction", Spell = supportAction.Spell },
                        new AbilityEffectRunAction
                        {
                            name = "$QuiverAllyShotActions", Actions = new ActionList { Actions = new GameAction[] { supportAction } }
                        }
                    };
                    if (supportAction.Spell.CanCastToDeadTarget)
                        supportComponents.Add(new AbilityCanTargetDead { name = "$AbilityCanTargetDead" });
                    result = new BlueprintAbility
                    {
                        AssetGuid = guid, name = "QuiverAllyShot_" + guid,
                        Type = AbilityType.Supernatural, Range = AbilityRange.Long, CanTargetFriends = true,
                        EffectOnAlly = AbilityEffectOnUnit.Helpful, m_Icon = spellBlueprint.Icon,
                        ResourceAssetIds = Array.Empty<string>(),
                        m_DisplayName = Helpers.CreateString(guid + ".Name", Helpers.GetString("d9_support_shot_name", "Support Shot")),
                        m_Description = Helpers.CreateString(guid + ".Description", Helpers.GetString("d9_support_shot_desc",
                            "Shoot an ally to deliver the equipped quiver's spell.")),
                        ComponentsArray = supportComponents.ToArray()
                    };
                    result.ElementsArray.Add(supportAction);
                    break;

                default:
                    return null;
            }

            return Register(result);
        }

        private static BlueprintScriptableObject BuildHindering(BlueprintGuid guid, int dc)
        {
            var slow = ResourcesLibrary.TryGetBlueprint(BlueprintGuid.Parse("0bc608c3f2b548b44b7146b7530613ac")) as BlueprintBuff;
            if (slow == null) return null;
            var apply = new ContextActionApplyBuff
            {
                name = "$QuiverSlow", m_Buff = slow.ToReference<BlueprintBuffReference>(), AsChild = false,
                DurationValue = new ContextDurationValue { Rate = DurationRate.Rounds, BonusValue = 1 }
            };
            var failure = new ContextActionConditionalSaved
            {
                name = "$QuiverSlowIfFailed", Succeed = new ActionList { Actions = Array.Empty<GameAction>() },
                Failed = new ActionList { Actions = new GameAction[] { apply } }
            };
            var save = new ContextActionSavingThrow
            {
                name = "$QuiverSlowSave", Type = SavingThrowType.Reflex, HasCustomDC = true, CustomDC = dc,
                Actions = new ActionList { Actions = new GameAction[] { failure } }
            };
            var enchantment = new BlueprintWeaponEnchantment
            {
                AssetGuid = guid, name = "QuiverHindering_" + guid,
                m_EnchantName = Helpers.CreateString(guid + ".Name", HinderingName),
                m_Description = Helpers.CreateString(guid + ".Description", HinderingDescription),
                ComponentsArray = new BlueprintComponent[]
                {
                    new AddInitiatorAttackWithWeaponTrigger
                    {
                        name = "$AddInitiatorAttackWithWeaponTrigger", OnlyHit = true,
                        Action = new ActionList { Actions = new GameAction[] { save } }
                    }
                }
            };
            enchantment.ElementsArray.AddRange(new Element[] { save, failure, apply });
            return Register(enchantment);
        }

        private static BlueprintScriptableObject Register(BlueprintScriptableObject blueprint)
        {
            blueprint.OnEnable();
            OwlcatModificationsManager.Instance.OnResourceLoaded(blueprint, blueprint.AssetGuid.ToString(), out _);
            ResourcesLibrary.BlueprintsCache.AddCachedBlueprint(blueprint.AssetGuid, blueprint);
            CustomEnchantmentsBuilder.InjectedGuids.Add(blueprint.AssetGuid);
            return blueprint;
        }

        private static int[] FingerprintBytes(BlueprintGuid guid)
        {
            using (var hash = SHA256.Create())
                return hash.ComputeHash(guid.ToByteArray()).Take(6).Select(b => (int)b).ToArray();
        }

        private static ulong GetFingerprint(IEnumerable<int> bytes) => bytes.Take(6).Aggregate(0UL, (value, b) => (value << 8) | (uint)b);

        private static BlueprintGuid FindEffect(ulong fingerprint)
        {
            var cache = ResourcesLibrary.BlueprintsCache;
            if (!ReferenceEquals(cache, indexedCache) || !effectsByFingerprint.TryGetValue(fingerprint, out var guid))
            {
                BlueprintGuid[] assets;
                lock (cache.m_Lock)
                    assets = cache.m_LoadedBlueprints.Keys.ToArray();

                var index = new Dictionary<ulong, BlueprintGuid>(assets.Length);
                using (var hash = SHA256.Create())
                {
                    foreach (var asset in assets)
                    {
                        ulong key = 0;
                        var bytes = hash.ComputeHash(asset.ToByteArray());
                        for (int i = 0; i < 6; i++) key = (key << 8) | bytes[i];
                        index[key] = index.ContainsKey(key) ? BlueprintGuid.Empty : asset;
                    }
                }
                indexedCache = cache;
                effectsByFingerprint = index;
                index.TryGetValue(fingerprint, out guid);
            }
            return guid;
        }
    }

    public class CustomEnchantmentsBuilder
    {
        public static HashSet<BlueprintGuid> InjectedGuids = new HashSet<BlueprintGuid>();
        public static List<CustomEnchantmentData> AllModels = new List<CustomEnchantmentData>();
        
        // Bibliothèque globale des composants
        public static Dictionary<string, object> ComponentLibrary = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
        
        private static Dictionary<string, CustomEnchantmentData> _customModels = new Dictionary<string, CustomEnchantmentData>();
        private static HashSet<string> _currentlyBuilding = new HashSet<string>();
        private static Dictionary<string, BlueprintScriptableObject> _dynamicCache = new Dictionary<string, BlueprintScriptableObject>();
        private static readonly object _lock = new object();

        public static CustomEnchantmentData GetModelById(string id, bool isFeature = false)
        {
            if (AllModels == null) return null;
            return AllModels.FirstOrDefault(m => string.Equals(m.EnchantId, id, StringComparison.OrdinalIgnoreCase) && (isFeature ? m.Type == "Feature" : m.Type != "Feature"));
        }

        public static void BuildAndInjectAll()
        {
            QuiverCrafting.RegisterCatalog(QuiverBlueprints.GetCatalog);

            // Les fichiers sont copiés à la racine du mod par le script de build
            string compPath = Path.Combine(Main.ModEntry.Path, "CustomEnchants_Components.json");
            string enchPath = Path.Combine(Main.ModEntry.Path, "CustomEnchants_Enchantments.json");
            string bpPath = Path.Combine(Main.ModEntry.Path, "CustomEnchants_Blueprints.json");

            var settings = new JsonSerializerSettings
            {
                TypeNameHandling = TypeNameHandling.Auto,
                ContractResolver = new OwlcatContractResolver(),
                Binder = new WOTRTypeBinder(),
                NullValueHandling = NullValueHandling.Ignore,
                Formatting = Formatting.Indented
            };
            settings.Converters.Add(new BlueprintReferenceConverter());
            var serializer = JsonSerializer.Create(settings);

            try
            {
                if (File.Exists(compPath) && File.Exists(enchPath) && File.Exists(bpPath))
                {
                    Main.ModEntry.Logger.Log($"[CUSTOM_ENCHANTS] Loading from split files: {compPath}, {enchPath} and {bpPath}");
                    
                    using (var sr = new StreamReader(compPath))
                    using (var jr = new JsonTextReader(sr))
                    {
                        ComponentLibrary = serializer.Deserialize<Dictionary<string, object>>(jr) ?? new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
                    }
                    
                    AllModels = new List<CustomEnchantmentData>();
                    
                    using (var sr = new StreamReader(enchPath))
                    using (var jr = new JsonTextReader(sr))
                    {
                        var enchants = serializer.Deserialize<List<CustomEnchantmentData>>(jr);
                        if (enchants != null) AllModels.AddRange(enchants);
                    }

                    using (var sr = new StreamReader(bpPath))
                    using (var jr = new JsonTextReader(sr))
                    {
                        var bps = serializer.Deserialize<List<CustomEnchantmentData>>(jr);
                        if (bps != null) AllModels.AddRange(bps);
                    }
                    
                    Main.ModEntry.Logger.Log($"[CUSTOM_ENCHANTS] Loaded {ComponentLibrary?.Count ?? 0} components and {AllModels?.Count ?? 0} models.");
                }
                else
                {
                    Main.ModEntry.Logger.Error($"[CUSTOM_ENCHANTS] FATAL: Missing split configuration files! Expected {compPath}, {enchPath} and {bpPath}");
                    return;
                }
                
                if (AllModels == null) {
                    Main.ModEntry.Logger.Error("[CUSTOM_ENCHANTS] Deserialization returned NULL.");
                    return;
                }
                
                Main.ModEntry.Logger.Log($"[CUSTOM_ENCHANTS] Successfully deserialized {AllModels.Count} models.");
                _customModels.Clear();

                // Validation des modèles chargés
                for (int i = AllModels.Count - 1; i >= 0; i--)
                {
                    var m = AllModels[i];
                    bool isValid = true;
                    if (string.IsNullOrEmpty(m.EnchantId)) {
                        Main.ModEntry.Logger.Error($"[CUSTOM_ENCHANTS] VALIDATION FAILED: Model at index {i} has no EnchantId!");
                        isValid = false;
                    }
                    if (m.BaseName == null && m.NameCompleted == null) {
                        Main.ModEntry.Logger.Error($"[CUSTOM_ENCHANTS] VALIDATION FAILED: Model '{m.EnchantId}' has no name (BaseName/NameCompleted)!");
                        isValid = false;
                    }
                    if (m.Type != "Feature" && (m.Slots == null || m.Slots.Count == 0)) {
                        Main.ModEntry.Logger.Warning($"[CUSTOM_ENCHANTS] VALIDATION WARNING: Model '{m.EnchantId}' has no slots defined. It will not appear in affinity displays.");
                    }

                    // Règle de l'utilisateur (9 décembre 2026) : un modèle sans Source ne doit pas apparaître.
                    if (string.IsNullOrEmpty(m.Source)) {
                        Main.ModEntry.Logger.Error($"[CUSTOM_ENCHANTS] Model '{m.EnchantId}' has no Source: it is hidden. Expected \"TTRPG\", \"Owlcat\", \"Owlcat+\" or \"Mod\".");
                        m.Hidden = true;
                    }
                    
                    if (!isValid) {
                        Main.ModEntry.Logger.Error($"[CUSTOM_ENCHANTS] Removing invalid model from list.");
                        AllModels.RemoveAt(i);
                    }
                }

                Main.ModEntry.Logger.Log($"[CUSTOM_ENCHANTS] Deserialization SUCCESS: Loaded {AllModels.Count} models.");

                foreach (var model in AllModels)
                {
                    string internalKey = Helpers.GetLocalizedString(model.BaseName ?? model.NameCompleted);
                    _customModels[internalKey] = model;
                    Main.ModEntry.Logger.Log($"[CUSTOM_ENCHANTS] REGISTERED: ID='{model.EnchantId}', Name='{internalKey}', Type='{model.Type}'");

                    // On pré-injecte le modèle de base si c'est une Feature (utile pour les résistances)
                    if (model.Type == "Feature")
                    {
                        try
                        {
                            if (string.IsNullOrEmpty(model.Guid))
                            {
                                model.Guid = DynamicGuidHelper.GenerateModelGuid(model.EnchantId, true).ToString();
                            }
                            var guid = BlueprintGuid.Parse(model.Guid);
                            var bp = CreateDynamicBlueprint(model, guid, new List<int>(), 0xFFF);
                            if (bp != null)
                            {
                                ResourcesLibrary.BlueprintsCache.AddCachedBlueprint(guid, bp);
                                Main.ModEntry.Logger.Log($"[CUSTOM_ENCHANTS] Successfully pre-injected feature: {model.BaseName} with GUID {guid}");
                            }
                        }
                        catch (Exception ex)
                        {
                            Main.ModEntry.Logger.Error($"[CUSTOM_ENCHANTS] Error pre-injecting feature {model.BaseName}: {ex}");
                        }
                    }
                }
                Main.ModEntry.Logger.Log("[CUSTOM_ENCHANTS] All models registered successfully.");
            }
            catch (Exception ex)
            {
                Main.ModEntry.Logger.Error($"[CUSTOM_ENCHANTS] Global error loading configuration files: {ex}");
            }
        }

        public static BlueprintScriptableObject GetOrBuildDynamicBlueprint(BlueprintGuid guid)
        {
            return GetOrBuildDynamicBlueprint(guid.ToString());
        }

        public static BlueprintScriptableObject GetOrBuildDynamicBlueprint(string guidStr)
        {
            lock (_lock)
            {
                // 1. Cache local rapide
                if (_dynamicCache.TryGetValue(guidStr, out var cached)) return cached;

                if (_currentlyBuilding.Contains(guidStr)) return null;
                _currentlyBuilding.Add(guidStr);
                
                BlueprintScriptableObject result = null;
                try
                {
                    var guid = BlueprintGuid.Parse(guidStr);

                    // 2. Cache du jeu
                    result = (BlueprintScriptableObject)ResourcesLibrary.TryGetBlueprint(guid);
                    if (result != null) 
                    {
                        _dynamicCache[guidStr] = result;
                        return result;
                    }

                    // On vérifie si c'est un GUID dynamique géré par le mod
                    bool isDynamic = guidStr.StartsWith(DynamicGuidHelper.Signature, StringComparison.OrdinalIgnoreCase);

                    if (isDynamic)
                    {
                        bool decoded = DynamicGuidHelper.TryDecodeGuid(guid, out string enchantId, out List<int> vals, out int mask);
                        bool isFeature = false;
                        if (decoded)
                        {
                            isFeature = vals.Count > 0 && vals[0] == 1;
                        }
                        else
                        {
                            try
                            {
                                if (guidStr.Length >= 10)
                                {
                                    string isFeatHex = guidStr.Substring(8, 2);
                                    isFeature = (Convert.ToInt32(isFeatHex, 16) == 1);
                                }
                            }
                            catch {}
                        }

                        if (!decoded)
                        {
                            // On tente d'extraire l'enchantId du GUID pour quand même avoir la bonne classe
                            string fallbackEnchantId = null;
                            if (guidStr.StartsWith("c2af", StringComparison.OrdinalIgnoreCase) && guidStr.Length >= 7)
                            {
                                fallbackEnchantId = guidStr.Substring(4, 3);
                            }
                            Main.ModEntry.Logger.Error($"[CRITICAL] [DYNAMIC_ENCHANT] Failed to decode dynamic GUID '{guidStr}'. Creating fallback placeholder blueprint to prevent game crash.");
                            result = CreatePlaceholderBlueprint(guid, fallbackEnchantId, isFeature);
                        }
                        else
                        {
                            // Support spécial pour les objets magiques (Baguettes 901, Potions 902, Parchemins 903)
                            if (enchantId == "901" || enchantId == "902" || enchantId == "903")
                            {
                                string spellGuid = GetSpellGuidByHash(vals.Skip(1).ToList());
                                if (!string.IsNullOrEmpty(spellGuid))
                                {
                                    int cl = vals.Count > 5 ? vals[5] : 1;
                                    int sl = vals.Count > 6 ? vals[6] : 1;
                                    
                                    if (!SpellScanner.AvailableSpells.TryGetValue(spellGuid, out var spellData))
                                        spellData = new SpellData { Guid = spellGuid, Name = "Unknown Spell" };

                                    if (enchantId == "901") result = GetOrBuildWand(spellData, cl, sl);
                                    else if (enchantId == "902") result = GetOrBuildPotion(spellData, cl, sl);
                                    else if (enchantId == "903") result = GetOrBuildScroll(spellData, cl, sl);
                                }
                            }

                            if (QuiverBlueprints.IsBlueprintId(enchantId))
                                result = QuiverBlueprints.Rebuild(guid, enchantId, vals, mask);

                            if (result == null && !QuiverBlueprints.IsBlueprintId(enchantId))
                            {
                                var model = GetModelById(enchantId, isFeature);
                                if (model != null)
                                {
                                    try
                                    {
                                        result = CreateDynamicBlueprint(model, guid, vals.Skip(1).ToList(), mask);
                                    }
                                    catch (Exception ex)
                                    {
                                        Main.ModEntry.Logger.Error($"[CRITICAL] [DYNAMIC_ENCHANT] Exception creating dynamic blueprint for model '{enchantId}' (GUID: {guidStr}): {ex}");
                                    }
                                }
                                else
                                {
                                    Main.ModEntry.Logger.Error($"[CRITICAL] [DYNAMIC_ENCHANT] Missing custom enchantment model for GUID {guidStr} (ID: {enchantId}, isFeature: {isFeature}, Params: {(vals != null ? string.Join(",", vals.Skip(1)) : "null")}).");
                                }
                            }

                            if (result == null)
                            {
                                Main.ModEntry.Logger.Error($"[CRITICAL] [DYNAMIC_ENCHANT] Failed to construct custom blueprint for GUID {guidStr} (ID: {enchantId}). Returning placeholder blueprint to prevent game crash.");
                                result = CreatePlaceholderBlueprint(guid, enchantId,
                                    isFeature && !QuiverBlueprints.IsBlueprintId(enchantId));
                            }
                        }
                    }

                    if (result != null) 
                    {
                        _dynamicCache[guidStr] = result;
                    }
                }
                catch (Exception ex)
                {
                    Main.ModEntry.Logger.Error($"[DYNAMIC_ENCHANT] EXCEPTION in GetOrBuildDynamicBlueprint for {guidStr}: {ex}");
                }
                finally
                {
                    _currentlyBuilding.Remove(guidStr);
                }
                return result;
            }
        }

        private static BlueprintScriptableObject CreatePlaceholderBlueprint(BlueprintGuid guid, string enchantId, bool isFeature)
        {
            BlueprintScriptableObject bp = null;
            try
            {
                Type bpType = null;
                string displayNameField = null;
                string placeholderName = "Placeholder_Missing";

                // 1. Détermination du type attendu
                if (isFeature)
                {
                    bpType = typeof(BlueprintFeature);
                    displayNameField = "m_DisplayName";
                    placeholderName = "Feature";
                }
                else if (!string.IsNullOrEmpty(enchantId))
                {
                    // Objets magiques connus et sceptres
                    if (enchantId == "901" || enchantId == "902" || enchantId == "903" || enchantId == "007" || enchantId == QuiverBlueprints.ItemId)
                    {
                        bpType = Type.GetType("Kingmaker.Blueprints.Items.Equipment.BlueprintItemEquipmentUsable, Assembly-CSharp");
                        displayNameField = "m_DisplayNameText";
                        placeholderName = "Item";
                    }
                    else if (enchantId == "103" || enchantId == QuiverBlueprints.ToggleId)
                    {
                        bpType = Type.GetType("Kingmaker.UnitLogic.ActivatableAbilities.BlueprintActivatableAbility, Assembly-CSharp");
                        displayNameField = "m_DisplayName";
                        placeholderName = "Ability";
                    }
                    else if (enchantId == "105")
                    {
                        bpType = typeof(BlueprintAbilityResource);
                        placeholderName = "Resource";
                    }
                    else if (enchantId == "106" || enchantId == QuiverBlueprints.BuffId)
                    {
                        bpType = typeof(BlueprintBuff);
                        displayNameField = "m_DisplayName";
                        placeholderName = "Buff";
                    }
                    else if (enchantId == QuiverBlueprints.ImpactId || enchantId == QuiverBlueprints.HinderingId)
                    {
                        bpType = typeof(BlueprintWeaponEnchantment);
                        displayNameField = "m_EnchantName";
                        placeholderName = "Enchantment";
                    }
                    else if (enchantId == QuiverBlueprints.AllyShotId)
                    {
                        bpType = typeof(BlueprintAbility);
                        displayNameField = "m_DisplayName";
                        placeholderName = "Ability";
                    }
                    else
                    {
                        // On cherche le modèle pour connaître le type exact (arme, armure, etc.)
                        var model = GetModelById(enchantId, isFeature);
                        if (model != null)
                        {
                            switch (model.Type)
                            {
                                case "Weapon":
                                case "WeaponEnchantment":
                                    bpType = typeof(BlueprintWeaponEnchantment);
                                    displayNameField = "m_EnchantName";
                                    placeholderName = "WeaponEnchant";
                                    break;
                                case "Armor":
                                case "ArmorEnchantment":
                                    bpType = typeof(BlueprintArmorEnchantment);
                                    displayNameField = "m_EnchantName";
                                    placeholderName = "ArmorEnchant";
                                    break;
                                case "Feature":
                                    bpType = typeof(BlueprintFeature);
                                    displayNameField = "m_DisplayName";
                                    placeholderName = "Feature";
                                    break;
                                case "Buff":
                                    bpType = typeof(BlueprintBuff);
                                    displayNameField = "m_DisplayName";
                                    placeholderName = "Buff";
                                    break;
                                case "ActivatableAbility":
                                    bpType = Type.GetType("Kingmaker.UnitLogic.ActivatableAbilities.BlueprintActivatableAbility, Assembly-CSharp");
                                    displayNameField = "m_DisplayName";
                                    placeholderName = "Ability";
                                    break;
                                case "AbilityResource":
                                    bpType = typeof(BlueprintAbilityResource);
                                    placeholderName = "Resource";
                                    break;
                            }
                        }
                    }
                }

                // Fallback par défaut si type non résolu (ou si c'est un enchantement générique)
                if (bpType == null)
                {
                    bpType = typeof(BlueprintEquipmentEnchantment);
                    displayNameField = "m_EnchantName";
                    placeholderName = "Enchant";
                }

                // Instanciation du blueprint
                if (typeof(ScriptableObject).IsAssignableFrom(bpType))
                {
                    bp = (ScriptableObject.CreateInstance(bpType) as object) as BlueprintScriptableObject;
                }
                else
                {
                    bp = Activator.CreateInstance(bpType) as BlueprintScriptableObject;
                }

                if (bp != null)
                {
                    bp.name = $"Placeholder_Missing_{placeholderName}_{guid}";
                    bp.AssetGuid = guid;

                    // Attribution du nom d'affichage via réflexion
                    if (!string.IsNullOrEmpty(displayNameField))
                    {
                        var targetType = bp.GetType();
                        // Recherche récursive du champ dans les classes parentes (ex: m_DisplayName est dans BlueprintUnitFact pour BlueprintFeature/BlueprintBuff)
                        FieldInfo field = null;
                        while (targetType != null && field == null)
                        {
                            field = targetType.GetField(displayNameField, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
                            targetType = targetType.BaseType;
                        }

                        if (field != null)
                        {
                            field.SetValue(bp, Helpers.CreateString($"{bp.name}.Name", $"[Missing {placeholderName}]"));
                        }
                        else
                        {
                            LogMissingField(bp.GetType(), displayNameField, bp, bp.name);
                        }
                    }

                    bp.ComponentsArray = new BlueprintComponent[0];
                    if (enchantId == QuiverBlueprints.ItemId && bp is BlueprintItemEquipmentUsable quiver)
                        ApplyUsableVisuals(quiver, null);
                    try { bp.OnEnable(); } catch {}

                    object dummy;
                    OwlcatModificationsManager.Instance.OnResourceLoaded(bp, bp.AssetGuid.ToString(), out dummy);
                    ResourcesLibrary.BlueprintsCache.AddCachedBlueprint(bp.AssetGuid, bp);
                    InjectedGuids.Add(bp.AssetGuid);
                    Main.ModEntry.Logger.Log($"[DYNAMIC_ENCHANT] Registered fallback placeholder blueprint: {bp.name} ({bp.AssetGuid}) of type {bpType.Name}");
                }
            }
            catch (Exception ex)
            {
                Main.ModEntry.Logger.Error($"[CRITICAL] [DYNAMIC_ENCHANT] Failed to create placeholder blueprint for {guid}: {ex}");
            }
            return bp;
        }

        private static BlueprintScriptableObject CreateDynamicBlueprint(CustomEnchantmentData model, BlueprintGuid guid, List<int> paramValues, int mask)
        {
            if (model.EnchantId == "007") return BuildComplexMetamagicRod(model, null, guid, paramValues, mask) as BlueprintScriptableObject;
            Main.ModEntry.Logger.Log($"[DYNAMIC_ENCHANT] Starting creation of {Helpers.GetLocalizedString(model.BaseName ?? model.NameCompleted)} for GUID {guid} (Mask: 0x{mask:X3})");
            BlueprintScriptableObject bp = null;
            try {
                switch (model.Type)
                {
                    case "Weapon":
                    case "WeaponEnchantment": bp = Activator.CreateInstance(typeof(BlueprintWeaponEnchantment)) as BlueprintScriptableObject; break;
                    case "Armor":
                    case "ArmorEnchantment": bp = Activator.CreateInstance(typeof(BlueprintArmorEnchantment)) as BlueprintScriptableObject; break;
                    case "Other":
                    case "EquipmentEnchantment": bp = Activator.CreateInstance(typeof(BlueprintEquipmentEnchantment)) as BlueprintScriptableObject; break;
                    case "Feature": bp = Activator.CreateInstance(typeof(BlueprintFeature)) as BlueprintScriptableObject; break;
                    case "UsableItem": bp = Activator.CreateInstance(Type.GetType("Kingmaker.Blueprints.Items.Equipment.BlueprintItemEquipmentUsable, Assembly-CSharp")) as BlueprintScriptableObject; break;
                    case "ActivatableAbility": bp = Activator.CreateInstance(Type.GetType("Kingmaker.UnitLogic.ActivatableAbilities.BlueprintActivatableAbility, Assembly-CSharp")) as BlueprintScriptableObject; break;
                    case "Buff": bp = Activator.CreateInstance(typeof(BlueprintBuff)) as BlueprintScriptableObject; break;
                    case "AbilityResource": bp = Activator.CreateInstance(typeof(BlueprintAbilityResource)) as BlueprintScriptableObject; break;
                }
                
                if (bp == null) {
                    Main.ModEntry.Logger.Error($"[DYNAMIC_ENCHANT] FATAL: Could not create instance for type {model.Type}");
                    return null;
                }
 
                // (Le cas 007 est déjà géré au début de la fonction)
            } catch (Exception ex) {
                Main.ModEntry.Logger.Error($"[DYNAMIC_ENCHANT] Blueprint instantiation failed: {ex}");
                return null;
            }

            if (bp == null) return null;

            bp.name = $"Dynamic_{model.EnchantId}_{guid}";
            bp.AssetGuid = guid;

            // Injection des composants avec filtrage par masque
            var components = new List<BlueprintComponent>();
            var indexMap = new Dictionary<int, int>(); // Map entre l'index JSON et l'index réel dans le blueprint

            for (int i = 0; i < model.Components.Count; i++)
            {
                // Vérification du masque (uniquement pour les Features)
                if (bp is BlueprintFeature && (mask & (1 << i)) == 0) continue;

                object compObj = model.Components[i];
                object actualComp = compObj;

                // Résolution par ID si c'est une string (Bibliothèque)
                if (compObj is string compId)
                {
                    if (ComponentLibrary.TryGetValue(compId, out object libComp)) {
                        actualComp = libComp;
                    } else {
                        Main.ModEntry.Logger.Error($"[DYNAMIC_ENCHANT] Component ID '{compId}' not found in library!");
                        continue;
                    }
                }

                if (actualComp == null) continue;

                try
                {
                    var settings = new JsonSerializerSettings { 
                        ContractResolver = new OwlcatContractResolver(),
                        TypeNameHandling = TypeNameHandling.All
                    };
                    settings.Converters.Add(new BlueprintReferenceConverter());

                    // Clonage profond du composant pour éviter de modifier la source
                    var json = JsonConvert.SerializeObject(actualComp, settings);
                    var clone = JsonConvert.DeserializeObject(json, actualComp.GetType(), settings) as BlueprintComponent;
                    
                    if (clone != null)
                    {
                        clone.name = $"${clone.GetType().Name}${Guid.NewGuid()}";
                        clone.OwnerBlueprint = bp;

                        try
                        {
                            var onDes = typeof(BlueprintComponent).GetMethod("OnDeserialized", BindingFlags.Instance | BindingFlags.NonPublic);
                            onDes?.Invoke(clone, new object[] { new System.Runtime.Serialization.StreamingContext() });
                        }
                        catch {}

                        indexMap[i] = components.Count;
                        components.Add(clone);
                        Main.ModEntry.Logger.Log($"[DYNAMIC_ENCHANT] Added component {i} ({clone.GetType().Name}) to blueprint.");
                    }
                }
                catch (Exception ex)
                {
                    Main.ModEntry.Logger.Error($"[DYNAMIC_ENCHANT] Error cloning component {i}: {ex}");
                }
            }

            bp.ComponentsArray = components.ToArray();

            // Règle : un AttackStatReplacement (fait) dont la liste de types d'arme est vide vaut « toutes les armes ».
            // Le composant du jeu n'a pas d'option « toutes les armes » : sans liste (CheckWeaponTypes faux), il exige
            // une sous-catégorie. On y pose tous les types d'arme chargés dans le cache du jeu.
            if (bp is BlueprintUnitFact)
            {
                foreach (var attackStat in bp.ComponentsArray.OfType<Kingmaker.UnitLogic.FactLogic.AttackStatReplacement>())
                {
                    if (!attackStat.CheckWeaponTypes || attackStat.WeaponTypes.Length > 0) continue;
                    var weaponTypes = new List<BlueprintWeaponTypeReference>();
                    try
                    {
                        ResourcesLibrary.BlueprintsCache.ForEachLoaded((loadedGuid, loaded) =>
                        {
                            if (loaded is Kingmaker.Blueprints.Items.Weapons.BlueprintWeaponType weaponType)
                                weaponTypes.Add(weaponType.ToReference<BlueprintWeaponTypeReference>());
                        });
                    }
                    catch (Exception ex)
                    {
                        Main.ModEntry.Logger.Error($"[CUSTOM_ENCHANTS] Types d'arme incomplets pour '{bp.name}' : {ex.Message}");
                    }
                    SetFieldOrLog(typeof(Kingmaker.UnitLogic.FactLogic.AttackStatReplacement), "m_WeaponTypes", attackStat, weaponTypes.ToArray(), blueprintName: bp.name);
                    Main.ModEntry.Logger.Log($"[DYNAMIC_ENCHANT] '{bp.name}' : caractéristique d'attaque remplacée sur {weaponTypes.Count} types d'arme.");
                }
            }

            Main.ModEntry.Logger.Log($"[DYNAMIC_ENCHANT] BP {bp.name} has {bp.ComponentsArray.Length} components.");

            // Appel de l'initialisation globale sur le blueprint (cela réveille les composants)
            try { bp.OnEnable(); } catch (Exception ex) { Main.ModEntry.Logger.Warning($"OnEnable failed for {bp.name}: {ex.Message}"); }

            // Initialisation des textes
            // --- ALIGNEMENT DES PARAMÈTRES POUR LES PLAGES VARIABLES ---
            var alignedParams = new List<int>();
            int rawIdx = 0;
            for (int i = 0; i < model.DynamicParams.Count; i++)
            {
                if (rawIdx >= paramValues.Count) break;
                var p = model.DynamicParams[i];
                if (p.Type == "Spell")
                {
                    if (rawIdx + 3 < paramValues.Count)
                    {
                        byte[] hashBytes = new byte[] {
                            (byte)paramValues[rawIdx],
                            (byte)paramValues[rawIdx + 1],
                            (byte)paramValues[rawIdx + 2],
                            (byte)paramValues[rawIdx + 3]
                        };
                        uint hash = BitConverter.ToUInt32(hashBytes, 0);
                        alignedParams.Add((int)hash);
                        rawIdx += 4;
                    }
                    else
                    {
                        alignedParams.Add(0);
                        rawIdx += 1;
                    }
                }
                else
                {
                    alignedParams.Add(paramValues[rawIdx]);
                    rawIdx += 1;
                }
            }

            // --- RÉSOLUTION DES PARAMÈTRES POUR LE NOMMAGE ---
            var replacements = new Dictionary<string, string>();
            for (int i = 0; i < model.DynamicParams.Count && i < alignedParams.Count; i++)
            {
                var p = model.DynamicParams[i];
                var val = alignedParams[i];
                string resolvedVal = val.ToString();

                if (p.Type == "Spell")
                {
                    uint hash = (uint)val;
                    if (SpellScanner.HashToGuid.TryGetValue(hash, out string spellGuid) && SpellScanner.AvailableSpells.TryGetValue(spellGuid, out var spellData))
                    {
                        resolvedVal = spellData.Name;
                    }
                    else
                    {
                        resolvedVal = "Unknown Spell";
                    }
                }
                // Si c'est un Enum, on essaie de récupérer le nom localisé
                else if (p.Type == "Enum" && !string.IsNullOrEmpty(p.EnumTypeName))
                {
                    try {
                        var enumType = Type.GetType(p.EnumTypeName);
                        if (enumType != null) {
                            string enumName = Enum.GetName(enumType, val);
                            
                            // Support des noms virtuels (SaveAll...)
                            if (string.IsNullOrEmpty(enumName) && p.EnumOverrides != null) {
                                foreach (var ovr in p.EnumOverrides) {
                                    int? ovrValue = null;
                                    if (ovr.Value is Newtonsoft.Json.Linq.JObject jo && jo["Value"] != null) ovrValue = (int)jo["Value"];
                                    else if (ovr.Value is EnumOverrideData eod) ovrValue = eod.Value;
                                    else if (ovr.Value is Dictionary<string, object> dict && dict.TryGetValue("Value", out object v)) ovrValue = Convert.ToInt32(v);

                                    if (ovrValue.HasValue && ovrValue.Value == val) {
                                        enumName = ovr.Key;
                                        break;
                                    }
                                }
                            }

                            if (enumName == "None" || val == 0) {
                                resolvedVal = "";
                            } else if (!string.IsNullOrEmpty(enumName)) {
                                if (p.EnumOverrides != null && p.EnumOverrides.TryGetValue(enumName, out object ovrObj))
                                {
                                    string defaultFallback = p.EnumTypeName.Contains("DamageEnergyType") 
                                        ? Helpers.GetString("energy_" + enumName, enumName) 
                                        : Helpers.GetString("ui_enum_" + enumName, enumName);
                                    resolvedVal = Helpers.GetLocalizedString(ovrObj, null, defaultFallback);
                                }
                                else if (p.EnumTypeName.Contains("DamageEnergyType"))
                                    resolvedVal = Helpers.GetString("energy_" + enumName, enumName);
                                else
                                    resolvedVal = Helpers.GetString("ui_enum_" + enumName, enumName);
                            }
                        }
                    } catch { }
                }
                
                Main.ModEntry.Logger.Log($"[DYNAMIC_ENCHANT] Resolved parameter '{p.Name}': {val} -> '{resolvedVal}'");
                replacements[p.Name] = resolvedVal;
            }

            string finalName = Helpers.GetLocalizedString(model.NameCompleted ?? model.BaseName, replacements);
            
            // Nettoyage des doubles espaces (si certains enums étaient vides/None)
            while (finalName.Contains("  ")) finalName = finalName.Replace("  ", " ");
            finalName = finalName.Trim();

            string prefix = model.Prefix != null ? Helpers.GetLocalizedString(model.Prefix, replacements) : "";
            string suffix = model.Suffix != null ? Helpers.GetLocalizedString(model.Suffix, replacements) : "";

            if (!string.IsNullOrEmpty(prefix) && !finalName.StartsWith(prefix)) 
                finalName = prefix + " " + finalName;
            
            if (!string.IsNullOrEmpty(suffix) && !finalName.Contains(suffix)) 
                finalName = finalName + " " + suffix;

            finalName = finalName.Replace("  ", " ").Trim();
            string staticDesc = !string.IsNullOrEmpty(model.EnchantDescKey) ? Helpers.GetString(model.EnchantDescKey, "") : "";

            if (bp is BlueprintItemEnchantment ench)
            {
                var tEnch = typeof(BlueprintItemEnchantment);
                SetFieldOrLog(tEnch, "m_EnchantName", ench, Helpers.CreateString($"{bp.name}.Name", finalName));
                SetFieldOrLog(tEnch, "m_Description", ench, Helpers.CreateString($"{bp.name}.Desc", staticDesc));
                SetFieldOrLog(tEnch, "m_Prefix", ench, Helpers.CreateString($"{bp.name}.Prefix", Helpers.GetLocalizedString(model.Prefix, replacements) ?? ""));
                SetFieldOrLog(tEnch, "m_Suffix", ench, Helpers.CreateString($"{bp.name}.Suffix", Helpers.GetLocalizedString(model.Suffix, replacements) ?? ""));
                SetFieldOrLog(tEnch, "m_EnchantmentCost", ench, model.EnchantmentCost);
            }
            else if (bp is BlueprintFeature featData)
            {
                var tFact = typeof(BlueprintUnitFact);
                SetFieldOrLog(tFact, "m_DisplayName", featData, Helpers.CreateString($"{bp.name}.Name", finalName));
                SetFieldOrLog(tFact, "m_Description", featData, Helpers.CreateString($"{bp.name}.Desc", staticDesc));
            }
            else if (bp is BlueprintItem itemData)
            {
                var tItem = typeof(BlueprintItem);
                SetFieldOrLog(tItem, "m_DisplayNameText", itemData, Helpers.CreateString($"{bp.name}.Name", finalName));
                SetFieldOrLog(tItem, "m_DescriptionText", itemData, Helpers.CreateString($"{bp.name}.Desc", staticDesc));
            }
            else if (bp is BlueprintActivatableAbility actAbilityData)
            {
                var tFact = typeof(BlueprintUnitFact);
                SetFieldOrLog(tFact, "m_DisplayName", actAbilityData, Helpers.CreateString($"{bp.name}.Name", finalName));
                SetFieldOrLog(tFact, "m_Description", actAbilityData, Helpers.CreateString($"{bp.name}.Desc", staticDesc));

                if (model.EnchantId == "103" || model.EnchantId == "106")
                {
                    actAbilityData.ActivationType = AbilityActivationType.Immediately;
                    actAbilityData.DeactivateImmediately = true;
                }
            }
            else if (bp is BlueprintBuff buffData)
            {
                var tFact = typeof(BlueprintUnitFact);
                SetFieldOrLog(tFact, "m_DisplayName", buffData, Helpers.CreateString($"{bp.name}.Name", finalName));
                SetFieldOrLog(tFact, "m_Description", buffData, Helpers.CreateString($"{bp.name}.Desc", staticDesc));
            }

            // --- LIAISONS SPÉCIALES (RODS & RESOURCES) ---
            if (bp is BlueprintItemEquipmentUsable usableItem)
            {
                var abilityGuid = DynamicGuidHelper.GenerateGuid("103", paramValues.ToArray(), false, mask);
                GetOrBuildDynamicBlueprint(abilityGuid);
                var abilityRef = new BlueprintActivatableAbilityReference();
                abilityRef.ReadGuidFromGuid(abilityGuid);
                usableItem.m_ActivatableAbility = abilityRef;
            }

            if (bp is BlueprintActivatableAbility abilityLink)
            {
                // Liaison Resource -> Ability (si présent)
                var resLogic = abilityLink.ComponentsArray.OfType<ActivatableAbilityResourceLogic>().FirstOrDefault();
                if (resLogic != null)
                {
                    var resGuid = DynamicGuidHelper.GenerateGuid("105", paramValues.ToArray(), false, mask);
                    GetOrBuildDynamicBlueprint(resGuid);
                    
                    var resRef = new BlueprintAbilityResourceReference();
                    resRef.ReadGuidFromGuid(resGuid);
                    
                    SetFieldOrLog(resLogic.GetType(), "m_RequiredResource", resLogic, resRef, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public, bp.name);
                    Main.ModEntry.Logger.Log($"[DYNAMIC_ENCHANT] Linked Resource {resGuid} to Ability {bp.name}");
                }
            }

            if (bp is BlueprintBuff buffTarget)
            {
                var rodComp = buffTarget.ComponentsArray.OfType<MetamagicRodMechanics>().FirstOrDefault();
                if (rodComp != null)
                {
                    var abilityGuid = DynamicGuidHelper.GenerateGuid("103", paramValues.ToArray(), false, mask);
                    var abilityRef = new BlueprintActivatableAbilityReference();
                    abilityRef.ReadGuidFromGuid(abilityGuid);
                    
                    SetFieldOrLog(rodComp.GetType(), "m_RodAbility", rodComp, abilityRef, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public, bp.name);
                }
            }

            if (bp is BlueprintFeature featComp)
            {
                // --- CAS SPÉCIAL : BONUS AUX JETS DE SAUVEGARDE (101) ---
                if (model.EnchantId == "101")
                {
                    var statVal = paramValues.Count > 0 ? paramValues[0] : 0;
                    var valueVal = paramValues.Count > 2 ? paramValues[2] : 0;
                    var saveComps = featComp.ComponentsArray.OfType<AddStatBonus>().ToArray();
                    if (saveComps.Length >= 3)
                    {
                        if (statVal == 99) // TOUS (99 pour éviter le débordement à 255)
                        {
                            saveComps[0].Stat = StatType.SaveFortitude; saveComps[0].Value = valueVal;
                            saveComps[1].Stat = StatType.SaveReflex; saveComps[1].Value = valueVal;
                            saveComps[2].Stat = StatType.SaveWill; saveComps[2].Value = valueVal;
                            Main.ModEntry.Logger.Log($"[DYNAMIC_ENCHANT] Applied ALL SAVES bonus (+{valueVal})");
                        }
                        else
                        {
                            saveComps[0].Stat = (StatType)statVal; saveComps[0].Value = valueVal;
                            saveComps[1].Value = 0;
                            saveComps[2].Value = 0;
                            Main.ModEntry.Logger.Log($"[DYNAMIC_ENCHANT] Applied SINGLE SAVE bonus (Stat={(StatType)statVal}, Value={valueVal})");
                        }
                    }
                }

                var addFacts = featComp.ComponentsArray.OfType<AddFacts>().FirstOrDefault();
                if (addFacts != null)
                {
                    // Si c'est le modèle 107 (Feature Chargée), on lie vers l'Ability 106
                    string abilityId = model.EnchantId == "107" ? "106" : "103";
                    var abilityGuid = DynamicGuidHelper.GenerateGuid(abilityId, paramValues.ToArray(), false, mask);
                    GetOrBuildDynamicBlueprint(abilityGuid);
                    
                    var factRef = new BlueprintUnitFactReference();
                    factRef.ReadGuidFromGuid(abilityGuid);
                    addFacts.m_Facts = new BlueprintUnitFactReference[] { factRef };
                    Main.ModEntry.Logger.Log($"[DYNAMIC_ENCHANT] Linked Fact {abilityGuid} to Feature {bp.name}");
                }
            }

            // Application des paramètres dynamiques aux composants via indexMap
            for (int i = 0; i < model.DynamicParams.Count && i < alignedParams.Count; i++)
            {
                var p = model.DynamicParams[i];
                var val = alignedParams[i];

                if (p.Type == "Spell") continue; // Les paramètres de sort sont gérés via Harmony, pas via injection de composant

                // Paramètre sans champ cible (Charges, CasterLevel, SpellLevel, DC du 013) : consommé par les formules
                // et par les patches de sortilèges via le GUID ; rien à poser sur un composant.
                if (string.IsNullOrEmpty(p.FieldName)) continue;

                if (p.ComponentIndex == -1)
                {
                    // Injection dans TOUS les composants actifs
                    foreach (var c in bp.ComponentsArray)
                    {
                        ApplyValueToField(c, p.FieldName, val);
                    }
                    Main.ModEntry.Logger.Log($"[DYNAMIC_ENCHANT] Injected parameter '{p.Name}' (Value={val}) into ALL {bp.ComponentsArray.Length} components.");
                }
                else if (p.ComponentIndex >= 0)
                {
                    if (indexMap.TryGetValue(p.ComponentIndex, out int actualIdx))
                    {
                        var c = bp.ComponentsArray[actualIdx];
                        Main.ModEntry.Logger.Log($"[DYNAMIC_ENCHANT] Injecting parameter '{p.Name}': Value={val} into {p.FieldName} of {c.GetType().Name}");
                        ApplyValueToField(c, p.FieldName, val);
                    }
                    else
                    {
                        Main.ModEntry.Logger.Log($"[DYNAMIC_ENCHANT] Parameter '{p.Name}' skipped: component {p.ComponentIndex} is inactive.");
                    }
                }
            }

            // --- AUTO-GÉNÉRATION DE LA DESCRIPTION (si aucune description statique n'est fournie) ---
            if (string.IsNullOrEmpty(staticDesc))
            {
                string generated = EnchantmentDescriptionGenerator.Generate(bp);
                if (!string.IsNullOrEmpty(generated))
                {
                    var field = bp.GetType().GetField("m_Description", BindingFlags.Instance | BindingFlags.NonPublic) 
                                ?? bp.GetType().GetField("m_Description", BindingFlags.Instance | BindingFlags.Public);
                    
                    if (field != null)
                    {
                        field.SetValue(bp, Helpers.CreateString($"{bp.name}.Desc", generated));
                        Main.ModEntry.Logger.Log($"[DYNAMIC_ENCHANT] Auto-generated description for {bp.name}");
                    }
                }
            }

            // Gestion spéciale pour les références circulaires (ex: Enchantment -> Feature)
            if (bp is BlueprintItemEnchantment itemEnch)
            {
                var featureComp = itemEnch.ComponentsArray.OfType<AddUnitFeatureEquipment>().FirstOrDefault();
                string targetId = model.FeatureModelId ?? model.EnchantId;
                // Sans modèle de fait pour la cible (cas du 013, dont le sort vient des patches de sortilèges), le
                // composant n'ajouterait au porteur qu'un fait de remplacement « [Missing Feature] » : on le retire.
                if (featureComp != null && GetModelById(targetId, true) == null)
                {
                    itemEnch.ComponentsArray = itemEnch.ComponentsArray.Where(c => c != featureComp).ToArray();
                    Main.ModEntry.Logger.Log($"[DYNAMIC_ENCHANT] No feature model '{targetId}' for '{bp.name}': equipment feature component removed.");
                    featureComp = null;
                }
                if (featureComp != null)
                {
                    var featGuid = DynamicGuidHelper.GenerateGuid(targetId, paramValues.ToArray(), true, mask);
                    Main.ModEntry.Logger.Log($"[DYNAMIC_ENCHANT] Linking to Feature GUID: {featGuid}");
                    
                    // On s'assure que la feature est construite
                    GetOrBuildDynamicBlueprint(featGuid); 

                    // On met à jour la référence dans le composant
                    var featRef = new BlueprintFeatureReference();
                    featRef.ReadGuidFromGuid(featGuid);
                    if (SetFieldOrLog(featureComp.GetType(), "m_Feature", featureComp, featRef, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, bp.name))
                    {
                        Main.ModEntry.Logger.Log($"[DYNAMIC_ENCHANT] Successfully linked feature {featGuid} to enchantment {bp.name}");
                    }
                }
            }

            object dummy;
            OwlcatModificationsManager.Instance.OnResourceLoaded(bp, bp.AssetGuid.ToString(), out dummy);
            ResourcesLibrary.BlueprintsCache.AddCachedBlueprint(bp.AssetGuid, bp);
            InjectedGuids.Add(bp.AssetGuid);
            Main.ModEntry.Logger.Log($"[DYNAMIC_ENCHANT] SUCCESSFULLY CREATED AND INJECTED: {bp.name} ({bp.AssetGuid})");

            _dynamicCache[guid.ToString()] = bp;
            return bp;
        }

        // Suppression de la méthode déplacée dans Helpers
        private static void ApplyValueToField(object target, string fieldPath, int value)
        {
            var parts = fieldPath.Split('.');
            object current = target;
            
            // On garde une trace des parents et des champs pour pouvoir "remonter" les modifications si on croise des structs
            var parents = new List<object>();
            var fields = new List<FieldInfo>();
            
            parents.Add(target);

            for (int i = 0; i < parts.Length - 1; i++)
            {
                var fieldName = parts[i];
                var field = current.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                         ?? current.GetType().GetField("m_" + fieldName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                
                if (field == null)
                {
                    Main.ModEntry.Logger.Warning($"[DYNAMIC_ENCHANT] Field path not found: {fieldName} in {current.GetType().Name} (skipping)");
                    return;
                }

                fields.Add(field);
                object next = field.GetValue(current);
                
                if (next == null)
                {
                    try {
                        next = Activator.CreateInstance(field.FieldType);
                        field.SetValue(current, next);
                    } catch {
                        Main.ModEntry.Logger.Error($"[DYNAMIC_ENCHANT] Null intermediate value and could not instantiate: {fieldName}");
                        return;
                    }
                }
                
                current = next;
                parents.Add(current);
            }

            var lastFieldName = parts.Last();
            var lastField = current.GetType().GetField(lastFieldName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                         ?? current.GetType().GetField("m_" + lastFieldName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            
            if (lastField != null)
            {
                if (lastField.FieldType.IsEnum)
                {
                    if (Attribute.IsDefined(lastField.FieldType, typeof(FlagsAttribute)))
                    {
                        int currentVal = 0;
                        try { currentVal = Convert.ToInt32(lastField.GetValue(current)); } catch { }
                        lastField.SetValue(current, Enum.ToObject(lastField.FieldType, currentVal | value));
                    }
                    else
                    {
                        lastField.SetValue(current, Enum.ToObject(lastField.FieldType, value));
                    }
                }
                else
                {
                    lastField.SetValue(current, Convert.ChangeType(value, lastField.FieldType));
                }

                // --- CRITIQUE : Remontée des modifications pour les structs ---
                // Si 'current' est un struct, il a été modifié dans sa version "boxée". 
                // On doit le ré-assigner à son parent, et ainsi de suite.
                for (int i = parents.Count - 2; i >= 0; i--)
                {
                    var p = parents[i];
                    var f = fields[i];
                    var child = parents[i + 1];
                    
                    if (p.GetType().IsValueType || child.GetType().IsValueType)
                    {
                        f.SetValue(p, child);
                    }
                    else break; // Si on arrive sur une classe, plus besoin de remonter
                }

                Main.ModEntry.Logger.Log($"[DYNAMIC_ENCHANT] Successfully set {lastField.Name} to {value}");
            }
            else
            {
                Main.ModEntry.Logger.Warning($"[DYNAMIC_ENCHANT] Field not found: {lastFieldName} in {current.GetType().Name} (skipping)");
            }
        }
        public static BlueprintItemEquipmentUsable GetOrBuildScroll(SpellData spellData, int cl, int sl)
        {
            int[] hash = GetSpellHash(spellData.Guid);
            int[] parameters = new int[] { hash[0], hash[1], hash[2], hash[3], cl, sl };
            BlueprintGuid guid = DynamicGuidHelper.GenerateGuid("903", parameters);
            
            var existing = ResourcesLibrary.TryGetBlueprint(guid) as BlueprintItemEquipmentUsable;
            if (existing != null) return existing;

            Main.ModEntry.Logger.Log($"[SCROLL-BUILD] Building new scroll: {spellData.Name} (CL:{cl}, SL:{sl})");

            var spell = ResourcesLibrary.TryGetBlueprint(BlueprintGuid.Parse(spellData.Guid)) as BlueprintAbility;
            if (spell == null) return null;

            var bp = Activator.CreateInstance(Type.GetType("Kingmaker.Blueprints.Items.Equipment.BlueprintItemEquipmentUsable, Assembly-CSharp")) as BlueprintItemEquipmentUsable;
            bp.name = $"Scroll_{spell.name}_{cl}_{sl}";
            bp.AssetGuid = guid;

            // Propriétés de base du parchemin
            bp.Type = UsableItemType.Scroll;
            bp.m_Ability = spell.ToReference<BlueprintAbilityReference>();
            bp.CasterLevel = cl;
            bp.SpellLevel = sl;
            bp.Charges = 1;
            bp.SpendCharges = true;
            bp.RestoreChargesOnRest = false;

            // Visuel et Identification (via Réflexion car privés dans BlueprintItem)
            var itemType = typeof(BlueprintItem);
            SetFieldOrLog(itemType, "m_Icon", bp, spell.Icon);
            SetFieldOrLog(itemType, "m_DisplayNameText", bp, Helpers.CreateString($"{bp.name}.Name", $"Scroll of {spell.Name}"));
            SetFieldOrLog(itemType, "m_DescriptionText", bp, spell.m_Description);
            SetFieldOrLog(itemType, "m_Weight", bp, 0.2f);
            SetFieldOrLog(itemType, "m_Cost", bp, 10); // Prix de base symbolique, recalculé par le jeu

            // Visuels de ceinture et porté (BUG-025)
            ApplyUsableVisuals(bp, GetUsableVisualTemplate(UsableItemType.Scroll, bp.name));

            // Enregistrement
            ResourcesLibrary.BlueprintsCache.AddCachedBlueprint(guid, bp);
            Main.ModEntry.Logger.Log($"[SCROLL-BUILD] Registered dynamic scroll GUID: {guid}");

            return bp;
        }

        public static BlueprintItemEquipmentUsable GetOrBuildWand(SpellData spellData, int cl, int sl)
        {
            int[] hash = GetSpellHash(spellData.Guid);
            int[] parameters = new int[] { hash[0], hash[1], hash[2], hash[3], cl, sl };
            BlueprintGuid guid = DynamicGuidHelper.GenerateGuid("901", parameters);
            
            var existing = ResourcesLibrary.TryGetBlueprint(guid) as BlueprintItemEquipmentUsable;
            if (existing != null) return existing;

            Main.ModEntry.Logger.Log($"[WAND-BUILD] Building new wand: {spellData.Name} (CL:{cl}, SL:{sl})");

            var spell = ResourcesLibrary.TryGetBlueprint(BlueprintGuid.Parse(spellData.Guid)) as BlueprintAbility;
            if (spell == null) return null;

            var bp = Activator.CreateInstance(Type.GetType("Kingmaker.Blueprints.Items.Equipment.BlueprintItemEquipmentUsable, Assembly-CSharp")) as BlueprintItemEquipmentUsable;
            bp.name = $"Wand_{spell.name}_{cl}_{sl}";
            bp.AssetGuid = guid;

            bp.Type = UsableItemType.Wand;
            bp.m_Ability = spell.ToReference<BlueprintAbilityReference>();
            bp.CasterLevel = cl;
            bp.SpellLevel = sl;
            bp.Charges = 50;
            bp.SpendCharges = true;
            bp.RestoreChargesOnRest = false;

            var itemType = typeof(BlueprintItem);
            SetFieldOrLog(itemType, "m_Icon", bp, spell.Icon);
            SetFieldOrLog(itemType, "m_DisplayNameText", bp, Helpers.CreateString($"{bp.name}.Name", $"Wand of {spell.Name}"));
            SetFieldOrLog(itemType, "m_DescriptionText", bp, spell.m_Description);
            SetFieldOrLog(itemType, "m_Weight", bp, 1.0f);
            SetFieldOrLog(itemType, "m_Cost", bp, 100);

            // Visuals: fixed game template, no more live cache scan (BUG-025)
            ApplyUsableVisuals(bp, GetUsableVisualTemplate(UsableItemType.Wand, bp.name));

            ResourcesLibrary.BlueprintsCache.AddCachedBlueprint(guid, bp);
            return bp;
        }

        public static BlueprintItemEquipmentUsable GetOrBuildPotion(SpellData spellData, int cl, int sl)
        {
            int[] hash = GetSpellHash(spellData.Guid);
            int[] parameters = new int[] { hash[0], hash[1], hash[2], hash[3], cl, sl };
            BlueprintGuid guid = DynamicGuidHelper.GenerateGuid("902", parameters);
            
            var existing = ResourcesLibrary.TryGetBlueprint(guid) as BlueprintItemEquipmentUsable;
            if (existing != null) return existing;

            Main.ModEntry.Logger.Log($"[POTION-BUILD] Building new potion: {spellData.Name} (CL:{cl}, SL:{sl})");

            var spell = ResourcesLibrary.TryGetBlueprint(BlueprintGuid.Parse(spellData.Guid)) as BlueprintAbility;
            if (spell == null) return null;

            var bp = Activator.CreateInstance(Type.GetType("Kingmaker.Blueprints.Items.Equipment.BlueprintItemEquipmentUsable, Assembly-CSharp")) as BlueprintItemEquipmentUsable;
            bp.name = $"Potion_{spell.name}_{cl}_{sl}";
            bp.AssetGuid = guid;

            bp.Type = UsableItemType.Potion;
            bp.m_Ability = spell.ToReference<BlueprintAbilityReference>();
            bp.CasterLevel = cl;
            bp.SpellLevel = sl;
            bp.Charges = 1;
            bp.SpendCharges = true;
            bp.RestoreChargesOnRest = false;

            var itemType = typeof(BlueprintItem);
            SetFieldOrLog(itemType, "m_Icon", bp, spell.Icon);
            SetFieldOrLog(itemType, "m_DisplayNameText", bp, Helpers.CreateString($"{bp.name}.Name", $"Potion of {spell.Name}"));
            SetFieldOrLog(itemType, "m_DescriptionText", bp, spell.m_Description);
            SetFieldOrLog(itemType, "m_Weight", bp, 0.5f);

            // Visuels de ceinture et porté (BUG-025)
            ApplyUsableVisuals(bp, GetUsableVisualTemplate(UsableItemType.Potion, bp.name));
                    ResourcesLibrary.BlueprintsCache.AddCachedBlueprint(guid, bp);
            return bp;
        }

        // BUG-025 : un objet bâti en mémoire n'a pas de visuel de ceinture. Le jeu lit m_BeltItemPrefab (PrefabLink)
        // pour chaque objet en emplacement rapide (UnitViewHandsEquipment.UpdateBeltPrefabs) : nul, il lève une
        // exception. Un blueprint chargé du jeu a toujours un PrefabLink, fût-il vide. On recopie les visuels d'un
        // objet du jeu de même type ; sans modèle, un PrefabLink vide, que le jeu filtre sans erreur.
        internal static void ApplyUsableVisuals(BlueprintItemEquipmentUsable bp, BlueprintItemEquipmentUsable template)
        {
            var usableType = typeof(BlueprintItemEquipmentUsable);
            var equipmentType = typeof(Kingmaker.Blueprints.Items.Equipment.BlueprintItemEquipment);

            var beltPrefab = template != null
                ? GetFieldOrLog(usableType, "m_BeltItemPrefab", bp, blueprintName: bp.name)?.GetValue(template) as Kingmaker.ResourceLinks.PrefabLink
                : null;
            SetFieldOrLog(usableType, "m_BeltItemPrefab", bp, beltPrefab ?? new Kingmaker.ResourceLinks.PrefabLink(), blueprintName: bp.name);

            if (template != null)
            {
                SetFieldOrLog(equipmentType, "m_EquipmentEntity", bp, template.m_EquipmentEntity, blueprintName: bp.name);
            }
        }

        // Modèles visuels du jeu, un par type d'objet utilisable fabriqué (jeu de base, hors DLC).
        private static readonly Dictionary<UsableItemType, string> UsableVisualTemplates = new Dictionary<UsableItemType, string>
        {
            { UsableItemType.Wand, "a8db27761a048c54bbdc048e2c7a932e" },   // WandOfMagicMissile11
            { UsableItemType.Potion, "d52566ae8cbe8dc4dae977ef51c27d91" }, // PotionOfCureLightWounds
            { UsableItemType.Scroll, "cd635d5720937b044a354dba17abad8d" }   // ScrollOfCureLightWounds
        };

        private static BlueprintItemEquipmentUsable GetUsableVisualTemplate(UsableItemType type, string blueprintName)
        {
            if (!UsableVisualTemplates.TryGetValue(type, out string templateGuid)) return null;
            var template = ResourcesLibrary.TryGetBlueprint(BlueprintGuid.Parse(templateGuid)) as BlueprintItemEquipmentUsable;
            if (template == null)
            {
                Main.ModEntry.Logger.Error($"[ITEM-BUILD] Modèle visuel introuvable pour '{blueprintName}' ({type}, {templateGuid}) : visuel de ceinture vide.");
            }
            return template;
        }

        // Journalise un champ attendu introuvable (échec de réflexion) au lieu de le passer en silence.
        private static void LogMissingField(Type type, string fieldName, object target, string blueprintName)
        {
            var owner = blueprintName ?? (target as BlueprintScriptableObject)?.name;
            Main.ModEntry.Logger.Error($"[CUSTOM_ENCHANTS] Champ '{fieldName}' introuvable sur '{type.Name}' : opération ignorée sur le blueprint '{owner}'.");
        }

        // Recherche un champ par réflexion ; renvoie null, après l'avoir journalisé, s'il est introuvable.
        internal static FieldInfo GetFieldOrLog(Type type, string fieldName, object target, BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic, string blueprintName = null)
        {
            var field = type.GetField(fieldName, flags);
            if (field == null) LogMissingField(type, fieldName, target, blueprintName);
            return field;
        }

        // Pose un champ par réflexion ; renvoie faux, après l'avoir journalisé, si le champ est introuvable.
        internal static bool SetFieldOrLog(Type type, string fieldName, object target, object value, BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic, string blueprintName = null)
        {
            var field = GetFieldOrLog(type, fieldName, target, flags, blueprintName);
            if (field == null) return false;
            field.SetValue(target, value);
            return true;
        }

        private static BlueprintScriptableObject BuildComplexMetamagicRod(CustomEnchantmentData model, BlueprintItemEquipmentUsable dummy, BlueprintGuid guid, List<int> paramValues, int mask)
        {
            // Debugging des paramètres reçus
            string pstr = string.Join(", ", paramValues);
            Main.ModEntry.Logger.Log($"[DYNAMIC_ROD] Raw Params received: {pstr}");

            // Format RÉEL reçu : [0:Grade] [1:Charges] [2:Count] [3+:Metamagics]
            int grade      = paramValues.Count > 0 ? Math.Max(0, Math.Min(2, paramValues[0])) : 0;
            int charges    = paramValues.Count > 1 ? paramValues[1] : 3;
            int mCount     = paramValues.Count > 2 ? paramValues[2] : 0;

            Main.ModEntry.Logger.Log($"[DYNAMIC_ROD] Extracted: Grade={grade}, Charges={charges}, mCount={mCount}, Mask=0x{mask:X}");

            string baseName = $"Rod_{guid}";

            // GUIDs avec signature c2af
            int[] subParams = paramValues.ToArray();
            var abilityGuid = DynamicGuidHelper.GenerateGuid("103", subParams, false, mask);
            var buffGuid    = DynamicGuidHelper.GenerateGuid("106", subParams, false, mask);

            // --- DOCUMENTATION DES PIÈGES (Gotchas) ---
            // 1. CLONAGE JSON : Créer des blueprints "from-scratch" via new() ou Helpers.CreateBlueprint
            // provoque des SaveError car il manque des structures internes (m_Context, Ranks, etc.).
            // On clone donc des templates stables via JSON pour garantir l'intégrité de l'objet.
            const string vanillaRodItemGuid    = "6f5d788ee7384e47895bc58a291eec7f"; 
            const string vanillaRodAbilityGuid = "fc7bd8b05d6147aab2d8b4378801db05"; 
            const string vanillaRodBuffGuid    = "41a7f08a27e04909aea1c43cd1895260"; 

            var templateItem    = ResourcesLibrary.TryGetBlueprint(BlueprintGuid.Parse(vanillaRodItemGuid))    as BlueprintItemEquipmentUsable;
            var templateAbility = ResourcesLibrary.TryGetBlueprint(BlueprintGuid.Parse(vanillaRodAbilityGuid)) as BlueprintActivatableAbility;
            var templateBuff    = ResourcesLibrary.TryGetBlueprint(BlueprintGuid.Parse(vanillaRodBuffGuid))    as BlueprintBuff;

            if (templateItem == null || templateAbility == null || templateBuff == null)
            {
                Main.ModEntry.Logger.Error("[DYNAMIC_ROD] FATAL: Could not load vanilla templates.");
                return null;
            }

            var cloneSettings = new Newtonsoft.Json.JsonSerializerSettings { 
                TypeNameHandling = Newtonsoft.Json.TypeNameHandling.All, 
                ContractResolver = new OwlcatContractResolver() 
            };
            cloneSettings.Converters.Add(new BlueprintReferenceConverter());

            BlueprintBuff buff;
            BlueprintActivatableAbility ability;

            try {
                buff    = Newtonsoft.Json.JsonConvert.DeserializeObject<BlueprintBuff>(Newtonsoft.Json.JsonConvert.SerializeObject(templateBuff, cloneSettings), cloneSettings);
                ability = Newtonsoft.Json.JsonConvert.DeserializeObject<BlueprintActivatableAbility>(Newtonsoft.Json.JsonConvert.SerializeObject(templateAbility, cloneSettings), cloneSettings);
            } catch (Exception ex) {
                Main.ModEntry.Logger.Error($"[DYNAMIC_ROD] Clone failed: {ex.Message}");
                return null;
            }

            // 2. FIX SAVE-ERROR (Value cannot be null key) :
            // Lors de la sérialisation, Owlcat crée un ComponentsDictionary. Si un composant cloné
            // a son champ 'name' nul, le dictionnaire crash. On force donc un nom sur chaque composant.
            if (buff.ComponentsArray != null) {
                for (int i = 0; i < buff.ComponentsArray.Length; i++) 
                    if (buff.ComponentsArray[i] != null) buff.ComponentsArray[i].name = $"$RodBuffComp${i}";
            }
            if (ability.ComponentsArray != null) {
                for (int i = 0; i < ability.ComponentsArray.Length; i++) 
                    if (ability.ComponentsArray[i] != null) ability.ComponentsArray[i].name = $"$RodAbilComp${i}";
            }

            // 3. SIGNATURE c2af : Les GUIDs dynamiques doivent commencer par 'c2af' pour que notre 
            // BlueprintConverter personnalisé puisse les intercepter et les reconstruire au chargement.
            buff.name = baseName + "_Buff"; buff.AssetGuid = buffGuid;
            ability.name = baseName + "_Ability"; ability.AssetGuid = abilityGuid;

            // 3. INJECTION DES MÉCANIQUES (Multi-Métamagie)
            // Le composant vanilla ne gère bien qu'une seule métamagie à la fois.
            // Pour supporter le cumul (ex: Empower + Extend), on injecte un composant par effet.
            
            // On nettoie d'abord les composants de mécanique d'origine du clone
            var components = buff.ComponentsArray.ToList();
            components.RemoveAll(c => c is Kingmaker.Designers.Mechanics.Facts.MetamagicRodMechanics);
            
            // On ajoute un composant pour chaque bit de métamagie présent dans le masque
            foreach (Kingmaker.UnitLogic.Abilities.Metamagic m in Enum.GetValues(typeof(Kingmaker.UnitLogic.Abilities.Metamagic)))
            {
                if ((int)m == 0) continue;
                if ((mask & (int)m) != 0)
                {
                    var mComp = new Kingmaker.Designers.Mechanics.Facts.MetamagicRodMechanics();
                    mComp.name = $"$MetamagicRodMechanics${m}";
                    mComp.Metamagic = m;
                    mComp.MaxSpellLevel = (grade == 0 ? 3 : (grade == 1 ? 6 : 9));
                    
                    // Liaison à l'Ability
                    SetFieldOrLog(typeof(Kingmaker.Designers.Mechanics.Facts.MetamagicRodMechanics), "m_RodAbility", mComp, ability.ToReference<BlueprintActivatableAbilityReference>(), blueprintName: buff.name);
                    
                    components.Add(mComp);
                    Main.ModEntry.Logger.Log($"[DYNAMIC_ROD] Added mechanics component for: {m} (MaxLevel={mComp.MaxSpellLevel})");
                }
            }
            buff.ComponentsArray = components.ToArray();

            // Liaison Identités et Buff
            buff.name = baseName + "_Buff"; buff.AssetGuid = buffGuid;
            ability.name = baseName + "_Ability"; ability.AssetGuid = abilityGuid;
            ability.m_Buff = buff.ToReference<BlueprintBuffReference>();
            ability.Group = ActivatableAbilityGroup.MetamagicRod;

            // 4. RESSOURCE : On désactive la consommation de ressource globale (MetamagicRodLesserResource)
            // pour que le sceptre utilise ses propres charges d'item.
            var resLogic = ability.ComponentsArray?.OfType<ActivatableAbilityResourceLogic>().FirstOrDefault();
            if (resLogic == null) {
                resLogic = new ActivatableAbilityResourceLogic();
                resLogic.name = "$ActivatableAbilityResourceLogic$";
                ability.ComponentsArray = (ability.ComponentsArray ?? new Kingmaker.Blueprints.BlueprintComponent[0]).Concat(new[] { resLogic }).ToArray();
            }
            resLogic.SpendType = ActivatableAbilityResourceLogic.ResourceSpendType.None;

            // 5. ITEM STABILITÉ : On utilise Helpers.CreateBlueprint pour l'item car le clonage JSON 
            // intégral de l'item causait des instabilités. On copie juste les visuels.
            var item = Helpers.CreateBlueprint<BlueprintItemEquipmentUsable>(guid.ToString(), baseName);
            item.Type = UsableItemType.Other;
            
            item.Charges = charges;
            ApplyUsableVisuals(item, templateItem); // belt and worn visuals of the template (BUG-025)
            
            item.SpendCharges = true;
            item.RestoreChargesOnRest = true;
            item.m_Ability = null;
            item.m_InventoryEquipSound = templateItem.m_InventoryEquipSound;
            item.m_Icon = templateItem.m_Icon;
            item.m_Weight = templateItem.m_Weight;
            item.m_Cost = templateItem.m_Cost;

            // Liaison Item -> Ability
            SetFieldOrLog(typeof(BlueprintItemEquipment), "m_ActivatableAbility", item, ability.ToReference<BlueprintActivatableAbilityReference>(), BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            SetFieldOrLog(typeof(BlueprintItemEquipment), "m_EquipmentEntity", item, templateItem.m_EquipmentEntity);

            // Injection des textes
            var replacements = new Dictionary<string, string>();
            
            // Grade localisé
            string gradeKey = (grade == 0 ? "ui_grade_lesser" : (grade == 1 ? "ui_grade_normal" : "ui_grade_greater"));
            replacements["Grade"]     = Helpers.GetString(gradeKey, grade == 0 ? "Lesser" : (grade == 1 ? "Normal" : "Greater"));
            replacements["GradeDesc"] = Helpers.GetString(gradeKey + "_desc", "");
            replacements["Charges"]   = charges.ToString();
            
            var mNames = new List<string>();
            // On récupère les noms de métamagie soit via le masque (multi-effet) soit via paramValues
            if (mask != 0)
            {
                foreach (Kingmaker.UnitLogic.Abilities.Metamagic m in Enum.GetValues(typeof(Kingmaker.UnitLogic.Abilities.Metamagic)))
                {
                    if ((int)m != 0 && (mask & (int)m) != 0)
                    {
                        string n = m.ToString();
                        mNames.Add(Helpers.GetString("ui_enum_" + n, n));
                    }
                }
            }
            else
            {
                for (int i = 0; i < mCount; i++) {
                    int index = 3 + i;
                    if (index >= paramValues.Count) break;
                    int val = paramValues[index];
                    if (val == 0) continue;
                    string n = Enum.GetName(typeof(Kingmaker.UnitLogic.Abilities.Metamagic), val) ?? "None";
                    mNames.Add(Helpers.GetString("ui_enum_" + n, n));
                }
            }

            if (mNames.Count == 0) mNames.Add(Helpers.GetString("ui_none", "None"));
            replacements["Metamagic"] = string.Join(", ", mNames);

            // Nom de l'item
            string finalName = Helpers.GetLocalizedString(model.NameCompleted ?? model.BaseName, replacements);
            SetFieldOrLog(typeof(BlueprintItem), "m_DisplayNameText", item, Helpers.CreateString($"{item.name}.Name", finalName));

            // Description de l'item (FIX: <null> description)
            string finalDesc = Helpers.GetLocalizedString("ui_desc_metamagic_rod", replacements);
            SetFieldOrLog(typeof(BlueprintItem), "m_DescriptionText", item, Helpers.CreateString($"{item.name}.Description", finalDesc));

            // 7. EFFET POSÉ SUR LE PORTEUR (FIX BUG-003) : le clonage JSON recrée les références Unity
            // du modèle (shared strings du nom et de la description, Sprite de l'icône) en objets
            // « faux null ». Le buff et la capacité héritent donc d'un nom vide (le jeu retombe sur
            // le name interne « Rod_c2af… ») et d'aucune icône. On les pose explicitement, comme l'item.
            var tRodFact = typeof(BlueprintUnitFact);
            SetFieldOrLog(tRodFact, "m_DisplayName", buff, Helpers.CreateString($"{buff.name}.Name", finalName));
            SetFieldOrLog(tRodFact, "m_Description", buff, Helpers.CreateString($"{buff.name}.Desc", finalDesc));
            SetFieldOrLog(tRodFact, "m_Icon", buff, templateBuff.Icon);

            SetFieldOrLog(tRodFact, "m_DisplayName", ability, Helpers.CreateString($"{ability.name}.Name", finalName));
            SetFieldOrLog(tRodFact, "m_Description", ability, Helpers.CreateString($"{ability.name}.Desc", finalDesc));
            SetFieldOrLog(tRodFact, "m_Icon", ability, templateAbility.Icon);

            // Enregistrement — les GUIDs portent tous la signature c2af, la sauvegarde fonctionnera
            ResourcesLibrary.BlueprintsCache.AddCachedBlueprint(buff.AssetGuid, buff);
            ResourcesLibrary.BlueprintsCache.AddCachedBlueprint(ability.AssetGuid, ability);
            ResourcesLibrary.BlueprintsCache.AddCachedBlueprint(item.AssetGuid, item);

            Main.ModEntry.Logger.Log($"[DYNAMIC_ROD] Created rod '{finalName}' (item={guid}, ability={abilityGuid}, buff={buffGuid})");
            return item;
        }

 
        public static int[] GetSpellHash(string spellGuid)
        {
            if (string.IsNullOrEmpty(spellGuid)) return new int[] { 0, 0, 0, 0 };
            try {
                var guid = BlueprintGuid.Parse(spellGuid);
                byte[] bytes = guid.ToByteArray();
                return new int[] { bytes[0], bytes[1], bytes[2], bytes[3] };
            } catch {
                return new int[] { 0, 0, 0, 0 };
            }
        }

        public static string GetSpellGuidByHash(List<int> vals)
        {
            if (vals.Count < 4) return null;
            try {
                byte[] target = new byte[] { (byte)vals[0], (byte)vals[1], (byte)vals[2], (byte)vals[3] };
                uint hash = BitConverter.ToUInt32(target, 0);
                
                if (SpellScanner.HashToGuid.TryGetValue(hash, out string guid)) return guid;
            } catch {}
            
            return null;
        }
    }
}
