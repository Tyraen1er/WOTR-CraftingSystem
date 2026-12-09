using Kingmaker.Blueprints;
using Kingmaker.Blueprints.JsonSystem;
using Kingmaker.Blueprints.Items.Ecnchantments;
using Kingmaker.PubSubSystem;
using Kingmaker.RuleSystem;
using Kingmaker.RuleSystem.Rules;
using Kingmaker.RuleSystem.Rules.Damage;

namespace CraftingSystem
{
    // Dés de dégâts de Force ajoutés à l'arme enchantée : type « Force », sans sous-type d'énergie, comme
    // Projectile magique ou le pouvoir d'Évocation « Force Missile ». Pendant, pour la Force, du composant
    // d'énergie du jeu (WeaponEnergyDamageDice), qui ne produit que DamageType.Energy.
    // La bibliothèque de composants (CustomEnchants_Components.json) le désigne par
    // « CraftingSystem.WeaponForceDamageDice, CraftingSystem ».
    [ComponentName("Weapon Force Dice Bonus")]
    [TypeId("295d0e64560d48828be5ab1866131cf4")]
    public class WeaponForceDamageDice : WeaponEnchantmentLogic, IInitiatorRulebookHandler<RuleCalculateWeaponStats>, IRulebookHandler<RuleCalculateWeaponStats>, ISubscriber, IInitiatorRulebookSubscriber
    {
        public DiceFormula ForceDamageDice;

        public void OnEventAboutToTrigger(RuleCalculateWeaponStats evt)
        {
            // Seule l'arme qui porte cet enchantement gagne ces dés.
            if (evt.Weapon != Owner) return;

            var forceDamage = new DamageDescription
            {
                TypeDescription = new DamageTypeDescription { Type = DamageType.Force },
                Dice = ForceDamageDice,
                SourceFact = Fact
            };
            evt.DamageDescription.Add(forceDamage);
        }

        public void OnEventDidTrigger(RuleCalculateWeaponStats evt)
        {
        }
    }
}
