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
