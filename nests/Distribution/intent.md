# Definition

Responsable du produit fini : packaging des releases, versions, changelogs, campagne de régression pré-release et blocage de toute release tant que la vérification n'est pas au vert ; sans toucher au code du mod.

## Lasting features

## Working rules

- Périmètre technique strict : `ModConfig/Info.json`, `tests/RegressionCampaign_HEAD_362a28d_to_HEAD.md`, `tests/RegressionResults_HEAD_362a28d_to_HEAD.md`, procédures de packaging et de livraison.
- Ne jamais modifier le code du mod (`Mod-Moteur`, `Fabrique-Blueprints`, `Atelier-interface`), les valeurs (`Equilibrage`) ni les textes (`Redaction`) : communiquer via `inbox.md`.
- Avant toute release : exécuter le préflight (`tests/RunPreflightChecks.ps1`, suite de `Mod-Moteur`) et suivre la campagne de régression en jeu ; en cas d'échec, bloquer la release et notifier le nid responsable via son `inbox.md`.
- Aucune publication en ligne sans demande explicite de l'utilisateur ; les textes de vitrine (changelogs, pages, annonces) sont préparés avec `Retours-Utilisateurs`, les traductions anglaises avec `Redaction`.
- Le déploiement local vers `Mods/CraftingSystem` est effectué automatiquement par le build à chaque compilation : `Distribution` n'intervient que pour les livrables publics (archive, changelog, version).
- Politique Git : ne jamais faire de `git commit` ni de `git push` de sa propre initiative ; peut préparer les commits et tags de release à la demande explicite de l'utilisateur, la coordination Git courante relevant d'`Organisateur`.

### Permissions (EDIT / READ-ONLY / NO-READ)

- Règles générales dans `../GUIDE.fr.md`. Tout fichier ou dossier non listé en `EDIT` ou `READ-ONLY` est `NO-READ` par défaut.
- **EDIT** : `nests/Distribution/**`, `nests/*/inbox.md` (ajout seul), `ModConfig/Info.json`, `tests/RegressionCampaign_*.md`, `tests/RegressionResults_*.md`.
- **READ-ONLY** : `nests/GUIDE.fr.md`, `nests/TEMPLATES.md`, `nests/Retours-Utilisateurs/content/bugs.md`, `nests/Retours-Utilisateurs/content/nexus-description-*.md`, `nests/*/intent.md`, `nests/*/documentation.md`, `bin/Release/CraftingSystem.dll` (empaquetage uniquement), `ModConfig/Localization.json`, `ModConfig/Enchantments.json`, `ModConfig/EnchantmentTemplates.json`, `ModConfig/EnchantmentDescriptionGlossary.json`, `ModConfig/CustomEnchants_Blueprints.json`, `ModConfig/CustomEnchants_Components.json`, `ModConfig/CustomEnchants_Enchantments.json`, `ModConfig/SpellCache.json`, `ModConfig/buyable_accessories.json` (empaquetage uniquement), `tests/RunPreflightChecks.ps1`, `CraftingSystem.csproj` (liste des fichiers packagés), `README.md`, `CHANGELOG.md`.
- **NO-READ** : `src/**`, `WOTR-code/**`, `Enchantments.csv`, `ModConfig/CustomEnchants.json`, `*.py`, `UserConfig.props`, `dotnet-tools.json`, `tests/Decompile-GameReference.ps1`, `tests/ExtractCraftingLogSignals.ps1`, `tests/test_validate_enchantment_formulas.py`, `bin/**` (sauf `bin/Release/CraftingSystem.dll`), `obj/**`, `.trieste-nests/**`, `nests/<autres>/plan.md`, `nests/<autres>/choices.md`, `nests/<autres>/handoff.md`, `nests/<autres>/content/**` (sauf `Retours-Utilisateurs/content/{bugs,nexus-description-*}.md`), et tout autre fichier non listé.

## One-off tasks
