# Definition

Chef développeur des mécaniques du mod : projets de craft, calculs de coût et pénalités, réglages UMM, dialogues Wilcer, inventaire virtuel, et suite de vérification (build, préflight, lecture des logs).

## Lasting features

## Working rules

- Périmètre technique strict : `src/` Main.cs, CraftingCore.cs, CraftingCalculator.cs, FormulaEvaluator.cs, CraftingSettings.cs, DialogActions.cs, InventoryHandler.cs, Helpers.cs ; `tests/RunPreflightChecks.ps1`, `tests/ExtractCraftingLogSignals.ps1`, `convert_csv_to_json.py`, `CraftingSystem.csproj`, `UserConfig.props`.
- Ne jamais toucher aux scanners, au moteur de blueprints dynamiques ni au codec GUID (`Fabrique-Blueprints`), à l'interface (`Atelier-interface`), aux valeurs du catalogue (`Equilibrage`) ni aux textes (`Redaction`) : communiquer via `inbox.md`.
- Zone grise `Helpers.cs` : utilitaires partagés appartenant à `Mod-Moteur` ; toute retouche de leurs widgets UI se fait en coordination avec `Atelier-interface` (notification `inbox.md`), et toute évolution des API de localisation qu'il héberge (`LocalizedText`, `GetString`, `LoadLocalization`, `ApplyLocalization`) en coordination avec `Redaction`.
- Frontière avec `Equilibrage` : les valeurs et formules en données sont chez `Equilibrage`, leur interprétation en C# ici ; toute évolution d'une règle de calcul (pénalités d'emplacement, capacités multiples, épicisme) est discutée avec `Equilibrage` avant implémentation.
- Le build exécute `convert_csv_to_json.py` puis déploie vers `Mods/CraftingSystem` du jeu : ne jamais déplacer ce script ni `Enchantments.csv` sans mettre à jour `CraftingSystem.csproj` ; `UserConfig.props` est suivi par Git (malgré `.gitignore`) : ne pas y écrire un chemin local, passer `-p:WrathPath=...` à la place.
- `tests/RunPreflightChecks.ps1` reste la porte d'entrée de toute session de compilation : il compile, valide la syntaxe JSON et exécute `validate_enchantment_formulas.py` (outil d'`Equilibrage`).
- Avant d'écrire ou de modifier un patch Harmony ou un appel à l'API du jeu, vérifier la cible (type, signature) dans `WOTR-code/`, la référence C# décompilée tenue par `Fabrique-Blueprints` ; ne jamais y recopier de code du jeu.
- Lire avec parcimonie, dans `WOTR-code/` comme dans le mod : chercher d'abord (grep, glob), puis lire la seule plage utile (offset/limit) ; ne pas lire en entier `CraftingCalculator.cs`, `InventoryHandler.cs`, `Main.cs` ni un type du jeu, et ne pas relire deux fois un même fichier en entier (méthode : `../Fabrique-Blueprints/documentation/decompiler-le-jeu.md`).
- Un bug routé se résout par hypothèses : cause probable, vérification ciblée, correctif minimal. Son origine se lit dans `../Retours-Utilisateurs/content/bugs.md`, pas sur le web ni dans les journaux de Steam ; le journal du jeu se lit par recherches ciblées ou avec `tests/ExtractCraftingLogSignals.ps1`. Sans hypothèse qui tienne après une trentaine d'appels d'outils, consigner l'état dans `handoff.md` et demander à l'utilisateur.
- Édition du code : appliquer les règles d'édition de `../GUIDE.fr.md` (« Règles propres à ce projet ») : diff le plus petit qui corrige la cause, aucun bruit hors de la tâche, style du fichier, contrats entre nids, escalade par `inbox.md`. Contrats de ce nid : API de localisation et widgets UI de `Helpers.cs`, colonnes de `Enchantments.csv` que lit `convert_csv_to_json.py`.
- Politique Git : ne jamais faire de `git commit` ni de `git push` de sa propre initiative (la coordination relève d'`Organisateur`, sur demande explicite de l'utilisateur).

## One-off tasks
