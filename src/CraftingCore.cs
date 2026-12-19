using System;
using System.Collections.Generic;
using Kingmaker;
using Kingmaker.ElementsSystem;
using Kingmaker.Blueprints;
using Kingmaker.Blueprints.JsonSystem;
using Kingmaker.PubSubSystem;
using Kingmaker.DialogSystem.Blueprints;
using Kingmaker.View;
using Kingmaker.View.MapObjects;
using Kingmaker.Items;
using Kingmaker.UnitLogic; 
using Kingmaker.EntitySystem;
using Kingmaker.Blueprints.Items.Weapons;
using Kingmaker.Blueprints.Items.Armors;
using Kingmaker.Blueprints.Items.Equipment;
using Kingmaker.Blueprints.Items.Ecnchantments;
using Kingmaker.Blueprints.Items;
using Newtonsoft.Json; 
using UniRx;
using System.Linq;
using Kingmaker.Controllers.Rest;
using Kingmaker.EntitySystem.Entities;
using Kingmaker.RuleSystem;
using Kingmaker.RuleSystem.Rules;
using Kingmaker.UnitLogic.ActivatableAbilities;
using Kingmaker.UI.Models.Log;
using Kingmaker.Blueprints.Root;
using HarmonyLib;

namespace CraftingSystem
{
    public class CraftingProject
    {
        [JsonProperty]
        public ItemEntity Item; 
        [JsonProperty]
        public string ItemId;
        [JsonProperty]
        public string EnchantmentGuid;
        [JsonProperty]
        public long FinishTimeTicks; 
        [JsonProperty]
        public int GoldPaid;
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public QuiverWork Quiver;
    }

    public sealed class QuiverRecipe
    {
        public string Id { get; }
        public string Name { get; }
        public string Description { get; }
        public int UnitPrice { get; }
        public int MaxCapacity { get; }
        public int? SpellLevel { get; }
        public int? CasterLevel { get; }
        public int? DifficultyClass { get; }
        public int? DC => DifficultyClass;
        public BlueprintGuid EffectGuid { get; }
        public string Source { get; }
        public bool? CanTargetEnemies { get; }
        public bool? CanTargetAllies { get; }
        public bool EnemyRequiresNegativeAffinity { get; }
        public bool IsSpell => SpellLevel.HasValue;
        internal Func<int, BlueprintItemEquipmentUsable> BuildBlueprint { get; }

        public QuiverRecipe(string id, string name, string description, int unitPrice, int maxCapacity,
            Func<int, BlueprintItemEquipmentUsable> buildBlueprint, int? spellLevel = null,
            int? casterLevel = null, int? difficultyClass = null, BlueprintGuid effectGuid = default, string source = null,
            bool? canTargetEnemies = null, bool? canTargetAllies = null, bool enemyRequiresNegativeAffinity = false)
        {
            Id = id;
            Name = name;
            Description = description;
            UnitPrice = unitPrice;
            MaxCapacity = maxCapacity;
            BuildBlueprint = buildBlueprint;
            SpellLevel = spellLevel;
            CasterLevel = casterLevel;
            DifficultyClass = difficultyClass;
            EffectGuid = effectGuid;
            Source = source;
            CanTargetEnemies = canTargetEnemies ?? (IsSpell ? (bool?)null : true);
            CanTargetAllies = canTargetAllies ?? (IsSpell ? (bool?)null : false);
            EnemyRequiresNegativeAffinity = enemyRequiresNegativeAffinity;
        }
    }

    public sealed class QuiverState
    {
        public string RecipeId { get; }
        public int Charges { get; }
        public int Capacity { get; }
        public bool RestRefill { get; }
        public int LegacyRestCreditSlots { get; }

        internal QuiverState(ItemEntity item, QuiverItemPart part)
        {
            RecipeId = part.RecipeId;
            Charges = item.Charges;
            Capacity = part.Capacity;
            RestRefill = part.HasRestRefill;
            LegacyRestCreditSlots = RestRefill ? 0 : Math.Max(0, part.LegacyRestQuota);
        }
    }

    public sealed class QuiverItemPart : EntityPart
    {
        [JsonProperty] public string RecipeId;
        [JsonProperty] public int Capacity;
        [JsonProperty("RestQuota", DefaultValueHandling = DefaultValueHandling.Ignore)] internal int LegacyRestQuota { get; set; }
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)] internal bool RestRefill;
        [JsonProperty] internal QuiverPrice RecipePrice;
        [JsonProperty] internal int? SpellLevel;

        internal bool HasRestRefill => Capacity > 0 && (RestRefill || LegacyRestQuota >= Capacity);

        internal void RefillAfterRest(ItemEntity item)
        {
            if (HasRestRefill) item.Charges = Capacity;
        }
    }

    public sealed class QuiverWork
    {
        [JsonProperty] internal string RecipeId;
        [JsonProperty] internal int Capacity;
        [JsonProperty("RestQuota", DefaultValueHandling = DefaultValueHandling.Ignore)] private int LegacyRestQuota { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)] internal bool? RestRefill;
        [JsonProperty] internal int Quantity;
        [JsonProperty] internal long FixedPrice;
        [JsonProperty] internal int UnitPrice;
        [JsonProperty] internal decimal Multiplier;
        [JsonProperty] internal QuiverPrice RecipePrice;
        [JsonProperty] internal int? SpellLevel;

        internal decimal GetPrice(int quantity) => Math.Ceiling((FixedPrice + (long)UnitPrice * quantity) * Multiplier);

        internal void InitializeItem(ItemEntity item, QuiverItemPart part)
        {
            item.ForceStackable = false;
            // Existing paid orders can have a smaller initial stock than their capacity.
            item.Charges = Quantity;
            part.RecipeId = RecipeId;
            part.RestRefill = false;
            part.LegacyRestQuota = 0;
            ApplyTerms(part);
            part.RecipePrice = RecipePrice;
            part.SpellLevel = SpellLevel;
        }

        internal int ApplyService(ItemEntity item, QuiverItemPart part, int goldPaid)
        {
            int actualQuantity = Math.Min(Quantity, Math.Max(0, Capacity - item.Charges));
            ApplyTerms(part);
            item.Charges += actualQuantity;
            // A rest can have filled some of the places reserved by the paid order.
            return Math.Max(0, goldPaid - (int)GetPrice(actualQuantity));
        }

        private void ApplyTerms(QuiverItemPart part)
        {
            part.Capacity = Capacity;
            if (!RestRefill.HasValue)
            {
                // Honor the terms of a paid project made before full rest refills.
                part.RestRefill = false;
                part.LegacyRestQuota = LegacyRestQuota;
            }
            else if (RestRefill.Value)
            {
                part.RestRefill = true;
                part.LegacyRestQuota = 0;
            }
        }
    }

    public sealed class QuiverQuote
    {
        public bool IsValid => ErrorKey == null;
        public string ErrorKey { get; }
        public int Price { get; }
        public int Days { get; }
        public int Quantity => Work?.Quantity ?? 0;
        internal QuiverWork Work { get; }
        internal ItemEntity Item { get; }
        internal QuiverState OriginalState { get; }
        internal bool Fill { get; }

        internal QuiverQuote(string errorKey) { ErrorKey = errorKey; }

        internal QuiverQuote(QuiverWork work, ItemEntity item, QuiverState originalState, bool fill, int price)
        {
            Work = work;
            Item = item;
            OriginalState = originalState;
            Fill = fill;
            Price = price;
            Days = CraftingCalculator.GetCraftingDays(price, CraftingSettings.Instance.InstantCrafting);
        }
    }

    public static class QuiverCrafting
    {
        public const int MaxCapacity = 50;

        private static Func<IEnumerable<QuiverRecipe>> _catalog;
        private static IReadOnlyList<QuiverRecipe> _recipes;

        public static void RegisterCatalog(Func<IEnumerable<QuiverRecipe>> catalog)
        {
            _catalog = catalog;
            InvalidateCatalog();
        }

        internal static void InvalidateCatalog() => _recipes = null;

        public static IReadOnlyList<QuiverRecipe> GetRecipes()
        {
            if (_recipes != null) return _recipes;
            var recipes = _catalog?.Invoke()?.ToList();
            if (recipes == null || recipes.Count == 0) return Array.Empty<QuiverRecipe>();
            return _recipes = recipes.AsReadOnly();
        }

        public static QuiverState GetState(ItemEntity item)
        {
            var part = item?.Get<QuiverItemPart>();
            return part == null ? null : new QuiverState(item, part);
        }

        public static QuiverRecipe GetRecipe(ItemEntity item)
        {
            var part = item?.Get<QuiverItemPart>();
            if (part == null) return null;
            var recipe = FindRecipe(part.RecipeId);
            var savedPrice = part.RecipePrice;
            if (recipe != null || savedPrice == null) return recipe;
            return new QuiverRecipe(part.RecipeId, item.Name, item.Description, savedPrice.UnitPrice,
                MaxCapacity, null, part.SpellLevel,
                savedPrice.CasterLevel, savedPrice.DifficultyClass);
        }

        public static bool TryLaunchAllyShot(UnitEntityData caster, UnitEntityData target, ItemEntity quiver,
            Action<RuleAttackRoll> onImpact, bool allowDeadTarget = false)
        {
            if (caster == null || target == null || caster == target || !caster.IsAlly(target) ||
                (!allowDeadTarget && target.Descriptor.State.IsDead) || onImpact == null)
                return false;

            var weapon = caster.Body.PrimaryHand.MaybeWeapon;
            if (weapon == null || !IsActiveQuiver(caster, quiver, weapon)) return false;
            var resource = quiver.ActivatableAbility.Blueprint.GetComponent<ActivatableAbilityResourceLogic>();
            if (!weapon.Blueprint.IsRanged || resource?.Categories?.Contains(weapon.Blueprint.Category) != true)
                return false;

            var visual = weapon.WeaponVisualParameters.Projectiles.Select(reference => reference?.Get()).FirstOrDefault(projectile => projectile != null);
            if (visual == null) return false;

            var source = new RuleAttackWithWeapon(caster, target, weapon, 0) { IsFirstAttack = true };
            Rulebook.Trigger(source.WeaponStats);
            var roll = new RuleAttackRoll(caster, target, source.WeaponStats, 0) { RuleAttackWithWeapon = source };
            source.AttackRoll = roll;
            Rulebook.Trigger(roll);
            var arrow = Game.Instance.ProjectileController.Launch(caster, target, visual, projectile =>
            {
                if (caster.Body.PrimaryHand.MaybeWeapon != weapon || !IsActiveQuiver(caster, quiver, weapon)) return;
                Rulebook.Trigger<RuleAttackWithWeaponResolve>(new AllyShotResolution(source, () =>
                {
                    if (roll.IsHit && caster.IsAlly(target) && (allowDeadTarget || !target.Descriptor.State.IsDead))
                        onImpact(roll);
                }));
            });
            arrow.AttackRoll = roll;
            arrow.IsFromWeapon = true;
            if (!roll.IsHit) arrow.CalculateMissTarget();
            return true;
        }

        private sealed class AllyShotResolution : RuleAttackWithWeaponResolve
        {
            private readonly Action _onImpact;

            internal AllyShotResolution(RuleAttackWithWeapon source, Action onImpact) : base(source, null)
            {
                _onImpact = onImpact;
            }

            public override void OnTrigger(RulebookEventContext context)
            {
                base.OnTrigger(context);
                _onImpact();
            }
        }

        private static bool IsActiveQuiver(UnitEntityData caster, ItemEntity quiver, ItemEntityWeapon weapon)
        {
            if (quiver?.Get<QuiverItemPart>() == null || quiver.Wielder != caster.Descriptor || quiver.Charges <= 0 ||
                quiver.ActivatableAbility is not { IsOn: true, IsStarted: true, IsAvailable: true, AppliedBuff: { Active: true } buff })
                return false;

            return buff.Context != null && weapon.Enchantments.Any(enchantment =>
                enchantment.Active && enchantment.ParentContext == buff.Context);
        }

        public static QuiverQuote QuoteCreation(string recipeId, int capacity, bool restRefill)
        {
            return Quote(FindRecipe(recipeId), null, null, capacity, restRefill, capacity, false);
        }

        public static QuiverQuote QuoteService(ItemEntity item, int capacity, bool restRefill, int quantity, bool fill = false)
        {
            var state = GetState(item);
            var workshop = Game.Instance?.Player?.MainCharacter.Value?.Get<UnitPartWilcerWorkshop>();
            if (state == null || !IsDeposited(item, workshop)) return new QuiverQuote("d9_err_not_deposited");
            if (workshop.ActiveProjects?.Any(p => p.ItemId == item.UniqueId) == true) return new QuiverQuote("d9_err_busy");
            return Quote(GetRecipe(item), item, state, capacity, restRefill, quantity, fill);
        }

        private static QuiverRecipe FindRecipe(string id) => GetRecipes().FirstOrDefault(recipe => recipe.Id == id);

        private static bool IsDeposited(ItemEntity item, UnitPartWilcerWorkshop workshop)
        {
            if (workshop == null || item?.Collection == null || item.HoldingSlot != null || item.Count != 1) return false;
            return item.Collection == workshop.VirtualBox ||
                (item.Collection == Game.Instance.Player.Inventory && workshop.StashedItemIds?.Contains(item.UniqueId) == true);
        }

        private static QuiverQuote Quote(QuiverRecipe recipe, ItemEntity item, QuiverState state, int capacity,
            bool restRefill, int quantity, bool fill)
        {
            if (recipe == null || recipe.UnitPrice <= 0) return new QuiverQuote("d9_err_recipe");
            int oldCapacity = state?.Capacity ?? 0;
            bool hadRestRefill = state?.RestRefill == true;
            int stock = state?.Charges ?? 0;
            if (capacity < Math.Max(1, oldCapacity) || capacity > Math.Max(oldCapacity, MaxCapacity) ||
                (hadRestRefill && !restRefill))
                return new QuiverQuote("d9_err_limits");

            if (fill) quantity = capacity - stock;
            if (quantity < 0 || quantity > capacity - stock)
                return new QuiverQuote("d9_err_quantity");
            if (quantity == 0 && capacity == oldCapacity && restRefill == hadRestRefill)
                return new QuiverQuote("d9_err_no_change");

            float multiplier = CraftingSettings.Instance.CostMultiplier;
            if (float.IsNaN(multiplier) || float.IsInfinity(multiplier) || multiplier < 0 || multiplier > 5)
                return new QuiverQuote("d9_err_price");
            int paidRefillSlots = hadRestRefill ? oldCapacity : state?.LegacyRestCreditSlots ?? 0;
            int refillSlotsToBuy = restRefill ? capacity - paidRefillSlots : 0;
            long? fixedPrice = QuiverPricing.GetFixedPrice(recipe.UnitPrice, state == null, capacity - oldCapacity, refillSlotsToBuy);
            if (!fixedPrice.HasValue) return new QuiverQuote("d9_err_price");
            var work = new QuiverWork
            {
                RecipeId = recipe.Id,
                Capacity = capacity,
                RestRefill = restRefill,
                Quantity = quantity,
                FixedPrice = fixedPrice.Value,
                UnitPrice = recipe.UnitPrice,
                Multiplier = (decimal)multiplier,
                RecipePrice = new QuiverPrice
                {
                    UnitPrice = recipe.UnitPrice,
                    MaxCapacity = MaxCapacity,
                    CasterLevel = recipe.CasterLevel,
                    DifficultyClass = recipe.DifficultyClass
                },
                SpellLevel = recipe.SpellLevel
            };
            decimal price = work.GetPrice(quantity);
            return price > int.MaxValue ? new QuiverQuote("d9_err_price") : new QuiverQuote(work, item, state, fill, (int)price);
        }

        public static bool TrySubmit(QuiverQuote quote, out string errorKey)
        {
            errorKey = quote?.ErrorKey ?? "d9_err_stale_quote";
            if (quote?.IsValid != true) return false;

            var work = quote.Work;
            var fresh = quote.Item == null
                ? QuoteCreation(work.RecipeId, work.Capacity, work.RestRefill == true)
                : QuoteService(quote.Item, work.Capacity, work.RestRefill == true, work.Quantity, quote.Fill);
            if (!fresh.IsValid)
            {
                errorKey = fresh.ErrorKey;
                return false;
            }
            if (fresh.Price != quote.Price || fresh.Days != quote.Days || fresh.Quantity != quote.Quantity ||
                fresh.OriginalState?.Charges != quote.OriginalState?.Charges ||
                fresh.OriginalState?.Capacity != quote.OriginalState?.Capacity ||
                fresh.OriginalState?.RestRefill != quote.OriginalState?.RestRefill ||
                fresh.OriginalState?.LegacyRestCreditSlots != quote.OriginalState?.LegacyRestCreditSlots)
                return false;

            var player = Game.Instance?.Player;
            var mainCharacter = player?.MainCharacter.Value;
            if (mainCharacter == null) return false;
            if (player.Money < fresh.Price)
            {
                errorKey = "err_not_enough_gold";
                return false;
            }

            var project = new CraftingProject
            {
                Item = fresh.Item,
                ItemId = fresh.Item?.UniqueId,
                FinishTimeTicks = player.GameTime.Ticks + TimeSpan.TicksPerDay * fresh.Days,
                GoldPaid = fresh.Price,
                Quiver = fresh.Work
            };
            if (fresh.Item == null)
            {
                errorKey = "d9_err_blueprint";
                try
                {
                    var blueprint = FindRecipe(work.RecipeId)?.BuildBlueprint?.Invoke(work.Capacity);
                    if (blueprint == null || !blueprint.SpendCharges || !blueprint.RestoreChargesOnRest || !blueprint.ActivatableAbility)
                        return false;
                    project.EnchantmentGuid = blueprint.AssetGuid.ToString();
                }
                catch (Exception exception)
                {
                    Main.ModEntry.Logger.Error($"[D9] Blueprint {work.RecipeId}: {exception}");
                    return false;
                }
            }

            var workshop = mainCharacter.Ensure<UnitPartWilcerWorkshop>();
            if (!player.SpendMoney(fresh.Price))
            {
                errorKey = "err_not_enough_gold";
                return false;
            }
            if (workshop.ActiveProjects == null) workshop.ActiveProjects = new List<CraftingProject>();
            workshop.ActiveProjects.Add(project);
            if (fresh.Days == 0)
            {
                try
                {
                    if (TryFinish(project, workshop)) workshop.ActiveProjects.Remove(project);
                }
                catch (Exception exception)
                {
                    Main.ModEntry.Logger.Error($"[D9] Project remains queued: {exception}");
                }
            }
            errorKey = null;
            return true;
        }

        internal static bool TryFinish(CraftingProject project, UnitPartWilcerWorkshop workshop)
        {
            var work = project.Quiver;
            var player = Game.Instance.Player;
            if (project.ItemId == null)
            {
                if (project.Item == null)
                {
                    var blueprint = ResourcesLibrary.TryGetBlueprint(BlueprintGuid.Parse(project.EnchantmentGuid)) as BlueprintItemEquipmentUsable
                        ?? CustomEnchantmentsBuilder.GetOrBuildDynamicBlueprint(project.EnchantmentGuid) as BlueprintItemEquipmentUsable;
                    if (blueprint == null) return false;
                    var item = blueprint.CreateEntity();
                    work.InitializeItem(item, item.Ensure<QuiverItemPart>());
                    project.Item = item;
                }
                if (project.Item.Collection == null) workshop.GetBox().Add(project.Item);
                workshop.SyncFromBox();
                return true;
            }

            var target = project.Item ?? player.Inventory.Items.FirstOrDefault(item => item.UniqueId == project.ItemId)
                ?? workshop.VirtualBox?.Items.FirstOrDefault(item => item.UniqueId == project.ItemId);
            var state = target?.Get<QuiverItemPart>();
            if (!IsDeposited(target, workshop) || state?.RecipeId != work.RecipeId) return false;
            int refund = work.ApplyService(target, state, project.GoldPaid);
            if (refund > 0) player.GainMoney(refund);
            return true;
        }
    }

    internal sealed class QuiverRestHandler : IRestFinishedHandler
    {
        private RestStatus _lastRest;

        public void HandleRestFinished(RestStatus status)
        {
            if (status == _lastRest || status.Result != RestResult.Success || status.AppliedIterations <= 0) return;
            _lastRest = status;
            var player = Game.Instance.Player;
            var workshop = player.MainCharacter.Value?.Get<UnitPartWilcerWorkshop>();
            var boxItems = workshop?.VirtualBox?.Items ?? Enumerable.Empty<ItemEntity>();
            foreach (var item in player.Inventory.Items.Concat(boxItems).Distinct())
            {
                var part = item.Get<QuiverItemPart>();
                part?.RefillAfterRest(item);
            }
        }

        [HarmonyPatch(typeof(ItemEntity), nameof(ItemEntity.RestoreCharges))]
        private static class RestoreChargesPatch
        {
            private static bool Prefix(ItemEntity __instance) => __instance.Get<QuiverItemPart>() == null;
        }
    }

    public static class CraftingActions
    {
        public static void StartCraftingProject(ItemEntity item, EnchantmentData data, int cost, int days)
        {
            if (data == null) return;
            
            // Redirection pour les boucliers : les enchantements d'arme vont sur l'arme du bouclier
            if (item != null && item.Blueprint is Kingmaker.Blueprints.Items.Shields.BlueprintItemShield && data.Type == "Weapon")
            {
                var weaponProp = item.GetType().GetProperty("WeaponComponent", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
                if (weaponProp != null)
                {
                    var subWeapon = weaponProp.GetValue(item) as ItemEntityWeapon;
                    if (subWeapon != null)
                    {
                        item = subWeapon;
                        Main.ModEntry.Logger.Log($"[ATELIER] Redirection (via réflexion) vers l'arme du bouclier : {item.Name}");
                    }
                }
            }
            // Redirection pour les boucliers : les enchantements d'armure vont sur l'armure du bouclier
            else if (item != null && item.Blueprint is Kingmaker.Blueprints.Items.Shields.BlueprintItemShield && data.Type == "Armor")
            {
                var armorProp = item.GetType().GetProperty("ArmorComponent", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
                if (armorProp != null)
                {
                    var subArmor = armorProp.GetValue(item) as ItemEntityArmor;
                    if (subArmor != null)
                    {
                        item = subArmor;
                        Main.ModEntry.Logger.Log($"[ATELIER] Redirection (via réflexion) vers l'armure du bouclier : {item.Name}");
                    }
                }
            }

            // 1. Paiement immédiat (avec vérification de sécurité)
            if (Game.Instance.Player.Money < cost)
            {
                Main.ModEntry.Logger.Error($"[ATELIER] Erreur critique: Tentative de retrait de {cost} PO alors que le joueur n'en a que {Game.Instance.Player.Money}.");
                return;
            }
            Game.Instance.Player.Money -= cost;

            BlueprintScriptableObject bp = data.Blueprint;
            if (bp == null) return;

            // 2. CAS PARTICULIER : INSTANTANÉ (0 JOURS)
            if (days <= 0)
            {
                if (item != null && bp is BlueprintItemEnchantment bpEnch)
                {
                    UnitPartWilcerWorkshop.ApplyEnchantmentsafely(item, bpEnch);
                    Main.ModEntry.Logger.Log($"[ATELIER] Application immédiate de {data.Name} sur {item.Name}.");
                }
                else if (bp is BlueprintItem bpItem)
                {
                    var newItem = bpItem.CreateEntity();
                    DeferredInventoryOpener.CraftingBox.Add(newItem);
                    Game.Instance.Player.MainCharacter.Value.Ensure<UnitPartWilcerWorkshop>().SyncFromBox();
                    Main.ModEntry.Logger.Log($"[ATELIER] Création immédiate et livraison dans le coffre de {newItem.Name}.");
                }
                return;
            }

            // 3. MISE EN FILE D'ATTENTE (PROJET)
            long ticksPerDay = TimeSpan.TicksPerDay; 
            long finishTime = Game.Instance.Player.GameTime.Ticks + ((long)days * ticksPerDay);

            var project = new CraftingProject
            {
                Item = item,
                ItemId = item?.UniqueId,
                EnchantmentGuid = data.Guid,
                FinishTimeTicks = finishTime,
                GoldPaid = cost
            };

            var workshopMain = Game.Instance.Player.MainCharacter.Value.Ensure<UnitPartWilcerWorkshop>();
            workshopMain.ActiveProjects.Add(project);
            Main.ModEntry.Logger.Log($"[ATELIER] Lancement du craft pour {(item != null ? item.Name : data.Name)}.");
        }
    }

    public class UnitPartWilcerWorkshop : UnitPart
    {
        [JsonProperty]
        public List<ItemEntity> StashedItems = new List<ItemEntity>();

        [JsonProperty]
        public HashSet<string> StashedItemIds = new HashSet<string>();

        [JsonProperty]
        public List<CraftingProject> ActiveProjects = new List<CraftingProject>();

        private ItemsCollection _virtualBox;
        private bool _isBoxActive = false;
        private bool _isSyncing = false;

        public ItemsCollection VirtualBox => _virtualBox;
        internal bool IsSyncingBox => _isSyncing;

        public ItemsCollection GetBox()
        {
            if (_virtualBox == null)
            {
                _virtualBox = new ItemsCollection();
            }

            if (_isBoxActive || _isSyncing)
            {
                return _virtualBox;
            }

            if (StashedItemIds == null) StashedItemIds = new HashSet<string>();
            if (StashedItems == null) StashedItems = new List<ItemEntity>();
            if (ActiveProjects == null) ActiveProjects = new List<CraftingProject>();

            Main.ModEntry.Logger.Log($"[new-inventory] GetBox() appelé. _isBoxActive={_isBoxActive}, StashedItemIds count={StashedItemIds.Count}");

            var playerInv = Game.Instance?.Player?.Inventory;
            if (playerInv != null)
            {
                var toMove = playerInv.Items.Where(item => item != null && StashedItemIds.Contains(item.UniqueId)).ToList();
                using (ContextData<GameLogDisabled>.Request())
                {
                    foreach (var item in toMove)
                    {
                        Main.ModEntry.Logger.Log($"[new-inventory] GetBox(): Déplacement de l'item {item.Name} (ID: {item.UniqueId}) de l'inventaire du joueur vers _virtualBox.");
                        playerInv.Remove(item);
                        _virtualBox.Add(item);
                    }
                }

                if (StashedItemIds.Count > 0 && toMove.Count == 0)
                {
                    Main.ModEntry.Logger.Log($"[new-inventory-debug] GetBox(): StashedItemIds has {StashedItemIds.Count} entries but toMove is empty. Listing player inventory items:");
                    foreach (var item in playerInv.Items)
                    {
                        if (item != null)
                        {
                            Main.ModEntry.Logger.Log($"  - Inventory item: {item.Name}, ID: {item.UniqueId}, Collection: {item.Collection?.GetType().Name ?? "null"}");
                        }
                    }
                    Main.ModEntry.Logger.Log($"[new-inventory-debug] Listing expected StashedItemIds:");
                    foreach (var id in StashedItemIds)
                    {
                        Main.ModEntry.Logger.Log($"  - expected ID: {id}");
                    }
                }
            }

            _isBoxActive = true;
            Main.ModEntry.Logger.Log($"[new-inventory] GetBox() terminé. _virtualBox contient désormais {_virtualBox.Items.Count()} items. _isBoxActive passé à true.");
            return _virtualBox;
        }

        public void SyncFromBox()
        {
            Main.ModEntry.Logger.Log($"[new-inventory] SyncFromBox() appelé. _isBoxActive={_isBoxActive}");
            if (!_isBoxActive)
            {
                Main.ModEntry.Logger.Log("[new-inventory] SyncFromBox(): Ignoré car _isBoxActive est false (boîte déjà inactive).");
                return;
            }

            if (StashedItemIds == null) StashedItemIds = new HashSet<string>();
            if (StashedItems == null) StashedItems = new List<ItemEntity>();
            if (ActiveProjects == null) ActiveProjects = new List<CraftingProject>();

            _isSyncing = true;
            try
            {
                if (_virtualBox != null)
                {
                    var playerInv = Game.Instance?.Player?.Inventory;
                    if (playerInv != null)
                    {
                        var boxItems = _virtualBox.Items.ToList();
                        StashedItemIds.Clear();
                        using (ContextData<GameLogDisabled>.Request())
                        {
                            foreach (var item in boxItems)
                            {
                                if (item == null) continue;
                                Main.ModEntry.Logger.Log($"[new-inventory] SyncFromBox(): Enregistrement de l'ID {item.UniqueId} pour l'item {item.Name}.");
                                StashedItemIds.Add(item.UniqueId);
                                if (!playerInv.Items.Contains(item))
                                {
                                    Main.ModEntry.Logger.Log($"[new-inventory] SyncFromBox(): Déplacement de l'item {item.Name} (ID: {item.UniqueId}) de _virtualBox vers l'inventaire du joueur.");
                                    _virtualBox.Remove(item);
                                    playerInv.Add(item);
                                }
                                else
                                {
                                    Main.ModEntry.Logger.Log($"[new-inventory-debug] SyncFromBox(): Item {item.Name} (ID: {item.UniqueId}) est déjà dans l'inventaire du joueur.");
                                }
                            }
                        }
                    }
                }
            }
            finally
            {
                _isSyncing = false;
                _isBoxActive = false;
            }
            Main.ModEntry.Logger.Log($"[new-inventory] SyncFromBox() terminé. StashedItemIds count={StashedItemIds.Count}. _isBoxActive passé à false.");
        }

        public override void OnPreSave()
        {
            Main.ModEntry.Logger.Log("[new-inventory] OnPreSave() appelé.");
            base.OnPreSave();
            SyncFromBox();
        }

        private static void CleanItemEnchantments(ItemEntity item)
        {
            if (item?.Enchantments == null) return;
            foreach (var ench in item.Enchantments)
            {
                if (ench == null) continue;
                if (!ench.IsTemporary && ench.ParentContext != null)
                {
                    Main.ModEntry.Logger.Log($"[POST-LOAD-FIX] Nettoyage du ParentContext pour l'enchantement permanent {ench.Blueprint?.name ?? "Inconnu"} sur {item.Name}");
                    try
                    {
                        var tEnch = typeof(Kingmaker.Blueprints.Items.Ecnchantments.ItemEnchantment);
                        var parentContextField = tEnch.GetField("<ParentContext>k__BackingField", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                        if (parentContextField != null)
                        {
                            parentContextField.SetValue(ench, null);
                        }
                        else
                        {
                            var parentContextProp = tEnch.GetProperty("ParentContext", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                            if (parentContextProp != null && parentContextProp.CanWrite)
                            {
                                parentContextProp.SetValue(ench, null);
                            }
                        }
                        ench.Reapply();
                    }
                    catch (Exception ex)
                    {
                        Main.ModEntry.Logger.Error($"[POST-LOAD-FIX] Impossible de nettoyer ParentContext de {ench.Blueprint?.name} via réflexion : {ex.Message}");
                    }
                }
            }
        }

        public override void OnApplyPostLoadFixes()
        {
            if (StashedItemIds == null) StashedItemIds = new HashSet<string>();
            if (StashedItems == null) StashedItems = new List<ItemEntity>();
            if (ActiveProjects == null) ActiveProjects = new List<CraftingProject>();

            Main.ModEntry.Logger.Log($"[new-inventory] OnApplyPostLoadFixes() appelé. StashedItemIds count={StashedItemIds.Count}");
            base.OnApplyPostLoadFixes();

            // Nettoyage rétroactif des ParentContext erronés pour les objets dans l'inventaire
            try
            {
                var playerInv = Game.Instance?.Player?.Inventory;
                if (playerInv != null)
                {
                    foreach (var item in playerInv.Items)
                    {
                        CleanItemEnchantments(item);
                    }
                }

                // Nettoyage pour les objets équipés sur TOUS les personnages
                var allUnits = Game.Instance?.Player?.AllCharacters;
                if (allUnits != null)
                {
                    foreach (var unit in allUnits)
                    {
                        if (unit?.Body?.EquipmentSlots == null) continue;
                        foreach (var slot in unit.Body.EquipmentSlots)
                        {
                            if (slot != null && slot.HasItem)
                            {
                                CleanItemEnchantments(slot.Item);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Main.ModEntry.Logger.Error($"[POST-LOAD-FIX] Erreur lors du nettoyage des enchantements : {ex}");
            }

            if (StashedItems != null && StashedItems.Count > 0)
            {
                Main.ModEntry.Logger.Log($"[new-inventory] OnApplyPostLoadFixes(): Détection de {StashedItems.Count} items hérités à migrer.");
                var playerInv = Game.Instance?.Player?.Inventory;
                if (playerInv != null)
                {
                    using (ContextData<GameLogDisabled>.Request())
                    {
                        foreach (var item in StashedItems)
                        {
                            if (item == null) continue;
                            StashedItemIds.Add(item.UniqueId);
                            if (!playerInv.Items.Contains(item))
                            {
                                Main.ModEntry.Logger.Log($"[new-inventory] OnApplyPostLoadFixes(): Migration de l'item {item.Name} (ID: {item.UniqueId}) vers l'inventaire natif.");
                                playerInv.Add(item);
                            }
                        }
                    }
                    Main.ModEntry.Logger.Log($"[new-inventory] Migration réussie de {StashedItems.Count} items vers l'inventaire natif.");
                    StashedItems.Clear();
                }
            }
        }

        public void CheckAndFinishProjects()
        {
            if (ActiveProjects == null) ActiveProjects = new List<CraftingProject>();
            // Main.ModEntry.Logger.Log($"[ATELIER-DEBUG] Début CheckAndFinishProjects. Projets à vérifier : {ActiveProjects.Count}");
            if (ActiveProjects.Count == 0) return;

            long currentTime = Game.Instance.TimeController.GameTime.Ticks;
            var completedProjects = new List<CraftingProject>();

            foreach (var project in ActiveProjects)
            {
                try 
                {
                    if (currentTime >= project.FinishTimeTicks || CraftingSettings.Instance.InstantCrafting)
                    {
                        if (project.Quiver != null)
                        {
                            if (QuiverCrafting.TryFinish(project, this)) completedProjects.Add(project);
                            continue;
                        }

                        // Résolution de l'item si la référence a été perdue au chargement (restart game)
                        if (project.Item == null && !string.IsNullOrEmpty(project.ItemId))
                        {
                            project.Item = Game.Instance?.Player?.Inventory?.Items?.FirstOrDefault(i => i != null && i.UniqueId == project.ItemId);
                            if (project.Item == null && _virtualBox != null)
                            {
                                project.Item = _virtualBox.Items.FirstOrDefault(i => i != null && i.UniqueId == project.ItemId);
                            }
                            if (project.Item != null) Main.ModEntry.Logger.Log($"[ATELIER] Récupération de l'item {project.Item.Name} via UniqueId après chargement.");
                        }

                        var bp = (project.EnchantmentGuid.Replace("-", "").ToLower().StartsWith("c2af") 
                            ? CustomEnchantmentsBuilder.GetOrBuildDynamicBlueprint(project.EnchantmentGuid) 
                            : ResourcesLibrary.TryGetBlueprint(BlueprintGuid.Parse(project.EnchantmentGuid)));

                        if (bp == null) 
                        {
                            Main.ModEntry.Logger.Error($"[ATELIER-DEBUG] ERREUR: Blueprint introuvable pour le GUID {project.EnchantmentGuid} !");
                            continue;
                        }

                        if (bp is BlueprintItem bpItem)
                        {
                            var newItem = bpItem.CreateEntity();
                            DeferredInventoryOpener.CraftingBox.Add(newItem);
                            SyncFromBox(); // Synchronise la liste interne StashedItems
                            Main.ModEntry.Logger.Log($"[ATELIER] Création et livraison dans le coffre de : {newItem.Name}");
                        }
                        else if (bp is BlueprintItemEnchantment bpEnch)
                        {
                            ApplyEnchantmentsafely(project.Item, bpEnch);
                            Main.ModEntry.Logger.Log($"[ATELIER] Application réussie de {bpEnch.name} sur {project.Item?.Name ?? "???"}");
                        }
                        
                        completedProjects.Add(project);
                    }
                } 
                catch (Exception e) 
                {
                    Main.ModEntry.Logger.Error($"[ATELIER-DEBUG] CRASH dans la boucle d'un projet : {e.Message}\n{e.StackTrace}");
                }
            }

            foreach (var p in completedProjects) 
            {
                ActiveProjects.Remove(p);
            }
            // Main.ModEntry.Logger.Log($"[ATELIER-DEBUG] Fin CheckAndFinishProjects. Projets restants : {ActiveProjects.Count}");
        }

        public static void ApplyEnchantmentsafely(ItemEntity item, BlueprintItemEnchantment bp)
        {
            if (item == null || bp == null) return;

            string family = CraftingCalculator.GetEnchantmentFamily(bp.name);
            if (!string.IsNullOrEmpty(family))
            {
                var toRemove = item.Enchantments
                    .Where(e => !e.IsTemporary && CraftingCalculator.GetEnchantmentFamily(e.Blueprint.name) == family)
                    .ToList();
                foreach (var old in toRemove) item.RemoveEnchantment(old);
            }

            // On évite les doublons exacts
            if (!item.Enchantments.Any(e => e.Blueprint.AssetGuid == bp.AssetGuid))
            {
                item.AddEnchantment(bp, null);
                item.Identify();

                if (SpellcastingPatches.TryGetSpellcastingParams(item, out _, out int charges, out _, out _, out _))
                {
                    item.Charges = charges;
                }
            }
        }
    }
}
