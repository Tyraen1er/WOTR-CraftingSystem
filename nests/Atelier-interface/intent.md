# Definition

Développeur de l'interface joueur : fenêtre d'atelier IMGUI, listes paginées, recherche et filtres, mise à l'échelle, personnalisation nom/description/icône et tooltips des objets personnalisés.

## Lasting features

- [ ] Le filtre de source (« Source display ») s'applique à la liste classique et à l'onglet des personnalisés, valeurs d'énumération comprises : ce qu'il n'autorise pas est masqué (décision de l'utilisateur du 9 décembre 2026).
- [ ] Chez Wilcer, le joueur choisit l'effet ou le sort et la capacité de 1 à 50 projectiles livrés. Il peut acheter la recharge complète à la fabrication ou plus tard. La fiche et l'infobulle montrent les charges et l'état de recharge. La barre d'action native gère l'activation et le compteur en combat.
- [ ] En service, un carquois rechargeable garde son droit en cas d'agrandissement. Un ancien quota partiel donne un crédit sur l'achat de la recharge complète, et le lot seul reste possible. Les projets déjà payés conservent leurs conditions.
- [ ] « Source display » filtre les effets de carquois à fabriquer. Tous les sorts éligibles et les services sur les carquois acquis restent accessibles.
- [ ] L'onglet Sort des carquois propose Ennemis par défaut, Alliés pour le Tir de soutien et Tous pour l'ensemble des sorts éligibles. La fiche d'un sort réservé aux alliés indique comment utiliser le Tir de soutien.

## Working rules

- Périmètre technique strict : `src/` CraftingUI.cs, NamingItem.cs, TooltipPatches.cs.
- `CraftingUI.cs` (~200 Ko) est un monolithe : y intervenir en visée serrée, jamais en réécriture large sans accord de l'utilisateur.
- Lire avec parcimonie : chercher d'abord (grep) dans `CraftingUI.cs`, puis lire la seule plage utile (offset/limit), sans le lire en entier ni le relire. Même règle pour vérifier un type ou une signature du jeu dans `WOTR-code/`, la référence C# décompilée tenue par `Fabrique-Blueprints` (méthode : `../Fabrique-Blueprints/documentation/decompiler-le-jeu.md`).
- Un bug routé se résout par hypothèses : cause probable, vérification ciblée, correctif minimal. Son origine se lit dans `../Retours-Utilisateurs/content/bugs.md`, pas sur le web ; sans hypothèse qui tienne après une trentaine d'appels d'outils, consigner l'état dans `handoff.md` et demander à l'utilisateur.
- Ne jamais toucher aux mécaniques (`Mod-Moteur`), à la couche blueprints (`Fabrique-Blueprints`), aux valeurs (`Equilibrage`) ni aux textes (`Redaction`) : communiquer via `inbox.md`.
- Zone grise `Helpers.cs` : les widgets UI qu'il contient appartiennent à `Mod-Moteur` ; proposer les retouches via son `inbox.md`, jamais en direct.
- Toute nouvelle chaîne affichée au joueur passe par `Redaction` (clé de localisation, quatre langues) : aucune chaîne brute en français ou en anglais dans le code d'interface.
- Édition du code : appliquer les règles d'édition de `../GUIDE.fr.md` (« Règles propres à ce projet ») : diff le plus petit qui corrige la cause, aucun bruit hors de la tâche, style du fichier, contrats entre nids, escalade par `inbox.md`. Elles font pendant à la visée serrée imposée à `CraftingUI.cs`. Contrats de ce nid : clés de localisation de `Redaction`, widgets de `Helpers.cs` appartenant à `Mod-Moteur`.
- Politique Git : ne jamais faire de `git commit` ni de `git push` de sa propre initiative (la coordination relève d'`Organisateur`, sur demande explicite de l'utilisateur).

### Permissions (EDIT / READ-ONLY / NO-READ)

- Règles générales dans `../GUIDE.fr.md`. Tout fichier ou dossier non listé en `EDIT` ou `READ-ONLY` est `NO-READ` par défaut.
- **EDIT** : `nests/Atelier-interface/**`, `nests/*/inbox.md` (ajout seul), `src/CraftingUI.cs`, `src/NamingItem.cs`, `src/TooltipPatches.cs`.
- **READ-ONLY** : `nests/GUIDE.fr.md`, `nests/TEMPLATES.md`, `nests/Retours-Utilisateurs/content/bugs.md`, `nests/Fabrique-Blueprints/documentation/decompiler-le-jeu.md`, `nests/*/intent.md`, `nests/*/documentation.md`, `src/Helpers.cs`, `src/CraftingCore.cs`, `src/CraftingCalculator.cs`, `src/CraftingSettings.cs`, `src/Main.cs`, `src/DescriptionManager.cs`, `src/EnchantmentDescriptionGenerator.cs`, `src/UnifiedScanner.cs`, `src/EnchantmentScanner.cs`, `src/ItemScanner.cs`, `src/SpellScanner.cs`, `src/CustomEnchantmentsBuilder.cs` (signatures appelées par l'UI), `ModConfig/Localization.json`, `ModConfig/CustomEnchants_*.json`, `FAQ.md` (dès sa création), `WOTR-code/**` (lecture frugale uniquement), `tests/RunPreflightChecks.ps1`, `tests/ExtractCraftingLogSignals.ps1`, `bin/Release/CraftingSystem.dll` (uniquement contrôle d'horodatage et `ilspycmd -il` sur ses propres types pour résoudre un offset `IL_xxxx` de `Player.log`).
- **NO-READ** : `Enchantments.csv`, `clean_enchantments.py`, `validate_enchantment_formulas.py`, `convert_csv_to_json.py`, `ModConfig/SpellCache.json`, `ModConfig/Info.json`, `ModConfig/Enchantments.json`, `ModConfig/buyable_accessories.json`, `ModConfig/EnchantmentTemplates.json`, `ModConfig/EnchantmentDescriptionGlossary.json`, autres fichiers de `src/**` (`CustomItemBuilder.cs`, dumpers, debug, `SpellcastingPatches.cs`, `DynamicGuidHelper.cs`, `DialogActions.cs`, `InventoryHandler.cs`, `FormulaEvaluator.cs`, `WeaponForceDamageDice.cs`), `tests/Decompile-GameReference.ps1`, `tests/Regression*.md`, `tests/test_validate_enchantment_formulas.py`, `CraftingSystem.csproj`, `UserConfig.props`, `README.md`, `bin/**` (sauf `bin/Release/CraftingSystem.dll` ci-dessus), `obj/**`, `.trieste-nests/**`, `nests/<autres>/plan.md`, `nests/<autres>/choices.md`, `nests/<autres>/handoff.md`, `nests/<autres>/content/**` (sauf `Retours-Utilisateurs/content/bugs.md`), et tout autre fichier non listé.

## One-off tasks

- BUG-005 (objet équipé absent de la fenêtre) : traité par la documentation seule — la consigne de retirer l'objet avant de le confier à Garms figure dans la FAQ joueur, que rédige `Retours-Utilisateurs` ; ni indication en jeu ni changement de code (décision du 5 décembre 2026). Retirer cette ligne quand la FAQ est vérifiée.
