# Documentation du nid Organisateur

## Le dépôt en bref

Mod C# / .NET Framework 4.8 pour Pathfinder: Wrath of the Righteous (Unity Mod Manager + Harmony) : système d'artisanat, d'enchantements et de sorts sur équipement centré sur le PNJ Wilcer Garms. `README.md` est la documentation de référence actuelle (côté utilisateur et développeur). Le build compile, exécute `convert_csv_to_json.py` (CSV → `ModConfig/Enchantments.json`) et déploie vers `Mods/CraftingSystem` du jeu ; `UserConfig.props` (suivi par Git, avec le chemin Steam de l'auteur) définit `<WrathPath>` ; la chaîne se réduit à `dotnet build` et Python (recette dans `Mod-Moteur/documentation.md`).

## Réseau de référence : KotOR 2 D20-Overhaul

Le projet voisin `C:\Users\emman\Desktop\dev\Kotor2 D20-Overhaul` exploite un réseau de 10 nids que l'utilisateur trouve convenable et qui sert de modèle : `Organisateur` (coordination, politique Git), `Mod-Moteur` (chef développeur, tout le code), `Patch-Binaire` (reverse engineering de l'exécutable), `Utilitaire` (outils compagnons hors-jeu), `Equilibrage` (contrat mathématique, valeurs des CSV), `Rédacteur-en-chef` (plume FR, lore, guides), `Traducteur-EN` (localisation EN), `Distribution` (produit fini, packaging, releases), `Retours-Utilisateurs` (tri et routage des retours joueurs, vitrine), `Backup-GLM` (reprise du travail quand le forfait de tokens de l'IA principale est épuisé).

Schéma repris :

- nids = rôles (« qui fait quoi ») plutôt que couches techniques ;
- chaque nid déclare dans `intent.md` un périmètre technique strict (liste de fichiers) et ses frontières avec les voisins (ne jamais toucher X ; notifier via `inbox.md`) ;
- communication inter-nids par `inbox.md`, jamais de réveil d'un agent sans autorisation de l'utilisateur ;
- politique Git commune : aucun commit ni push sans demande explicite, `Organisateur` coordonne ;
- `Distribution` bloque toute release tant que la vérification technique n'est pas au vert ;
- `Retours-Utilisateurs` ne publie jamais à la place de l'utilisateur.

Différences WOTR : pas de patch binaire d'exécutable — l'équivalent du spécialiste profond (`Patch-Binaire`) est `Fabrique-Blueprints`, qui remplace l'édition de l'exécutable par le scan des assets du jeu et la fabrication dynamique de blueprints ; pas d'outil compagnon externe à ce jour ; quatre langues dans un seul `Localization.json` (EN/FR/RU/zhCN) et un volet rédactionnel plus faible → un seul nid éditorial au lieu de deux ; en revanche l'interface IMGUI est massive (`CraftingUI.cs` ~200 Ko) → nid `Atelier-interface` dédié.

## Carte des domaines et périmètres

Référence des frontières entre nids : c'est ici que se règle tout chevauchement ou litige de périmètre. Les détails propres à chaque domaine vivent dans le nid responsable.

| Nid | Rôle | Fichiers principaux | Volume |
| --- | --- | --- | --- |
| `Mod-Moteur` | mécaniques du mod, vérification technique | `src/` : Main, CraftingCore, CraftingCalculator, FormulaEvaluator, CraftingSettings, DialogActions, InventoryHandler, Helpers (zone grise UI partagée avec `Atelier-interface`) ; `tests/RunPreflightChecks.ps1`, `tests/ExtractCraftingLogSignals.ps1`, `convert_csv_to_json.py`, `CraftingSystem.csproj`, `UserConfig.props` | ~130 Ko de C# |
| `Fabrique-Blueprints` | couche blueprints du jeu | `src/` : UnifiedScanner, EnchantmentScanner, ItemScanner, SpellScanner, CustomEnchantmentsBuilder, DynamicGuidHelper, CustomItemBuilder, SpellcastingPatches, BlueprintDumper, EnchantmentDumper, StorytellerDumper, WeaponDump, EnchantmentDebug ; `SpellCache.json` | ~233 Ko de C# |
| `Atelier-interface` | interface joueur | `src/` : CraftingUI, NamingItem, TooltipPatches | ~216 Ko |
| `Equilibrage` | valeurs et économie | `Enchantments.csv`, `ModConfig/CustomEnchants*.json`, `ModConfig/buyable_accessories.json`, `clean_enchantments.py`, `validate_enchantment_formulas.py` | ~290 Ko de données |
| `Redaction` | textes joueur, quatre langues | `ModConfig/` : Localization.json, EnchantmentTemplates.json, EnchantmentDescriptionGlossary.json ; `src/` : DescriptionManager, EnchantmentDescriptionGenerator | ~300 Ko |
| `Distribution` | produit fini et releases | `ModConfig/Info.json`, `tests/RegressionCampaign*.md`, `tests/RegressionResults*.md`, packaging des archives, changelogs, déploiement local | ~6 Ko + procédures |
| `Retours-Utilisateurs` | tri et routage des retours, documentation joueur, vitrine | registre `content/bugs.md`, `README.md` (section « Installation and Usage »), `FAQ.md`, `CHANGELOG.md` | — |
| `Backup-GLM` | reprise en fin de forfait de tokens | aucun fichier propre, procédure | — |

Documents racine redistribués : `spellcasting_implementation_notes.md` → `Fabrique-Blueprints/documentation/`, `blueprint_dumps.txt` → `Fabrique-Blueprints/content/` ; le doublon racine de `SpellCache.json` a été supprimé, la copie de `ModConfig/` fait foi.

## Documentation du dépôt

- `Retours-Utilisateurs` rédige la documentation joueur : section « Installation and Usage » du `README.md`, `FAQ.md` et `CHANGELOG.md` à la racine. Arbitrage du 5 décembre 2026 validé par l'utilisateur : le nid qui connaît les questions les rédige lui-même, plutôt que de les router à `Redaction` (textes en jeu) ou `Distribution` (livrables), dont ni l'un ni l'autre ne porte le README.
- Le reste du `README.md` suit le nid responsable de son sujet : environnement et tests → `Mod-Moteur` ; « Maintainer Notes » → `Organisateur` ; fonctionnalités, équilibrage, remerciements → l'utilisateur.

## Pièges et repères

- `CraftingUI.cs` (~200 Ko) et `CustomEnchantmentsBuilder.cs` (~85 Ko) sont des monolithes : y travailler en visée serrée.
- Le build exécute les scripts Python : ne pas déplacer `convert_csv_to_json.py` ni `Enchantments.csv` sans mettre à jour le `.csproj`.
- `SpellCache.json` accélère le démarrage et peut demander régénération après un patch du jeu.
- Log du jeu : `%localappdatalow%\Owlcat Games\Pathfinder Wrath Of The Righteous\Player.log`.
- Le mod ne se désinstalle pas proprement d'une sauvegarde : tout changement du format de GUID `c2af` casse les sauvegardes existantes.
- Traductions russe (Tyrtyt21) et chinoise (NoFires) fournies par des contributeurs externes : prévenir `Redaction` de toute clé nouvelle.
- Canevas Trieste : position, couleur et emoji de chaque nœud vivent dans `.trieste-nests/nodes/<nid>.json` (champs `parent`, `x`, `y`, `color`, `emoji`), éditables à la main faute d'outil dédié.
- Noms des nids : un nid porte le même nom partout — dossier de `nests/`, nœud du canevas, conversation Trieste. Le nid d'interface s'appelle `Atelier-interface` ; toute référence à « `Atelier` » est une erreur à corriger.
