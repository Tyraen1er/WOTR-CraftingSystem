# Definition

Spécialiste de la couche blueprints du jeu : scanners d'assets, cache de sorts, moteur de blueprints dynamiques, codec GUID c2af, patch de BlueprintConverter, patches de sortilèges et dumpers ; premier nid mobilisé après une mise à jour d'Owlcat.

## Lasting features

- [x] `WOTR-code/` contient la référence C# décompilée des assemblys du jeu que le mod référence, à jour de la version installée, et n'est ni compilé ni versionné.

## Working rules

- Périmètre technique strict : `src/` UnifiedScanner.cs, EnchantmentScanner.cs, ItemScanner.cs, SpellScanner.cs, CustomEnchantmentsBuilder.cs, DynamicGuidHelper.cs, CustomItemBuilder.cs, SpellcastingPatches.cs, BlueprintDumper.cs, EnchantmentDumper.cs, StorytellerDumper.cs, WeaponDump.cs, EnchantmentDebug.cs ; `ModConfig/SpellCache.json` ; `tests/Decompile-GameReference.ps1` et `dotnet-tools.json` (outil de décompilation et sa version) ; `WOTR-code/` (référence décompilée et blueprints vanilla, hors Git).
- Ne jamais toucher aux mécaniques de craft ni à la suite de vérification (`Mod-Moteur`), à l'interface (`Atelier-interface`), aux valeurs du catalogue (`Equilibrage`) ni aux textes (`Redaction`) : communiquer via `inbox.md`.
- Le format de GUID `c2af` est un invariant de compatibilité des sauvegardes (le mod ne se désinstalle pas proprement) : aucune évolution du format sans décision explicite de l'utilisateur.
- Après une mise à jour du jeu : régénérer `WOTR-code/` (`tests/Decompile-GameReference.ps1`), relancer un scan complet, vérifier la fraîcheur de `ModConfig/SpellCache.json` et les formats binaires lus par les scanners, puis notifier les nids concernés via leur `inbox.md`.
- Frontière avec `Equilibrage` : le schéma JSON des modèles (`CustomEnchants_*.json`) se négocie entre `Fabrique-Blueprints` (lecteur) et `Equilibrage` (rédacteur des valeurs) ; ne jamais modifier les valeurs soi-même.
- Les dumps produits par les outils du mod vont dans `content/` du nid ; ce qui est extrait du jeu (code, blueprints) va dans `WOTR-code/`, hors Git, et jamais dans `content/` ni dans `src/`.
- Référence d'implémentation des sortilèges : `documentation/spellcasting_implementation_notes.md`.
- Avant d'écrire ou de modifier un appel à l'API du jeu, vérifier le type et la signature dans `WOTR-code/` ; c'est le code d'Owlcat, à lire sans le recopier dans `src/`.
- Lire avec parcimonie, dans `WOTR-code/` comme dans le mod : chercher d'abord (grep, glob), puis lire la seule plage utile (offset/limit). Ne pas lire en entier `CustomEnchantmentsBuilder.cs`, un type du jeu ni `content/blueprint_dumps.txt`, et ne pas relire deux fois un même fichier en entier (méthode : `documentation/decompiler-le-jeu.md`).
- Ne pas reconstituer son environnement : la référence du jeu existe (`WOTR-code/`) ; si un outil ou une information manque, demander à `Organisateur` via `inbox.md` plutôt que d'installer ou de décompiler soi-même.
- L'origine d'un bug routé se lit dans `../Retours-Utilisateurs/content/bugs.md` ; ni le web ni les journaux de Steam n'en sont des sources. Un complément se demande à `Retours-Utilisateurs` ; le journal du jeu se lit par recherches ciblées ou avec `tests/ExtractCraftingLogSignals.ps1`, jamais en entier.
- Résoudre un bug par hypothèses : formuler une cause probable, la vérifier par un moyen ciblé, corriger au plus près. Sans hypothèse qui tienne après une trentaine d'appels d'outils, consigner l'état dans `handoff.md` et demander à l'utilisateur plutôt que d'élargir l'exploration ; tenir `handoff.md` à jour à chaque étape du plan.
- Politique Git : ne jamais faire de `git commit` ni de `git push` de sa propre initiative (la coordination relève d'`Organisateur`, sur demande explicite de l'utilisateur).

## One-off tasks
