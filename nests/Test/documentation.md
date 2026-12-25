# Test en jeu dans WOTR

Le parcours de Kotor2 sert de référence pour la séparation entre client Basalt, pilote de fenêtre, scénario et preuves. Dans WOTR, le pilote observe la zone cliente de `Wrath.exe`, l'interface et les nouveaux signaux de `Player.log`. Les critères en jeu viennent de la [campagne 1.9.9](../../tests/RegressionCampaign_1.9.9.md). Le [manuel de jeu](documentation/manuel-jeu.md) est envoyé à Mistral à chaque étape.

## Reprise sur le second PC

Inclure `nests/Test/`, `.trieste-nests/nodes/Test.json`, les mises à jour d'Organisateur et `tests/RegressionCampaign_1.9.9.md` dans le transfert Git. Préparer les sauvegardes de référence sur la machine de test ou les transférer séparément.

1. Récupérer le dépôt et démarrer un profil Windows de test avec WOTR, Unity Mod Manager, le build CraftingSystem à vérifier et Python 3.10 ou plus récent. La session Windows doit être interactive et le jeu en mode fenêtré. Garder Steam Cloud ou la synchronisation GOG désactivés pour la session de test. Les réglages de certains mods peuvent être partagés par une même installation du jeu. Utiliser une installation de test pour les scénarios qui modifient ces réglages.
2. Démarrer Basalt avec le modèle Mistral 5 Nano et la vision. Le montage Kotor2 utilise `Mistral-5-Nano-Preview MXFP4`, `vision: "dynamic"`, un seul slot et une API sur `127.0.0.1:8080`. Reprendre le budget et le contexte adaptés au nouveau PC. Démarrer WOTR quelques minutes en parallèle pour vérifier que Basalt garde assez de mémoire. En cas de modèle absent ou d'images désactivées, contrôler `/health` et `/v1/models` depuis la même machine.
3. Vérifier les dépendances et la vision depuis la racine du dépôt. Remplacer le chemin de jeu dans cet exemple par le chemin local.

```powershell
$runner = 'nests/Test/content/run_tests.py'
$wotrExe = 'D:/SteamLibrary/steamapps/common/Pathfinder Second Adventure/Wrath.exe'
python -B $runner doctor --game-exe $wotrExe
python -B $runner probe
python -B $runner list
```

Le test `probe` demande au modèle de lire deux couleurs d'une image synthétique. Le harnais détecte seul l'ID Mistral 5 Nano quand Basalt n'en présente qu'un. Placer `--port 8081` ou `--model "ID exact"` avant la sous-commande si le serveur utilise un autre port ou présente plusieurs modèles. Une réponse lente peut nécessiter `--timeout 600` avant la sous-commande. Le Python du harnais ne dépend d'aucun paquet à installer.

## Sauvegardes et première exécution

Une référence `.zks` entre dans la campagne par un chemin explicitement choisi, hors du dossier de sauvegardes du profil de test. Avec le jeu fermé, `stage-save` en fait une copie locale sous un nouveau nom, dans le dossier `Saved Games` du profil courant. Le nom affiché par le jeu peut rester celui de la sauvegarde de référence. Dans ce cas, sélectionner la copie dans le profil de test et, si nécessaire, enregistrer une nouvelle sauvegarde de jeu avec un nom clair. [Emplacement des sauvegardes sous Windows](https://www.pcgamingwiki.com/wiki/Pathfinder:_Wrath_of_the_Righteous#Save_game_data_location)

```powershell
python -B $runner stage-save 'D:/WOTR-fixtures/Wilcer.zks' --isolated-session
```

Démarrer le jeu, charger la copie et rejoindre le point de départ du scénario. Avant le premier essai, contrôler dans `Player.log` que le mod s'est chargé et ouvrir l'atelier manuellement si les raccourcis locaux sont différents. L'option `--isolated-session` confirme que la fenêtre et la partie au premier plan sont celles du profil de test. Après la commande suivante, basculer dans le jeu pendant les 20 secondes de préparation.

```powershell
python -B $runner run smoke-atelier --game-exe $wotrExe --isolated-session
python -B $runner run d9-catalogue --game-exe $wotrExe --isolated-session
```

Les autres scénarios sont décrits par `list` et dans [scenarios.json](content/scenarios.json). Leur état de départ doit être préparé séparément. Garder pour chaque cas le nom visible de la sauvegarde, la langue du jeu, le build et les dépendances de mod. Pour une campagne, recharger la copie de départ entre les cas qui changent l'inventaire ou les réglages. Pour interrompre, reprendre le premier plan dans un autre programme et utiliser Ctrl+C dans le terminal. Le pilote recontrôle la fenêtre avant d'injecter une commande.

## Résultats et transmissions

- Un dossier par exécution dans `%TEMP%/WOTR-Test`, avec `result.json`, `events.jsonl` et des captures par étape. `--output` permet de choisir un autre dossier hors dépôt.
- `PASS` (code 0) et `FAIL` (code 1) exigent deux lectures concordantes de la preuve par Mistral. Les deux lectures utilisent le même modèle. `BLOQUÉ` (code 2) couvre entre autres les prérequis, erreurs du serveur, preuves insuffisantes et divergences. Les faits visuels restent à relire avant validation d'une campagne. Dans certains cas, le journal de combat visible dans le jeu fournit un meilleur détail que `Player.log`.
- Pour transmettre un défaut, indiquer le scénario, la version et l'empreinte de DLL de `result.json`, le critère, la valeur attendue, l'observation et la capture correspondante. Consigner le verdict de synthèse dans la campagne ou le communiquer au nid demandeur selon le protocole du dépôt.
- Tester le harnais sans jeu ni Basalt réel avec `python -B -m unittest discover -s nests/Test/content -p test_harness.py -v`. L'API est simulée sur la boucle locale, le scénario utilise une fenêtre factice et un test Windows vérifie le chemin de capture sur un bitmap synthétique.

## Périmètre des tests

La suite existante de Mod-Moteur couvre les devis et les commandes de carquois hors jeu. L'automatisation vision commence par le chargement de l'atelier, les filtres de ciblage, la fabrication pleine, la recharge, le tir de soutien et le feu sous Manyshot. Les cas qui nécessitent un état de sauvegarde précis ou des preuves peu visibles se préparent et se calibrent séparément selon la campagne.
