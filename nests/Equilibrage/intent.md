# Definition

Gardien de la couche valeurs : formules de coût dynamiques, familles et paliers d'enchantements, économie (prix, pénalités, épicisme), consommables et accessoires vierges, avec validation des formules avant compilation.

## Lasting features

- [x] `validate_enchantment_formulas.py` refuse avant toute compilation toute formule qui échouerait en jeu (variable inconnue, syntaxe hors de portée de l'évaluateur, boucle de dépendance) et, pour chaque erreur, dit où elle se trouve, ce qui est faux et comment corriger.
- [ ] Chaque enchantement issu d'un modèle personnalisé porte la source de son modèle, que la valeur d'une énumération peut surcharger ; un modèle sans source ne paraît pas et laisse un message dans les journaux ; le filtre de source masque les modèles et les valeurs qu'il n'autorise pas. Les modèles existants sont en `TTRPG`, « Additional Elemental Damage » (109) compris ; une variante « Force Damage », du même type de dégâts que « Force Missile », est voulue en `Owlcat+`.
- [ ] Chaque nouveau carquois D9 est livré plein, à une capacité choisie de 1 à 50 pour toute recette. Chaque variante de sort lançable sur une autre créature reçoit au moins une recette à paramètres fixes. Un effet ou sort par recette au départ.
- [ ] La recharge D9 s'achète à la fabrication ou plus tard. Elle fait le plein au repos réussi et coûte la valeur de huit lots de la capacité concernée. L'agrandissement facture la même valeur sur les places ajoutées d'un carquois rechargeable. Un ancien quota partiel devient un crédit d'achat, et un ancien quota couvrant la capacité devient une recharge intégrale. Les identifiants, stocks et projets payés sauvegardés sont préservés.
- [ ] `Cheats → Source display` filtre l'affichage des effets de carquois à la fabrication. Tous les sorts éligibles et les services sur un carquois déjà acquis restent accessibles.

## Working rules

- Périmètre technique strict : `Enchantments.csv`, `ModConfig/CustomEnchants.json`, `ModConfig/CustomEnchants_*.json`, `ModConfig/buyable_accessories.json`, `ModConfig/QuiverPricing.json` pour D9, `clean_enchantments.py`, `validate_enchantment_formulas.py`. Ne jamais modifier le code du mod, l'interface, les scanners ou les textes.
- Les fichiers de données constituent la couche utilisateur (contributions extérieures bienvenues) : ne jamais modifier leurs valeurs sans validation directe de l'utilisateur.
- Frontière avec `Mod-Moteur` : `Equilibrage` gouverne les valeurs et formules en données ; `Mod-Moteur` implémente l'évaluation en C#. Toute nouvelle variable de formule est négociée avec `Mod-Moteur` (qui l'évalue) avant d'être utilisée.
- Frontière avec `Fabrique-Blueprints` : le schéma JSON des modèles se négocie avec la Fabrique (lecteur) ; `Equilibrage` reste rédacteur des valeurs.
- Frontière avec `Redaction` : `Equilibrage` gouverne les valeurs, `Redaction` les libellés.
- `validate_enchantment_formulas.py` doit passer (aucune variable inconnue, aucune dépendance circulaire) avant toute compilation ; le préflight de `Mod-Moteur` l'exécute. Il reproduit le jeu (`FormulaEvaluator`, `ResolveDynamicEnchantment`, `CraftingUI.GetEvaluationVariables`) : toute variable de formule nouvelle s'y ajoute en même temps qu'elle est négociée avec `Mod-Moteur`, `Fabrique-Blueprints` ou `Atelier-interface`, selon le nid propriétaire du code qui la fournit.
- Le build ne déploie que les fichiers scindés `CustomEnchants_*.json` (la liste `ModFiles` du `.csproj` ne comprend pas `CustomEnchants.json`) : toute répartition de contenu doit tenir compte de cette liste.
- Un bug routé se résout par hypothèses : cause probable, vérification ciblée, correctif minimal dans les données. Son origine se lit dans `../Retours-Utilisateurs/content/bugs.md`, pas sur le web ; les fichiers de données volumineux (`Enchantments.csv`, `CustomEnchants_*.json`) se consultent par grep et plages de lignes, jamais en entier ; sans hypothèse qui tienne après une trentaine d'appels d'outils, consigner l'état dans `handoff.md` et demander à l'utilisateur.
- Édition des données : appliquer les règles d'édition de `../GUIDE.fr.md` (« Règles propres à ce projet ») : diff le plus petit qui corrige la cause, aucun bruit hors de la tâche (ni reformatage ni réordonnancement de `Enchantments.csv` ni des `CustomEnchants_*.json`), style du fichier, contrats entre nids, escalade par `inbox.md`. Contrats de ce nid : colonnes de `Enchantments.csv` que lit `convert_csv_to_json.py`, schémas des `CustomEnchants_*.json` et de `buyable_accessories.json`, lus par `Fabrique-Blueprints`.
- Politique Git : ne jamais faire de `git commit` ni de `git push` de sa propre initiative (la coordination relève d'`Organisateur`, sur demande explicite de l'utilisateur).

### Permissions (EDIT / READ-ONLY / NO-READ)

- Règles générales dans `../GUIDE.fr.md`. Tout fichier ou dossier non listé en `EDIT` ou `READ-ONLY` est `NO-READ` par défaut.
- **EDIT** : `nests/Equilibrage/**`, `nests/*/inbox.md` (ajout seul), `Enchantments.csv`, `ModConfig/CustomEnchants.json`, `ModConfig/CustomEnchants_*.json`, `ModConfig/buyable_accessories.json`, `ModConfig/QuiverPricing.json` (modification de valeurs avec validation utilisateur), `clean_enchantments.py`, `validate_enchantment_formulas.py`, `tests/test_validate_enchantment_formulas.py` (co-maintenu avec `Mod-Moteur` pour adapter les fautes injectées aux règles du validateur).
- **READ-ONLY** : `nests/GUIDE.fr.md`, `nests/TEMPLATES.md`, `nests/Retours-Utilisateurs/content/bugs.md`, `nests/Fabrique-Blueprints/documentation/decompiler-le-jeu.md`, `nests/*/intent.md`, `nests/*/documentation.md`, `src/FormulaEvaluator.cs`, `src/CraftingCalculator.cs`, `src/CustomEnchantmentsBuilder.cs`, `src/EnchantmentScanner.cs`, `src/CraftingUI.cs` (ciblé : variables/formules, prix et schéma JSON), `convert_csv_to_json.py`, `ModConfig/Enchantments.json`, `CraftingSystem.csproj`, `tests/RunPreflightChecks.ps1`, `WOTR-code/blueprints-vanilla/**` (vérification ciblée d'existence d'un blueprint par nom/GUID uniquement, sans exploration).
- **NO-READ** : reste de `WOTR-code/**` (code C# décompilé et dumps), tous les autres fichiers de `src/**`, `ModConfig/Localization.json`, `ModConfig/EnchantmentTemplates.json`, `ModConfig/EnchantmentDescriptionGlossary.json`, `ModConfig/SpellCache.json`, `ModConfig/Info.json`, `tests/Decompile-GameReference.ps1`, `tests/Regression*.md`, `tests/ExtractCraftingLogSignals.ps1`, `README.md`, `UserConfig.props`, `bin/**`, `obj/**`, `.trieste-nests/**`, `nests/<autres>/plan.md`, `nests/<autres>/choices.md`, `nests/<autres>/handoff.md`, `nests/<autres>/content/**` (sauf `Retours-Utilisateurs/content/bugs.md`), et tout autre fichier non listé.

## One-off tasks

- Confirmer en jeu qu'« Unarmed Agile » est proposé sur une amulette, sans pénalité d'emplacement (ligne d'`Enchantments.csv` corrigée le 05/12/2026).
- Tester en jeu l'enchantement d'arme « Attack and Damage Stat » (modèle 111), en mêlée et à distance, pour savoir si `WeaponDamageStatReplacement` et `AttackStatReplacement` fonctionnent.
- Tester en jeu l'enchantement d'arme « Additional Force Damage » (modèle 113).
- Confirmer en jeu que le prix des enchantements personnalisés suit le niveau de l'objet (correctif du 09/12/2026).
