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

Référence des frontières entre nids : c'est ici que se règle tout chevauchement ou litige de périmètre. Les détails propres à chaque domaine vivent dans le nid responsable. Audit des périmètres et du contexte des nids (5 décembre 2026) : `documentation/audit-des-nids-2026-12-05.md`, à relire avant de modifier un périmètre ou une règle commune.

| Nid | Rôle | Fichiers principaux | Volume |
| --- | --- | --- | --- |
| `Mod-Moteur` | mécaniques du mod, vérification technique | `src/` : Main, CraftingCore, CraftingCalculator, FormulaEvaluator, CraftingSettings, DialogActions, InventoryHandler, Helpers (zone grise UI partagée avec `Atelier-interface`) ; `tests/RunPreflightChecks.ps1`, `tests/ExtractCraftingLogSignals.ps1`, `tests/test_validate_enchantment_formulas.py` (test du validateur d'`Equilibrage`), `convert_csv_to_json.py`, `CraftingSystem.csproj`, `UserConfig.props` | ~130 Ko de C# |
| `Fabrique-Blueprints` | couche blueprints du jeu, référence C# décompilée | `src/` : UnifiedScanner, EnchantmentScanner, ItemScanner, SpellScanner, CustomEnchantmentsBuilder, DynamicGuidHelper, CustomItemBuilder, SpellcastingPatches, BlueprintDumper, EnchantmentDumper, StorytellerDumper, WeaponDump, EnchantmentDebug ; `SpellCache.json` ; `tests/Decompile-GameReference.ps1`, `dotnet-tools.json`, `WOTR-code/` (référence décompilée, blueprints vanilla, dumps ; hors Git) | ~233 Ko de C# |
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
- Les réglages du joueur (libellés, valeurs par défaut) n'ont qu'une documentation, chez `Mod-Moteur` ; `Atelier-interface` n'en garde qu'un renvoi (décision du 5 décembre 2026, appliquée par les deux nids à leur prochain passage).

## Pièges et repères

- `CraftingUI.cs` (~200 Ko) et `CustomEnchantmentsBuilder.cs` (~85 Ko) sont des monolithes : y travailler en visée serrée.
- Le build exécute les scripts Python : ne pas déplacer `convert_csv_to_json.py` ni `Enchantments.csv` sans mettre à jour le `.csproj`.
- `SpellCache.json` accélère le démarrage et peut demander régénération après un patch du jeu.
- Le test du validateur (`tests/test_validate_enchantment_formulas.py`, co-maintenu en `EDIT` par `Mod-Moteur` et `Equilibrage`) injecte ses propres modèles d'essai (`T1`, `T2`) et attend un nombre exact d'erreurs : toute règle nouvelle du validateur d'`Equilibrage` exige d'adapter ce test d'affilée, sinon le préflight passe au rouge.
- Log du jeu : `%localappdatalow%\Owlcat Games\Pathfinder Wrath Of The Righteous\Player.log`. À sa fermeture, une `NullReferenceException` dans `CameraRig.OnDisable` est propre au jeu (nom de commandes de caméra déjà détruites), sans frame du mod et présente avant les correctifs du 7 décembre 2026 : ne pas enquêter. `tests/ExtractCraftingLogSignals.ps1` compte les messages normaux du mod comme ses tags et manque les exceptions sans message : lire les lignes, pas seulement les compteurs.
- Le mod ne se désinstalle pas proprement d'une sauvegarde : tout changement du format de GUID `c2af` casse les sauvegardes existantes.
- Traductions russe (Tyrtyt21) et chinoise (NoFires) fournies par des contributeurs externes : prévenir `Redaction` de toute clé nouvelle.
- Canevas Trieste : position, couleur et emoji de chaque nœud vivent dans `.trieste-nests/nodes/<nid>.json` (champs `parent`, `x`, `y`, `color`, `emoji`), éditables à la main faute d'outil dédié.
- `WOTR-code/` : référence C# décompilée du jeu, tenue par `Fabrique-Blueprints` (procédure dans `nests/Fabrique-Blueprints/documentation/decompiler-le-jeu.md`). Hors Git par la règle `.gitignore` de l'utilisateur et hors build par `DefaultItemExcludes` ; les recherches à la racine du dépôt l'ignorent et il faut le viser explicitement. Ne pas y ajouter de `.gitignore`, qui le rendrait invisible aux outils de recherche ; code d'Owlcat, à ne jamais recopier ni committer. Il contient aussi `blueprints-vanilla/` (blueprints extraits de `<jeu>\blueprints.zip`) et `blueprint_dumps.txt` (sorti du dépôt le 5 décembre 2026). La consultent, par règle dans leur `intent.md` : `Fabrique-Blueprints` (propriétaire), `Mod-Moteur`, `Atelier-interface` et `Redaction` ; `Equilibrage` n'a `READ-ONLY` que sur `WOTR-code/blueprints-vanilla/**` (vérification ciblée d'existence d'un blueprint par nom/GUID, le C# décompilé lui restant `NO-READ`).

## Règles de méthode communes

- Règles d'édition (diff le plus petit qui corrige la cause, aucun bruit hors de la tâche, style du fichier, contrats entre nids, escalade par `inbox.md`) : ajoutées le 9 décembre 2026 par décision de l'utilisateur dans `nests/GUIDE.fr.md`, référence unique. Chaque nid producteur (`Mod-Moteur`, `Fabrique-Blueprints`, `Atelier-interface`, `Equilibrage`, `Redaction`) en porte l'application et ses contrats dans une ligne de son `intent.md` ; `Distribution`, `Retours-Utilisateurs` et `Organisateur`, qui n'éditent que de la documentation, relèvent du seul guide.
- Lecture frugale (grep, puis la seule plage utile) et résolution des bugs par hypothèses (cause probable, vérification ciblée, correctif minimal, arrêt et consignation passé une trentaine d'appels d'outils) : inscrites le 5 décembre 2026 chez les quatre nids techniques (`Fabrique-Blueprints`, `Mod-Moteur`, `Atelier-interface`, `Equilibrage`) et la lecture chez `Redaction`, après l'arrêt d'une exploration de 440 000 caractères chez `Fabrique-Blueprints`. Méthode détaillée dans `nests/Fabrique-Blueprints/documentation/decompiler-le-jeu.md`.
- Règles propres au projet, dans `nests/GUIDE.fr.md` : `handoff.md` de 15 lignes au plus ; `intent.md` limité à la définition, aux volontés et aux règles ; aucune modification de l'environnement de travail sans l'accord de l'utilisateur ; système de permissions `EDIT` / `READ-ONLY` / `NO-READ` (décision du 15 décembre 2026, principe du moindre privilège : `NO-READ` par défaut, décliné dans l'`intent.md` de chaque nid). Les nids ne tournent pas forcément sous un même outil : toute instruction devant durer passe par le guide ou les intentions, jamais par la configuration de l'outil (décision du 5 décembre 2026).
- Protocole d'intervention d'`Organisateur` : décision consignée dans ses fichiers, message d'action au nid propriétaire, qui applique lui-même ; correction directe seulement pour une erreur factuelle ou une documentation devenue fausse. Mesure de référence de l'audit : `documentation/audit-des-nids-2026-12-05.md`.
- Noms des nids : un nid porte le même nom partout — dossier de `nests/`, nœud du canevas, conversation Trieste. Le nid d'interface s'appelle `Atelier-interface` ; toute référence à « `Atelier` » est une erreur à corriger.
