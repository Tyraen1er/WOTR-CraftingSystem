# Definition

Rédaction et localisation des textes joueur : Localization.json (anglais, français, russe, chinois simplifié), gabarits et glossaire de descriptions, génération de descriptions et de noms, terminologie Pathfinder 1e.

## Lasting features

## Working rules

- Périmètre technique strict : `ModConfig/` Localization.json, EnchantmentTemplates.json, EnchantmentDescriptionGlossary.json ; `src/` DescriptionManager.cs, EnchantmentDescriptionGenerator.cs.
- Ne jamais modifier les valeurs du catalogue (`Equilibrage`), le code du mod (`Mod-Moteur`, `Fabrique-Blueprints`) ni l'interface (`Atelier-interface`) : communiquer via `inbox.md`.
- Les quatre langues traduites (anglais, français, russe, chinois simplifié) restent en parité : toute clé nouvelle est remplie dans les quatre langues ; le russe (Tyrtyt21) et le chinois (NoFires) sont communautaires, signaler à l'utilisateur les clés en attente de traduction.
- Une langue absente d'une clé reçoit l'anglais par repli (`LocalizedText.GetText`, `Helpers.ApplyLocalization`) : ne jamais laisser de texte partiel dans une langue.
- Zone grise `Helpers.cs` : les API de localisation qu'il héberge (`LocalizedText`, `GetString`, `LoadLocalization`, `ApplyLocalization`) appartiennent à `Mod-Moteur` ; proposer leurs évolutions via son `inbox.md`.
- Notifier `Atelier-interface` via son `inbox.md` quand une clé nouvelle doit s'afficher dans l'interface, et `Mod-Moteur` quand un texte de log est concerné.
- Lire avec parcimonie : chercher d'abord (grep) dans `EnchantmentTemplates.json`, `Localization.json` et `EnchantmentDescriptionGenerator.cs`, puis lire la seule plage utile (offset/limit). Pour vérifier un type de composant ou un champ utilisé dans un gabarit, consulter de la même façon `WOTR-code/`, la référence C# décompilée du jeu (méthode : `../Fabrique-Blueprints/documentation/decompiler-le-jeu.md`).
- La terminologie respecte Pathfinder 1e dans chaque langue (dons, sorts, objets, caractéristiques).
- Édition des textes : appliquer les règles d'édition de `../GUIDE.fr.md` (« Règles propres à ce projet ») : diff le plus petit qui corrige la cause, aucun bruit hors de la tâche, style du fichier, contrats entre nids, escalade par `inbox.md`. Contrats de ce nid : clés de `Localization.json` que lit le code des autres nids.
- Politique Git : ne jamais faire de `git commit` ni de `git push` de sa propre initiative (la coordination relève d'`Organisateur`, sur demande explicite de l'utilisateur).

### Permissions (EDIT / READ-ONLY / NO-READ)

- Règles générales dans `../GUIDE.fr.md`. Tout fichier ou dossier non listé en `EDIT` ou `READ-ONLY` est `NO-READ` par défaut.
- **EDIT** : `nests/Redaction/**`, `nests/*/inbox.md` (ajout seul), `ModConfig/Localization.json`, `ModConfig/EnchantmentTemplates.json`, `ModConfig/EnchantmentDescriptionGlossary.json`, `src/DescriptionManager.cs`, `src/EnchantmentDescriptionGenerator.cs`.
- **READ-ONLY** : `nests/GUIDE.fr.md`, `nests/TEMPLATES.md`, `nests/Retours-Utilisateurs/content/bugs.md`, `nests/Fabrique-Blueprints/documentation/decompiler-le-jeu.md`, `nests/*/intent.md`, `nests/*/documentation.md`, `src/Main.cs`, `src/Helpers.cs`, `src/CraftingUI.cs`, `src/TooltipPatches.cs`, `src/NamingItem.cs`, `src/CraftingSettings.cs`, `src/DialogActions.cs`, `src/CustomEnchantmentsBuilder.cs`, `src/EnchantmentScanner.cs` (vérification ciblée des clés de localisation, `ui_enum_` et postfix), `ModConfig/CustomEnchants_*.json`, `ModConfig/Info.json`, `Enchantments.csv` (libellés/noms à localiser), `WOTR-code/**` (lecture frugale pour composants/champs des gabarits), `tests/RunPreflightChecks.ps1`, `tests/Regression*.md` (frugal, retours d'affichage de textes).
- **NO-READ** : tous les autres fichiers de `src/**`, `ModConfig/SpellCache.json`, `ModConfig/buyable_accessories.json`, `ModConfig/Enchantments.json`, `clean_enchantments.py`, `validate_enchantment_formulas.py`, `convert_csv_to_json.py`, `CraftingSystem.csproj`, `UserConfig.props`, `tests/Decompile-GameReference.ps1`, `tests/ExtractCraftingLogSignals.ps1`, `tests/test_validate_enchantment_formulas.py`, `README.md`, `bin/**`, `obj/**`, `.trieste-nests/**`, `nests/<autres>/plan.md`, `nests/<autres>/choices.md`, `nests/<autres>/handoff.md`, `nests/<autres>/content/**` (sauf `Retours-Utilisateurs/content/bugs.md`), et tout autre fichier non listé.

## One-off tasks
