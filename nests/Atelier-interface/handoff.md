# Handoff — session du 05/12/2026

- Session menée sur demande de l'utilisateur, sans commit. Aucune décision ouverte dans `choices.md`.
- BUG-005 (objet équipé absent de la fenêtre) : cause établie par lecture du code du mod et du jeu, non reproduit en jeu ; l'utilisateur a choisi la documentation seule, sans indication en jeu ni code — ne pas la rouvrir. Détail dans `documentation.md`, « De l'inventaire à la sélection ».
- Écrit à `Retours-Utilisateurs` (son `inbox.md`) : retour BUG-005, faits échelle et renommage, puis la décision. Répondu aussi dans cette conversation à sa demande de quatre faits (échelle, réglages, achats, renommage), sans double dans sa boîte.
- Écrit à `Mod-Moteur` (son `inbox.md`) : quatre chaînes brutes du panneau UMM (`Main.cs`, lignes 112, 117, 162, 207), sans travail demandé ; aucune réponse attendue.
- BUG-010 : testé par l'utilisateur, défaut non reproduit ; « Unarmed Agile » corrigé chez `Equilibrage` (réservé à l'amulette) et décrit par `Redaction`, sans changement dans `CraftingUI.cs`. Rien ne reste dans ce nid, `inbox.md` est vide.
- Seul code modifié : `src/TooltipPatches.cs`, sur ordre de l'utilisateur transmis par `Organisateur`. Le bloc « Magical Powers: » affiche une description non générée quand le jeu n'a aucun texte propre pour l'enchantement (règle `GameHasNoText`, copiée de `DescriptionManager`), mais jamais la note de développement du jeu (décision de l'utilisateur). Préflight au vert, mod déployé ; à observer en jeu.
- Non vérifié : d'autres écrans du mod peuvent encore montrer cette note, `DescriptionManager` la servant en dernier recours à tous ses appelants. La valeur `Manual` de `DescriptionSource` reste un nettoyage en réserve chez `Organisateur`.
- `Organisateur` a fait de la section « Réglages du joueur » de `../Mod-Moteur/documentation.md` la référence unique ; `documentation.md` y renvoie pour les réglages et les valeurs de mise à l'échelle.
- Reste à faire (`plan.md`) : observer en jeu l'infobulle d'« Unarmed Agile » ; une fois `FAQ.md` rédigé, vérifier que la consigne BUG-005 y figure, puis retirer la tâche d'`intent.md`.
- Pour reprendre : règles de méthode dans `intent.md` (lecture parcimonieuse, bugs par hypothèses) ; `WOTR-code/` pour vérifier un type du jeu.
