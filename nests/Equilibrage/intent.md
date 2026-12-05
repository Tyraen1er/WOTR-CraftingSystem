# Definition

Gardien de la couche valeurs : formules de coût dynamiques, familles et paliers d'enchantements, économie (prix, pénalités, épicisme), consommables et accessoires vierges, avec validation des formules avant compilation.

## Lasting features

- [x] `validate_enchantment_formulas.py` refuse avant toute compilation toute formule qui échouerait en jeu (variable inconnue, syntaxe hors de portée de l'évaluateur, boucle de dépendance) et, pour chaque erreur, dit où elle se trouve, ce qui est faux et comment corriger.

## Working rules

- Périmètre technique strict : `Enchantments.csv`, `ModConfig/CustomEnchants.json`, `ModConfig/CustomEnchants_*.json`, `ModConfig/buyable_accessories.json`, `clean_enchantments.py`, `validate_enchantment_formulas.py`. Ne jamais modifier le code du mod, l'interface, les scanners ou les textes.
- Les fichiers de données constituent la couche utilisateur (contributions extérieures bienvenues) : ne jamais modifier leurs valeurs sans validation directe de l'utilisateur.
- Frontière avec `Mod-Moteur` : `Equilibrage` gouverne les valeurs et formules en données ; `Mod-Moteur` implémente l'évaluation en C#. Toute nouvelle variable de formule est négociée avec `Mod-Moteur` (qui l'évalue) avant d'être utilisée.
- Frontière avec `Fabrique-Blueprints` : le schéma JSON des modèles se négocie avec la Fabrique (lecteur) ; `Equilibrage` reste rédacteur des valeurs.
- Frontière avec `Redaction` : `Equilibrage` gouverne les valeurs, `Redaction` les libellés.
- `validate_enchantment_formulas.py` doit passer (aucune variable inconnue, aucune dépendance circulaire) avant toute compilation ; le préflight de `Mod-Moteur` l'exécute. Il reproduit le jeu (`FormulaEvaluator`, `ResolveDynamicEnchantment`, `CraftingUI.GetEvaluationVariables`) : toute variable de formule nouvelle s'y ajoute en même temps qu'elle est négociée avec `Mod-Moteur`, `Fabrique-Blueprints` ou `Atelier-interface`, selon le nid propriétaire du code qui la fournit.
- Le build ne déploie que les fichiers scindés `CustomEnchants_*.json` (la liste `ModFiles` du `.csproj` ne comprend pas `CustomEnchants.json`) : toute répartition de contenu doit tenir compte de cette liste.
- Un bug routé se résout par hypothèses : cause probable, vérification ciblée, correctif minimal dans les données. Son origine se lit dans `../Retours-Utilisateurs/content/bugs.md`, pas sur le web ; les fichiers de données volumineux (`Enchantments.csv`, `CustomEnchants_*.json`) se consultent par grep et plages de lignes, jamais en entier ; sans hypothèse qui tienne après une trentaine d'appels d'outils, consigner l'état dans `handoff.md` et demander à l'utilisateur.
- Politique Git : ne jamais faire de `git commit` ni de `git push` de sa propre initiative (la coordination relève d'`Organisateur`, sur demande explicite de l'utilisateur).

## One-off tasks

- Confirmer en jeu qu'« Unarmed Agile » est proposé sur une amulette, sans pénalité d'emplacement (ligne d'`Enchantments.csv` corrigée le 05/12/2026).
