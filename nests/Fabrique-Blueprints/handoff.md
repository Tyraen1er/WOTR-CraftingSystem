# Handoff — Fabrique-Blueprints (état au 5 décembre 2026, reconstitué)

État reconstitué par `Organisateur` après l'arrêt de la conversation `tri-24bysh72` par l'utilisateur : l'agent n'avait rien consigné ici.

- Tâche en cours : BUG-003 (sceptres métamagiques : effet `Rod_c2af` sans nom ni icône posé sur le porteur, animations d'inventaire cassées), plan dans `plan.md`. Aucun fichier de `src/` ni de `ModConfig/` n'a été modifié, aucun correctif écrit.
- Acquis : les six blueprints vanilla servant de modèles (objet, buff et capacité des sceptres Piercing et Intensified mineurs) sont extraits dans `WOTR-code/blueprints-vanilla/`, avec le script d'extraction ; les types du jeu sont dans `WOTR-code/`.
- Perdu : les raisonnements de l'agent. En deux tours, la conversation a lu environ 440 000 caractères : une quarantaine de types du jeu en entier, `CustomEnchantmentsBuilder.cs` cinq fois, `content/blueprint_dumps.txt` en entier, le journal du jeu, des journaux Steam et des pages web, sans hypothèse de travail formulée.
- Cause de l'arrêt : une dérive de méthode, pas de périmètre — décompilateur installé et jeu décompilé par ses propres moyens, lectures massives, aucune trace tenue. Les règles correspondantes sont ajoutées à `intent.md` ; la décompilation temporaire est supprimée.
- Point de reprise : une hypothèse sur ce qui, dans ces blueprints, porte le nom, l'icône et la description de l'effet, comparée à ce que `BuildComplexMetamagicRod` réaffecte au clonage (`src/CustomEnchantmentsBuilder.cs` à partir de la ligne 1464) — en lectures ciblées.
