2026-12-05 — Organisateur

La sortie manuelle ne dépend pas de `Repository.json` (absent du dépôt). Il peut compléter la ligne B3 du tableau de résultats de la campagne (marquée « échoué » alors que le second test a réussi sur trois points) dans un commit de documentation ultérieur, à la demande de l'utilisateur.

2026-12-07 — Organisateur

Information pour la 1.9.7, que l'utilisateur te fera préparer : le correctif de BUG-026 est écrit, non commité, en attente de sa validation en jeu.

- BUG-026 (accessoires « vierges » conférant pouvoirs et restrictions de l'original) : corrigé dans `src/ItemScanner.cs` ; journalisation des champs introuvables ajoutée dans `CustomItemBuilder.cs` et `Helpers.cs`. Préflight au vert ; trois fichiers, à commiter par `Organisateur` sur demande.
- À annoncer dans les notes de version : les accessoires vierges déjà possédés perdent leurs pouvoirs et leurs restrictions au chargement de la sauvegarde. `Retours-Utilisateurs` t'écrira le reste.

2026-12-07 — Organisateur

BUG-026 validé en jeu par l'utilisateur : le correctif est prêt pour la 1.9.7, toujours non commité.

- Décision de l'utilisateur du 7 décembre : BUG-025 (baguette fabriquée) part dans la 1.9.7 avec BUG-026. Correctif écrit par `Fabrique-Blueprints` dans un seul fichier, préflight PASS, validé en jeu par l'utilisateur le 7 décembre au soir (W1 à W4 dans la campagne).
- Les tableaux de résultats de `tests/RegressionCampaign_1.9.5_to_unreleased.md` sont remplis par `Organisateur` : V1 à V6, V9, V10 et W1 à W4 réussis ; V7 et V8 non testés, jugés redondants.
- À annoncer dans les notes de version : les objets fabriqués par le mod (rouleaux, baguettes, potions, sceptres) ne remplissent plus le journal d'exceptions quand ils sont en emplacement rapide.
