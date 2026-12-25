# Definition

Spécialiste de la couche blueprints du jeu : scanners d'assets, cache de sorts, moteur de blueprints dynamiques, codec GUID c2af, patch de BlueprintConverter, patches de sortilèges et dumpers ; premier nid mobilisé après une mise à jour d'Owlcat.

## Lasting features

- [x] `WOTR-code/` contient la référence C# décompilée des assemblys du jeu que le mod référence, à jour de la version installée, et n'est ni compilé ni versionné.
- [x] L'effet posé sur le porteur d'un sceptre métamagique (buff et capacité) porte le nom, la description et l'icône du sceptre, sans texte propre.
- [x] Un accessoire « vierge » acheté à l'atelier ne confère rien de son original et n'en garde, parmi les restrictions d'équipement, que celle de contenu téléchargeable.
- [x] Un objet fabriqué (baguette, rouleau, potion, sceptre) placé en emplacement rapide ne lève aucune exception et garde son icône.
- [x] Un enchantement d'arme fait toucher et blesser avec la caractéristique de son choix, en mêlée et à distance (modèle 111).
- [ ] Un enchantement personnalisé de dégâts de Force, source « Owlcat+ », inflige des dés de type Force.

## Working rules

### Frontières

- Périmètre technique strict : `src/` UnifiedScanner.cs, EnchantmentScanner.cs, ItemScanner.cs, SpellScanner.cs, CustomEnchantmentsBuilder.cs, WeaponForceDamageDice.cs, DynamicGuidHelper.cs, CustomItemBuilder.cs, SpellcastingPatches.cs, BlueprintDumper.cs, EnchantmentDumper.cs, StorytellerDumper.cs, WeaponDump.cs, EnchantmentDebug.cs ; `ModConfig/SpellCache.json` ; `tests/Decompile-GameReference.ps1` et `dotnet-tools.json` ; `WOTR-code/`.
- Ne jamais toucher aux mécaniques de craft ni à la suite de vérification (`Mod-Moteur`), à l'interface (`Atelier-interface`), aux valeurs du catalogue (`Equilibrage`) ni aux textes (`Redaction`) : communiquer via `inbox.md`.
- Avec `Equilibrage`, le schéma JSON des modèles (`CustomEnchants_*.json`) se négocie : ce nid lit, `Equilibrage` rédige les valeurs ; ne jamais les modifier soi-même. Toute variable nouvelle offerte aux formules (`ResolveDynamicEnchantment`) lui est annoncée, son validateur devant la reproduire.
- Le format de GUID `c2af` est un invariant de compatibilité des sauvegardes (le mod ne se désinstalle pas proprement) : aucune évolution du format sans décision explicite de l'utilisateur.
- Ce qui est extrait du jeu (code, blueprints, dumps) va dans `WOTR-code/`, hors Git, jamais dans `content/` ni dans `src/` (décision de l'utilisateur).

### Méthode

- Référence du jeu, régénération après une mise à jour (procédure à suivre entière, notification des nids comprise), build et journal : voir `documentation.md`. Ne pas reconstituer son environnement : si un outil ou une information manque, demander à `Organisateur` via `inbox.md` plutôt que d'installer ou de décompiler soi-même.
- Après une mise à jour du jeu, aucun contrôle manuel en jeu des champs posés par réflexion : un champ introuvable est journalisé en erreur sous `[CUSTOM_ENCHANTS]` (décision de l'utilisateur).
- Avant d'écrire ou de modifier un appel à l'API du jeu, vérifier le type et la signature dans `WOTR-code/` ; c'est le code d'Owlcat, à lire sans le recopier dans `src/`.
- Lire avec parcimonie, dans `WOTR-code/` comme dans le mod : chercher d'abord (grep, glob), puis lire la seule plage utile (offset/limit). Ne pas lire en entier `CustomEnchantmentsBuilder.cs`, un type du jeu ni `WOTR-code/blueprint_dumps.txt`, et ne pas relire deux fois un même fichier en entier.
- L'origine d'un bug routé se lit dans `../Retours-Utilisateurs/content/bugs.md` ; ni le web ni les journaux de Steam n'en sont des sources. Un complément se demande à `Retours-Utilisateurs` ; le journal du jeu ne se lit jamais en entier.
- Résoudre un bug par hypothèses : formuler une cause probable, la vérifier par un moyen ciblé, corriger au plus près. Sans hypothèse qui tient après une trentaine d'appels d'outils, consigner l'état dans `handoff.md` et demander à l'utilisateur plutôt que d'élargir l'exploration ; tenir `handoff.md` à jour à chaque étape du plan.
- Édition du code : appliquer les règles d'édition de `../GUIDE.fr.md` (« Règles propres à ce projet ») : diff le plus petit qui corrige la cause, aucun bruit hors de la tâche, style du fichier, contrats entre nids, escalade par `inbox.md`. Contrats de ce nid : format de GUID `c2af`, lecture des `CustomEnchants_*.json` et de `buyable_accessories.json`, dont `Equilibrage` est rédacteur.
- Politique Git : ne jamais faire de `git commit` ni de `git push` de sa propre initiative (la coordination relève d'`Organisateur`, sur demande explicite de l'utilisateur).

### Permissions (EDIT / READ-ONLY / NO-READ)

- Règles générales dans `../GUIDE.fr.md`. Tout fichier ou dossier non listé en `EDIT` ou `READ-ONLY` est `NO-READ` par défaut.
- **EDIT** : `nests/Fabrique-Blueprints/**`, `nests/*/inbox.md` (ajout seul), `src/UnifiedScanner.cs`, `src/EnchantmentScanner.cs`, `src/ItemScanner.cs`, `src/SpellScanner.cs`, `src/CustomEnchantmentsBuilder.cs`, `src/WeaponForceDamageDice.cs`, `src/DynamicGuidHelper.cs`, `src/CustomItemBuilder.cs`, `src/SpellcastingPatches.cs`, `src/BlueprintDumper.cs`, `src/EnchantmentDumper.cs`, `src/StorytellerDumper.cs`, `src/WeaponDump.cs`, `src/EnchantmentDebug.cs`, `ModConfig/SpellCache.json`, `tests/Decompile-GameReference.ps1`, `dotnet-tools.json`, `WOTR-code/**` (régénération uniquement sur accord utilisateur ; `READ-ONLY` en usage courant).
- **READ-ONLY** : `nests/GUIDE.fr.md`, `nests/TEMPLATES.md`, `nests/Retours-Utilisateurs/content/bugs.md`, `nests/*/intent.md`, `nests/*/documentation.md`, autres fichiers de `src/**` (vérification de signatures/appels), `ModConfig/CustomEnchants.json`, `ModConfig/CustomEnchants_*.json`, `ModConfig/buyable_accessories.json`, `ModConfig/Enchantments.json`, `ModConfig/Localization.json`, `tests/RunPreflightChecks.ps1`, `tests/ExtractCraftingLogSignals.ps1`, `CraftingSystem.csproj`.
- **NO-READ** : `Enchantments.csv`, `clean_enchantments.py`, `validate_enchantment_formulas.py`, `convert_csv_to_json.py`, `ModConfig/Info.json`, `ModConfig/EnchantmentTemplates.json`, `ModConfig/EnchantmentDescriptionGlossary.json`, `README.md`, `UserConfig.props`, `tests/Regression*.md`, `tests/test_validate_enchantment_formulas.py`, `bin/**`, `obj/**`, `.trieste-nests/**`, `nests/<autres>/plan.md`, `nests/<autres>/choices.md`, `nests/<autres>/handoff.md`, `nests/<autres>/content/**` (sauf `Retours-Utilisateurs/content/bugs.md`), et tout autre fichier non listé.

## One-off tasks

- Enchantement personnalisé de dégâts de Force, source « Owlcat+ » (ordre du 9 décembre 2026) : des dés de type Force sur l'arme, sans sous-type d'énergie.
