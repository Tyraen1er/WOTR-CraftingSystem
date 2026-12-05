# Documentation du nid Equilibrage

Le réseau des nids et la carte des périmètres sont décrits dans `../Organisateur/documentation.md` : ne pas les recopier ici.

## Sources de valeurs

- `Enchantments.csv` : index statique des enchantements vanilla et homebrew ; compilé vers `ModConfig/Enchantments.json` par `convert_csv_to_json.py` (étape de build de `Mod-Moteur`). Sa colonne `Description` n'alimente pas l'affichage en jeu : le texte des enchantements relève des gabarits de `Redaction`.
- `ModConfig/CustomEnchants_Enchantments.json`, `CustomEnchants_Components.json`, `CustomEnchants_Blueprints.json` : modèles d'enchantements dynamiques — composants, propriétés éditables, formules. Seuls ces trois fichiers scindés sont déployés par le build et lus au runtime (`CustomEnchantmentsBuilder.cs`) ; `ModConfig/CustomEnchants.json` n'est ni déployé ni lu, bien que le préflight et le validateur l'examinent encore.
- `ModConfig/buyable_accessories.json` : accessoires non magiques clonés à l'exécution comme supports vierges.

## Effet des colonnes d'`Enchantments.csv`

- `internType` devient `Type` et décide sous quel type d'objet l'enchantement est listé (arme, armure, autre). Le filtre d'affichage (`CraftingUI.RebuildFilteredList`) ne lit jamais `Slots`.
- `Slots` ne masque rien : restriction explicite lue par `CraftingCalculator.IsWrongSlot` (pénalité de +50 % si l'option est active) et affichée par l'étiquette d'emplacement (jaune au lieu de verte). Pour un enchantement à emplacement unique, elle doit répéter `internType`.
- `Source` est un filtre d'affichage réglé à `TTRPG` par défaut (`CraftingSettings.CurrentSourceFilter`) : une entrée d'une autre source (`Owlcat`, `Owlcat+`) est invisible tant que le joueur n'élargit pas le filtre. La majorité des entrées du CSV porte `Owlcat+` ; les matériaux courants (adamantin, fer froid, mithral, argent, druchite) portent `TTRPG`. Une entrée « absente » en jeu s'explique d'abord par cette colonne.
- Une entrée dont le GUID ne désigne aucun blueprint du jeu est sautée par `CraftingUI.RebuildFilteredList`, sans message dans l'interface ; l'existence d'un blueprint se vérifie hors jeu dans `WOTR-code/blueprints-vanilla/`, à la racine du dépôt.

## Règles de prix (Pathfinder 1e)

- Armes : `bonus² × 2 000` po ; armures et boucliers : `bonus² × 1 000` po ; objets merveilleux : facteurs JSON (défaut `bonus² × 1 000` po).
- Parchemins : `25 × SL × CL` (sort de niveau 0 compté SL 0,5 ; minimum 13 po) ; potions : `50 × SL × CL` (minimum 25 po) ; bâtons (50 charges) : `375 × SL × CL`.
- Sorts sur équipement : `SL × CL × 1 800 × charges / 5` po ; paramètres : usages 1 à 5, CL du minimum du sort à 20, SL 0 à 9, DD 10 à 40.
- CL minimum selon les règles mago/clerc : `SL × 2 − 1`.
- Pénalités : emplacement inadapté +50 % (slots explicites JSON prioritaires) ; capacités multiples sur objet merveilleux +50 % séquentiel ; épique ×10 par défaut (marqué « Epic », ou > 5 bonus d'amélioration, ou > 10 points), multiplicateur réglable de ×1 à ×10 par pas de 0,5 dans les Options, sous l'interrupteur « Enable Epic Multiplier » ; les deux n'existent que si « Enforce Bonus Limits » est activé.
- Mise à niveau : différence de prix entre l'ancien et le nouveau rang au sein d'une famille (ex. Enhancement, Acid Resistance).

## Formules dynamiques

- Les bornes `Min`, `Max`, `DefaultValue` acceptent des expressions (ex. `= SpellMinCasterLevel`, `= 2 * SpellLevel - 1`), résolues en ordre topologique par `FormulaEvaluator.cs` (`Mod-Moteur`).
- Enchantements externes : ajout manuel par GUID dans les JSON ; les GUID inutilisés ne pénalisent pas les performances.
- Overrides JSON : coûts en points, prix fixes, durées de fabrication, slots autorisés, statut épique.
- Variables disponibles : dans `Min`, `Max`, `DefaultValue`, les paramètres du modèle et le contexte de sort (`SpellLevel`, `SpellMinCasterLevel`), ce dernier seulement si le modèle a un paramètre de type `Spell` (côté interface, `CraftingUI.GetEvaluationVariables`, relevant d'`Atelier-interface`). Dans `PointCostFormula`, les seuls paramètres du modèle, plus, pour le modèle 007, `Grade`, `Charges`, `MetamagicCount`, `Metamagic`, `Metamagic2`, `Metamagic3`, `RodPrice1` à `RodPrice3`. Dans `GoldOverrideFormula`, les mêmes plus `MetamagicCount`, `Has<paramètre Métamagique>` et les `PriceTable.*`, qu'ajoute `ResolveDynamicEnchantment` (`src/EnchantmentScanner.cs`) après le calcul des points.
- Seules les bornes acceptent le préfixe `=` ; dans une formule de coût ou d'or, il fait échouer la formule.
- Portée de `FormulaEvaluator` : nombres, variables, `+ - * /`, parenthèses et six fonctions en majuscules. Leurs arguments n'admettent pas de parenthèses de regroupement ; une fonction imbriquée dans une autre ne passe que si l'englobante est appliquée après elle, les fonctions étant traitées dans l'ordre `MAX`, `MIN`, `ABS`, `FLOOR`, `CEIL`, `ROUND`, sans second passage : `ABS(MAX(x, 1))` passe, `MAX(ABS(x), 1)` donne -1.
- Décision de l'utilisateur du 05/12/2026 : l'évaluateur n'est pas modifié avant la release et ne le sera que si un contributeur se heurte à ces limites ; le validateur suffit.
- Une valeur à `-1` signifie qu'une formule a échoué à l'exécution : variable inconnue, syntaxe hors de cette portée, division par zéro. C'est le comportement prévu, pas un plantage.

## Modèles d'enchantements personnalisés

- L'onglet « Custom Enchantments » liste les modèles non marqués `Hidden` des fichiers `_Enchantments` et `_Blueprints` (`CraftingUI.DrawCustomEnchantmentGUI_Content`), filtrés par leurs `Slots` face au type de l'objet sélectionné. Les onze modèles de `_Blueprints` sont tous cachés : ce sont les sous-blueprints atteints par `FeatureModelId`.
- Familles visibles : résistance aux énergies (001, 0 point, `1600 × V − 4000` po) ; altération d'arme +1 à +10 (002) ; caractéristique physique (003, ceinture) et mentale (005, tête) ; jets de sauvegarde (004, épaules, `333 × V²` po pour un jet, `1000 × V²` pour tous) ; classe d'armure (010) ; compétence (011, `100 × V²` po, `V / 5` points) ; dégâts élémentaires additionnels (109, arme : +1d6 à +5d6, type d'énergie au choix, `2000 × n²` po, `n` points) ; DD des sorts (110, toutes écoles : points ×2) ; sortilège (013, tous objets).
- Cachés : métamagie permanente (006), métamagie à charges (008), résistance tous jets (012). Le sceptre métamagique (007) est caché de l'onglet mais se fabrique depuis l'entrée « Rod » du menu principal (`DrawCreateMetamagicRodGUI`).
- Sceptres (007) : grades inférieur (niv. 1–3), normal (1–6), supérieur (1–9). Prix = tableau `Rod` (prix Pathfinder selon le grade et le surcoût de niveau de la métamagie, de 1 à 4, voir `GetMetamagicLevelCost`), la métamagie la plus chère au prix plein, les autres ×1,5, le tout × charges par jour / 3 (1 à 10, 3 par défaut). Les métamagies au-delà de la troisième s'appliquent sans être facturées. Fabrication immédiate, objet livré dans le coffre de l'atelier.
- Ces faits ont été relevés au tag 1.9.5 ; les trois fichiers scindés, `CraftingSettings.cs` et les portions d'interface concernées n'ont pas changé depuis.

## Références du jeu

- Le code C# du jeu est décompilé dans `WOTR-code/` à la racine du dépôt (hors Git, hors build), et les blueprints vanilla s'en extraient depuis `<jeu>\blueprints.zip` : procédure et règles de lecture chez `Fabrique-Blueprints` (`../Fabrique-Blueprints/documentation/decompiler-le-jeu.md`). Les recherches lancées à la racine du dépôt ignorent ce dossier : le viser explicitement, et par besoin, jamais en exploration.

## Outils

- `validate_enchantment_formulas.py` : contrôle avant compilation toute formule des fichiers `CustomEnchants*.json` — bornes, `PointCostFormula`, `GoldOverrideFormula`, `PointCostFormula` des `EnumOverrides` — comme le jeu l'évalue : variables inconnues, boucles de dépendance, syntaxe. Chaque erreur nomme le fichier, le modèle et le champ, cite la formule, dit le problème et la correction ; le préflight de `Mod-Moteur` l'exécute. Ses constantes reproduisent `FormulaEvaluator` (`Mod-Moteur`), `ResolveDynamicEnchantment` (`Fabrique-Blueprints`) et `CraftingUI.GetEvaluationVariables` (`Atelier-interface`) : les faire évoluer ensemble.
- `tests/test_validate_enchantment_formulas.py` : test de non-régression du validateur (fichiers livrés acceptés, fautes injectées refusées avec leur explication), à lancer après toute modification du validateur : `python tests/test_validate_enchantment_formulas.py`. Le préflight de `Mod-Moteur` l'exécute à chaque passage.
- `clean_enchantments.py` : transforme `Unique_Enchantment_Components.json` en `Clean_Enchantments.json` (simplification des valeurs, retrait de champs parasites) ; il ne touche pas au CSV.
