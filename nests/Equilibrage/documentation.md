# Documentation du nid Equilibrage

Le réseau des nids et la carte des périmètres sont décrits dans `../Organisateur/documentation.md` : ne pas les recopier ici.

## Sources de valeurs

- `Enchantments.csv` : index statique des enchantements vanilla et homebrew ; compilé vers `ModConfig/Enchantments.json` par `convert_csv_to_json.py` (étape de build de `Mod-Moteur`).
- `ModConfig/CustomEnchants_Enchantments.json`, `CustomEnchants_Components.json`, `CustomEnchants_Blueprints.json` : modèles d'enchantements dynamiques — composants, propriétés éditables, formules. Seuls ces trois fichiers scindés sont déployés par le build et lus au runtime (`CustomEnchantmentsBuilder.cs`) ; `ModConfig/CustomEnchants.json` n'est ni déployé ni lu, bien que le préflight et le validateur l'examinent encore.
- `ModConfig/buyable_accessories.json` : accessoires non magiques clonés à l'exécution comme supports vierges.

## Règles de prix (Pathfinder 1e)

- Armes : `bonus² × 2 000` po ; armures et boucliers : `bonus² × 1 000` po ; objets merveilleux : facteurs JSON (défaut `bonus² × 1 000` po).
- Parchemins : `25 × SL × CL` (sort de niveau 0 compté SL 0,5 ; minimum 13 po) ; potions : `50 × SL × CL` (minimum 25 po) ; bâtons (50 charges) : `375 × SL × CL`.
- Sorts sur équipement : `SL × CL × 1 800 × charges / 5` po ; paramètres : usages 1 à 5, CL du minimum du sort à 20, SL 0 à 9, DD 10 à 40.
- CL minimum selon les règles mago/clerc : `SL × 2 − 1`.
- Pénalités : emplacement inadapté +50 % (slots explicites JSON prioritaires) ; capacités multiples sur objet merveilleux +50 % séquentiel ; épique ×10 (marqué « Epic », ou > 5 bonus d'amélioration, ou > 10 points).
- Mise à niveau : différence de prix entre l'ancien et le nouveau rang au sein d'une famille (ex. Enhancement, Acid Resistance).

## Formules dynamiques

- Les bornes `Min`, `Max`, `DefaultValue` acceptent des expressions (ex. `= SpellMinCasterLevel`, `= 2 * SpellLevel - 1`), résolues en ordre topologique par `FormulaEvaluator.cs` (`Mod-Moteur`).
- Enchantements externes : ajout manuel par GUID dans les JSON ; les GUID inutilisés ne pénalisent pas les performances.
- Overrides JSON : coûts en points, prix fixes, durées de fabrication, slots autorisés, statut épique.

## Références du jeu

- Le code C# du jeu est décompilé dans `WOTR-code/` à la racine du dépôt (hors Git, hors build), et les blueprints vanilla s'en extraient depuis `<jeu>\blueprints.zip` : procédure et règles de lecture chez `Fabrique-Blueprints` (`../Fabrique-Blueprints/documentation/decompiler-le-jeu.md`). Les recherches lancées à la racine du dépôt ignorent ce dossier : le viser explicitement, et par besoin, jamais en exploration.

## Outils

- `validate_enchantment_formulas.py` : détecte les variables inconnues et les boucles de dépendances circulaires — doit passer avant compilation (intégré au préflight de `Mod-Moteur`).
- `clean_enchantments.py` : nettoyage du CSV.
