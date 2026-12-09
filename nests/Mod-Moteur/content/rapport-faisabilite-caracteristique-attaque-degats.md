# Rapport de faisabilité — enchantements « caractéristique pour l'attaque et les dégâts »

Demande de l'utilisateur du 8 décembre 2026 : des enchantements qui font servir une autre caractéristique que Force pour toucher et faire des dégâts, comme Death's Consonant le fait avec Intelligence.

Établi par lecture des blueprints du jeu, du moteur d'enchantements personnalisés et du catalogue, puis complété le 8 décembre par `Fabrique-Blueprints`, propriétaire de la couche blueprints, à qui l'utilisateur a aussi demandé un rapport. Rien n'a été testé en jeu.

## Verdict

Faisable, sans patch. Les dégâts sur toute arme relèvent de la donnée seule. L'attaque passe obligatoirement par un fait imbriqué et, pour couvrir toutes les armes, par une dizaine de lignes chez `Fabrique-Blueprints`. Le moteur sait déjà construire un enchantement paramétré par une caractéristique et adossé à un fait imbriqué : c'est ce que fait le modèle 003 (bonus de caractéristique physique). L'essentiel du temps ira à la validation en jeu et à l'équilibrage.

## Ce que le jeu fournit

- `WeaponDamageStatReplacement` (composant d'enchantement d'arme) : champs `Stat` et `RequiresFinesse`. Règle lue dans le jeu : la caractéristique remplace celle des dégâts quand son modificateur est le plus élevé ; jamais au détriment du porteur.
- `AttackStatReplacement` (composant de fait d'unité) : champs `ReplacementStat`, `SubCategory`, `CheckWeaponTypes` et liste de types d'armes. Il doit vivre sur un fait ajouté au porteur, pas sur l'enchantement.
- Seuls deux enchantements d'objet du jeu remplacent la caractéristique des dégâts : `Agile` (Dextérité, exige Weapon Finesse) et `MapPlaningBardicheEnchantment` (Intelligence, l'enchantement de Death's Consonant). Aucun n'existe pour Charisme, Sagesse ou Constitution.

## Compléments de `Fabrique-Blueprints` (8 décembre 2026)

- Les deux types d'arme du fait `MapPlaningBardicheFeature` sont la bardiche (`b1cbf457…`) et la pioche lourde (`a492410f…`).
- Pour l'attaque, le jeu n'offre pas d'option « toutes les armes » : il faut lister les types d'arme. Une dizaine de lignes dans le builder de `Fabrique-Blueprints` les couvre tous, DLC compris.
- Pour le coût et les textes : l'effet prend la meilleure des deux caractéristiques, il n'en force aucune.
- Donnée vanilla à rapprocher de cette lecture : `MaskOfEllegancyFeature` emploie `AttackStatReplacement` avec `CheckWeaponTypes` à false et `SubCategory` à None.

## Ce que le mod fournit déjà

- **Catalogue** : `Agile` (ligne 26 d'`Enchantments.csv`) et `MapPlaningBardicheEnchantment` (ligne 1065) sont proposés. Le second, de source « Owlcat+ », n'attaque avec Intelligence que sur deux types d'armes.
- **Bibliothèque de composants** (`ModConfig/CustomEnchants_Components.json`) : un gabarit par composant, avec son type et ses valeurs par défaut, énumérations en clair. `Comp_EquipmentFeature` lie déjà un enchantement à un fait dynamique.
- **Modèles** : un enchantement (`CustomEnchants_Enchantments.json`) et son fait caché (`CustomEnchants_Blueprints.json`, type Feature) reçoivent les mêmes paramètres, appliqués par position. Un paramètre d'énumération se déclare par `EnumTypeName`, se restreint par `EnumOnly`, se traduit par `EnumOverrides`. Le modèle 003 et son fait 100 font exactement cela avec `StatType`.

## Plan de mise en œuvre

1. **Bibliothèque** : deux gabarits. `WeaponDamageStatReplacement` (`Stat`, `RequiresFinesse` à false) et `AttackStatReplacement` (`ReplacementStat`), avec la liste des types d'arme qu'exige le jeu.
2. **Modèle de fait caché**, nouvel identifiant : le composant d'attaque, avec le paramètre `Stat` vers `ReplacementStat`.
3. **Modèle d'enchantement**, nouvel identifiant : type Weapon, emplacement Weapon, composants dégâts puis `Comp_EquipmentFeature`, `FeatureModelId` vers le fait, paramètre `Stat` vers le champ `Stat` du premier composant, formules de coût.
4. **Coût** (`Equilibrage`) et **textes** (`Redaction`) : noms en quatre langues, et gabarits de description dans `EnchantmentTemplates.json` pour les deux composants, sans quoi la description manque.
5. **Validation en jeu**.

Rien ne relève de `Mod-Moteur`.

## Points à vérifier à l'implémentation

- **Même liste `EnumOnly` dans l'enchantement et le fait** : la valeur est partagée par position, une liste différente donnerait deux caractéristiques différentes.
- **Comportement exact en jeu** : armes à deux mains, seconde main, armes à distance, cumul avec Weapon Finesse, Agile ou l'enchantement de Death's Consonant.
- **Force de l'effet** : il dispense de Force ou Dextérité quand la caractéristique choisie est meilleure ; le coût en découle.

## Alternative sans aucun travail

Régler « Source display » sur « Owlcat+ » ou « Show all » : l'enchantement de Death's Consonant devient visible, avec sa limite de types d'armes pour l'attaque.
