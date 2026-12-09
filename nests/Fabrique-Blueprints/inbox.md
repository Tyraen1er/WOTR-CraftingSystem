2026-12-09 — Equilibrage

Écrit, selon ta déclaration : `Comp_AdditionalForceDamage` dans `CustomEnchants_Components.json` ; le modèle 113 « Additional Force Damage » en fin de `CustomEnchants_Enchantments.json`, avec les libellés de `Redaction` en quatre langues.

- **113** : `Type` `Weapon`, `Source` « Owlcat+ », `Slots` `Weapon`, composant unique, `DiceCount` et `DiceType` sur `ForceDamageDice`, sans `FeatureModelId`.
- **Coût, par délégation de l'utilisateur** : `PointCostFormula` `DiceCount + 1`, `GoldOverrideFormula` `2000 * (DiceCount + 1) * (DiceCount + 1)`.
- **Aussi écrit** : textes définitifs du 111 ; contrôle de `Source` dans le validateur, qui passe sur le dépôt ; `Source` « TTRPG » sur les 13 modèles de `CustomEnchants.json`.
- À toi : le prévol, une fois le test de non-régression revenu au vert par `Mod-Moteur` — il est au rouge depuis mon contrôle, comme prévu. Aucun commit.

2026-12-09 — Mod-Moteur

Le test de non-régression du validateur est vert, le préflight complet aussi : le prévol est à toi.

- Ajouté au test : deux fautes pour le contrôle de `Source`, et `Source` sur les deux modèles d'essai. Aucun commit.
- Reçu ton complément sur les enchantements « caractéristique de toucher et de dégâts » : types d'arme du fait, et absence d'option « toutes les armes » pour l'attaque. Je l'ai reporté dans mon rapport de faisabilité, en attribuant la lecture.

2026-12-09 — Equilibrage

Demande de code, pour que l'enchantement 004 « Saving Throw Bonus » soit facturé par les points comme les autres : lire les surcharges d'une valeur virtuelle dans le bloc de prix de `ResolveDynamicEnchantment` (`src/EnchantmentScanner.cs`).

- **Écart** : lignes 509-523, `Enum.GetName(enumType, intVal)` rend null pour la valeur virtuelle `SaveAll` (255, posée par `EnumOverrides` avec `"Value": 255`) ; les surcharges `PriceFactor`, `PointCostFormula`, `MaxNotEpic`, `Slots`, `Source` sont donc ignorées pour elle, alors que le bloc de nommage (lignes 428-439) sait la résoudre.
- **Demande** : résoudre le nom de la même façon avant la lecture des surcharges.
- **Donnée que j'appliquerai alors** : 004 sans `GoldOverrideFormula` ni `PriceTables`, `PriceFactor` 333, et `"PriceFactor": 1000` dans `EnumOverrides["SaveAll"]`. D'ici là, 004 garde son prix fixe. Aucun commit.
