# Documentation du nid Mod-Moteur

Le réseau des nids et la carte des périmètres sont décrits dans `../Organisateur/documentation.md` : ne pas les recopier ici.

## Mécaniques de craft

- `CraftingCore.cs` : `CraftingProject`, `CraftingActions` et `UnitPartWilcerWorkshop` (projets actifs, objets déposés).
- Temps de fabrication : 1 jour par 1 000 po (minimum 1 jour) ; progression à l'ouverture ou à l'interaction avec l'atelier ; option « craft instantané » dans les réglages, désactivée par défaut.
- `CraftingCalculator.cs` : coûts en points et en or, pénalité d'emplacement (+50 %), pénalité de capacités multiples sur objets merveilleux (+50 %, calcul séquentiel dans la file), tarification des mises à niveau par différence au sein d'une famille.
- `FormulaEvaluator.cs` : évaluateur d'expressions mathématiques ; les formules en données sont résolues en ordre topologique de dépendances (variables définies chez `Equilibrage`). Ses fonctions et sa syntaxe sont reproduites dans `validate_enchantment_formulas.py` (`Equilibrage`) : toute évolution de l'évaluateur se fait avec le validateur.
- `CraftingSettings.cs` : réglages UMM (multiplicateurs, limites, drapeaux), sérialisation XML/JSON, mise à l'échelle de l'interface.
- `DialogActions.cs` : injection de dialogue et déclencheurs PNJ (Wilcer Garms au camp et à Drezen, Conteur — le PNJ de la tour des mages en acte 4) ; accès aussi par le menu UMM.
- **Accès par le Conteur** (établi le 5 décembre 2026 par l'historique Git) : l'option de l'atelier est injectée dans trois listes de réponses du Conteur (hub principal, hub de l'acte 4, introduction du DLC5) depuis le 28/04/2026 ; inclus dans 1.8.0, donc dans 1.9.5. Dans 1.9.5, elle y est insérée sans condition. `dff3624` (01/06/2026, postérieur au tag, non publié) l'assujettit aux conditions d'affichage de la réponse « supplies » du Conteur et la retire du hub de l'acte 4 quand cette réponse est absente. BUG-011 (option absente en acte 4, signalé le 04/05/2026, réponse de l'auteur « prévu pour une version suivante ») précède la publication de 1.8.0. Test de fumée en acte 1 (A10, 5 décembre 2026) : passé par l'utilisateur, non validé ; le hub de l'acte 4 n'a pas été testé, et ce qui a été observé en acte 1 reste à préciser.
- `InventoryHandler.cs` : coffre virtuel synchronisé avec le Loot UI du jeu.

## Réglages du joueur

Référence unique des réglages : `Atelier-interface` renvoie ici. Libellés et valeurs par défaut se lisent dans `CraftingSettings.cs`, `Main.cs` (panneau UMM) et `DrawSettingsGUI` (`CraftingUI.cs`).

- Réglages du joueur, en deux endroits. UMM (`Main.cs`, « Workshop Configuration ») : ouverture des deux fenêtres et de leurs raccourcis, taille de la fenêtre, curseur d'échelle. En jeu : le bouton « Cheats » de la barre de la fenêtre ouvre `DrawSettingsGUI` (« Workshop Settings ») ; au premier clic, un avertissement demande confirmation, et le bouton devient « Workshop » pour revenir. Dans l'ordre : Cost Multiplier (curseur 0 à 5, ×1 par défaut), Instant Crafting (désactivé ; l'activer termine aussitôt les projets en cours), restrictions TTRPG potions, rouleaux, baguettes (activées), Enforce Bonus Limits (activé ; désactivé, il masque et force off les quatre réglages suivants) — prérequis +1 (activé), Slot Penalty x1.5 (activé), Epic Multiplier (activé ; curseur 1 à 10, ×10 par défaut), Max Enhancement (+5, de 1 à 20), Max Total (+10, de 1 à 50) —, Source display (TTRPG, Owlcat, Owlcat+, Mod, Show all ; TTRPG par défaut), Diagnostic Tools (Force Synchronization). Valeurs par défaut : celles de `CraftingSettings.cs`. `ItemsPerPage` n'a pas de commande.
- Valeurs de mise à l'échelle, reprises telles quelles d'`Atelier-interface` : curseur UMM « Scale Modifier » (`ScaleModifier`) à 1,00x par défaut, de 0,50x à 2,00x ; taille de la fenêtre (`WindowWidth` et `WindowHeight`) à 72 % × 85 % de l'écran par défaut, en pixels au-delà de 100. Le mécanisme d'interface reste décrit chez `Atelier-interface`.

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

- `tests/RunPreflightChecks.ps1` : en cinq étapes — compile en Release, valide la syntaxe JSON de `CustomEnchants.json`, puis de `Localization.json`, exécute `validate_enchantment_formulas.py` (outil d'`Equilibrage`, étendu le 05/12/2026 aux formules de coût et d'or), puis son test de régression `tests/test_validate_enchantment_formulas.py`. Il s'arrête en code de sortie non nul si la compilation ou une validation échoue.
- `tests/ExtractCraftingLogSignals.ps1` : compte les signaux d'erreur du mod dans le `Player.log` et affiche les 30 dernières lignes à risque. Au lancement testé le 5 décembre 2026, tous les compteurs étaient à 0.

## Sauvegardes et installation

Faits établis le 5 décembre 2026 par lecture du code, sans test en jeu ; transmis à `Retours-Utilisateurs` pour la FAQ et le README.

- **Ce que livre le build** : `CraftingSystem.dll` et les fichiers de `ModConfig/` seulement (`ModFiles` dans `CraftingSystem.csproj`) ; toutes les références sont les DLL du jeu et `Krafs.Publicizer` ne sert qu'à compiler. Le SDK .NET 10 et la cible .NET Framework 4.8 servent à compiler : le joueur n'a rien à installer hors UMM. Le « .NET Desktop Runtime 8.0 » est un prérequis de ModFinder (README de ModFinder), pas du mod.
- **Installation en cours de partie** : tout se joue au démarrage du jeu (`BlueprintsCache_Init_Patch`, `Main.cs`), indépendamment de la sauvegarde. L'état de l'atelier (`UnitPartWilcerWorkshop`, `CraftingCore.cs`) n'est créé qu'au premier dépôt ou au premier projet (`Ensure<>`, `InventoryHandler.cs` et `CraftingCore.cs`) : une sauvegarde faite avec le mod installé mais l'atelier jamais utilisé ne contient rien du mod. Possible sur une partie déjà avancée, à tout moment : confirmé par l'utilisateur le 5 décembre 2026.
- **Ce qui persiste en sauvegarde** : la partie `UnitPartWilcerWorkshop` du personnage principal (projets en cours, identifiants des objets déposés). Les objets déposés restent dans l'inventaire du joueur, masqués et sans poids : `SyncFromBox` les y replace à chaque sauvegarde (`OnPreSave`).
- **Retrait après usage** : deux sortes de références n'existent que quand le mod est chargé, et sans lui `BlueprintConverter.ReadJson` du jeu lève une exception de désérialisation sur la première rencontrée (chargement de la sauvegarde en échec a priori, non reproduit).
  - Les réponses de dialogue injectées (`DialogInjector`, `DialogActions.cs`, GUID dérivés par `Helpers.MergeGuid`) : le jeu enregistre chaque réponse choisie dans `Player.Dialog.SelectedAnswers` (`DialogController.SelectAnswer`). Le point de non-retour est donc la première réponse de l'atelier choisie, avant tout objet fabriqué.
  - Les objets fabriqués et enchantements dynamiques (GUID signés `c2af`, reconstruits par `BlueprintConverter_ReadJson_Patch`, `Main.cs`).
  Selon l'utilisateur (5 décembre 2026), le retrait est impossible dès qu'un dialogue du mod a été sélectionné ; aucune parade connue. Accès par raccourci sans passer par un dialogue : une partie d'atelier vide est alors créée ; son sort sans le mod n'est pas vérifié.
- **Objets équipés à l'atelier** : la fenêtre de dépôt est la fenêtre de butin native du jeu, dont le côté joueur montre l'inventaire et non les slots d'équipement (`LootVM` du jeu) ; `LootVM_Crafting_Patch` (`InventoryHandler.cs`) y ajoute seulement le coffre « Atelier ». L'utilisateur a retenu la documentation seule (décision du 05/12/2026, prise chez `Atelier-interface`).

## Spellstrike et baguettes fabriquées (BUG-001)

Établi le 5 décembre 2026 dans `WOTR-code/` et les blueprints du jeu (`WandOfFrigidTouch`, `WandWielder`, extraits dans `WOTR-code/blueprints-vanilla/`).

- **Chaîne du jeu** : un sort de contact crée un toucher « en attente » (`AbilityEffectStickyTouch.Apply` → `UnitPartTouch.Init`). La commande suivante passe par `UnitUseAbility.CreateCastCommand`, qui la remplace par une attaque à l'arme quand `UnitPartMagus.Spellstrike` est débloqué et que `UnitPartMagus.IsSpellFromMagusSpellList` accepte le toucher en attente. Cette fonction accepte un sort présent dans la liste du magus ou connu de son grimoire, ou, si le drapeau `UnitPartMagus.WandWielder` est actif, un `AbilityData` dont l'objet source est une baguette. Elle ne lit jamais `AbilityData.Spellbook`.
- **Baguette du jeu** : équipée en emplacement rapide, elle ajoute au porteur un fait `Ability` de son sort, avec elle pour objet source (`ItemEntity.OnDidEquipped`). Le toucher en attente est un fait neuf, sans objet source : à la décision de Spellstrike, seul compte le fait que le sort figure dans la liste du magus. Wand Wielder, arcane de magus (groupe `MagusArcana`, composant `AddMagusMechanicPart`), agit là où le sort de la baguette lui-même est évalué : rythme du combat de sorts (`MagusController`), distance d'approche et multiplicateur de critique (`AbilityData.IsMagusSpell`). Une baguette du jeu ne consomme aucun emplacement : `AbilityData.Spellbook` est nul, donc `SpendFromSpellbook` ne fait rien et `IsAvailableInSpellbook` répond toujours vrai.
- **Baguette fabriquée** (`GetOrBuildWand`) : même classe (`BlueprintItemEquipmentUsable`), type `Wand`, référence au blueprint du sort, mêmes champs de charges ; la baguette du jeu n'a aucun composant. S'écartent du modèle du jeu : prix, nom, préfabriqué de ceinture, niveau de lanceur et de sort choisis à la fabrication. Rien de tout cela n'est lu dans la chaîne du Spellstrike.
- **Conclusion (validée en jeu le 5 décembre 2026)** : la baguette fabriquée est par construction au niveau d'une baguette du jeu, et s'en comporte : avec un Eldritch Scion, le Spellstrike se déclenche par une attaque à l'arme portant le sort, aucun emplacement de sort n'est consommé, la baguette reste utilisable sans emplacement libre. C'est la correction définitive de BUG-001, non publiée : le postfix du signalant sur `AbilityData.Spellbook` est retiré de `src/Main.cs` ; il n'agissait pas sur la décision de Spellstrike et n'ajoutait que ses effets de bord, vus en jeu par l'utilisateur (emplacements consommés, baguette inutilisable sans emplacement libre ; baguette de Lumière, de niveau 0, épargnée). Le signalement d'origine (pas de Spellstrike sans postfix, en 1.9.5) n'est pas expliqué par le code.
- **À ne pas refaire** : attribuer un grimoire à un sort de baguette (`AbilityData.Spellbook`) le fait passer par les règles de dépense des sorts du jeu (`IsAvailableInSpellbook`, `SpendFromSpellbook`).

## Pièges

- `WOTR-code/` à la racine du dépôt est la référence C# décompilée du jeu : les recherches lancées à la racine l'ignorent (dossier ignoré par Git), il faut le viser explicitement. Propriétaire et procédure : `../Fabrique-Blueprints/documentation/decompiler-le-jeu.md`.
- PowerShell ne réagit pas à un exécutable qui échoue, même avec `$ErrorActionPreference = "Stop"` : tout nouveau script qui appelle `dotnet` ou `python` doit vérifier `$LASTEXITCODE` lui-même.
- Le mod ne peut pas être désinstallé proprement d'une sauvegarde (mécanisme ci-dessus) : tout ce qui persiste en sauvegarde (identifiants d'objets, GUID fabriqués) doit rester compatible.
- Les scanners, le moteur de blueprints et le codec GUID relèvent de `Fabrique-Blueprints` : passer par son `inbox.md`.
