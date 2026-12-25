# Handoff — Sélecteur de cible D9

- L'onglet Sort propose Ennemis par défaut, Alliés et Tous. Le filtre précède la recherche et les pages par niveau. Les recherches Sort et Effet sont indépendantes.
- L’atelier lit `CanTargetEnemies` et `CanTargetAllies` en `bool?`. Dans le catalogue de sorts, la fiche affiche l’aide de Tir de soutien pour les sorts réservés aux alliés et la condition d’affinité négative lorsque Fabrique signale `EnemyRequiresNegativeAffinity`.
- Les méthodes UI et le préflight Release en dossier temporaire ont passé avec le contrat final. Les contrôles couvrent Lumière, un soin mixte et les indications limitées au catalogue. Vérification en jeu au plan.
