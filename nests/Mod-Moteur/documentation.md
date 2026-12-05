# Documentation du nid Mod-Moteur

Le réseau des nids et la carte des périmètres sont décrits dans `../Organisateur/documentation.md` : ne pas les recopier ici.

## Mécaniques de craft

- `CraftingCore.cs` : `CraftingProject`, `CraftingActions` et `UnitPartWilcerWorkshop` (projets actifs, objets déposés).
- Temps de fabrication : 1 jour par 1 000 po (minimum 1 jour) ; progression à l'ouverture ou à l'interaction avec l'atelier ; option « craft instantané » dans les réglages, désactivée par défaut.
- `CraftingCalculator.cs` : coûts en points et en or, pénalité d'emplacement (+50 %), pénalité de capacités multiples sur objets merveilleux (+50 %, calcul séquentiel dans la file), tarification des mises à niveau par différence au sein d'une famille.
- `FormulaEvaluator.cs` : évaluateur d'expressions mathématiques ; les formules en données sont résolues en ordre topologique de dépendances (variables définies chez `Equilibrage`).
- `CraftingSettings.cs` : réglages UMM (multiplicateurs, limites, drapeaux), sérialisation XML/JSON, mise à l'échelle de l'interface.
- `DialogActions.cs` : injection de dialogue et déclencheurs PNJ (Wilcer Garms au camp et à Drezen, PNJ de la tour des mages en acte 4) ; accès aussi par le menu UMM.
- `InventoryHandler.cs` : coffre virtuel synchronisé avec le Loot UI du jeu.

## Chaîne de compilation en ligne de commande

Tout se fait en CLI, sans Visual Studio. Vérifié le 5 décembre 2026 : build complet en 16 s, 0 avertissement, 0 erreur, puis mod chargé en jeu.

- **SDK .NET** : le projet est de style SDK (`Microsoft.NET.Sdk`, cible .NET Framework 4.8) et se compile avec le seul SDK — `dotnet build CraftingSystem.csproj -c Release` — sans targeting pack .NET Framework (le SDK apporte les assemblys de référence par un package implicite). Machine de travail : SDK 10.0.404 installé machine (`winget install Microsoft.DotNet.SDK.10`) dans `C:\Program Files\dotnet`, visible en tapant `dotnet`.
- **Python 3** : obligatoire, la tâche `Exec` du `PostBuild` lance `python convert_csv_to_json.py` et fait échouer la compilation s'il est absent ou en erreur. Les trois scripts Python n'utilisent que la bibliothèque standard : aucun `pip`. Machine de travail : Python 3.14.7.
- **Unity Mod Manager** : fournit la 19e référence du `.csproj`, `$(WrathPath)\UnityModManager\UnityModManager.dll`. Il s'installe dans le jeu avec son propre installateur (`UnityModManager.exe`, ou `Console.exe` dans le même dossier) et dépose `winhttp.dll` et `doorstep_config.ini` à la racine du jeu, plus `Wrath_Data\Managed\UnityModManager\` (DLL, `0Harmony.dll`, `dnlib.dll`, `Config.xml`). Machine de travail : UMM 0.33.4, jeu 2.7.0x.
- **Restauration NuGet** en ligne, une seule dépendance publique (`Krafs.Publicizer`).
- **Effets de bord du build** : `ModConfig/Enchantments.json` régénéré (ignoré par Git), puis déploiement automatique de la DLL et de `ModConfig/` dans `Mods/CraftingSystem` du jeu. Compiler sans toucher au jeu : `-p:ModInstallPath=<dossier temporaire>`.
- **Chemin du jeu différent de celui de l'auteur** : `UserConfig.props` est suivi par Git (la ligne d'ignore est postérieure) ; passer `-p:WrathPath=<jeu>\Wrath_Data\Managed` plutôt que de le modifier.
- **Vérifier qu'un build se charge en jeu** : lancer le jeu, puis chercher `[CraftingSystem] Active.` et `[Manager] FINISH. SUCCESSFUL LOADED 1/1 MODS.` dans le `Player.log` du jeu (`%localappdatalow%\Owlcat Games\Pathfinder Wrath Of The Righteous\`).

## Outils

- `tests/RunPreflightChecks.ps1` : compile en Release, valide la syntaxe JSON de `CustomEnchants.json` et `Localization.json`, exécute `validate_enchantment_formulas.py` (outil d'`Equilibrage`). Il s'arrête en code de sortie non nul si la compilation ou la validation échoue.
- `tests/ExtractCraftingLogSignals.ps1` : compte les signaux d'erreur du mod dans le `Player.log` et affiche les 30 dernières lignes à risque. Au lancement testé le 5 décembre 2026, tous les compteurs étaient à 0.

## Pièges

- `WOTR-code/` à la racine du dépôt est la référence C# décompilée du jeu : les recherches lancées à la racine l'ignorent (dossier ignoré par Git), il faut le viser explicitement. Propriétaire et procédure : `../Fabrique-Blueprints/documentation/decompiler-le-jeu.md`.
- PowerShell ne réagit pas à un exécutable qui échoue, même avec `$ErrorActionPreference = "Stop"` : tout nouveau script qui appelle `dotnet` ou `python` doit vérifier `$LASTEXITCODE` lui-même.
- Le mod ne peut pas être désinstallé proprement d'une sauvegarde : tout ce qui persiste en sauvegarde (identifiants d'objets, GUID fabriqués) doit rester compatible.
- Les scanners, le moteur de blueprints et le codec GUID relèvent de `Fabrique-Blueprints` : passer par son `inbox.md`.
