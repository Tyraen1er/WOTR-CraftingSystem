# Plan

1. BUG-003 — sceptres métamagiques : effet `Rod_c2af` sans nom ni icône posé sur le porteur, animations d'inventaire cassées (détail et liens : `../Retours-Utilisateurs/content/bugs.md`, BUG-003). État de l'enquête et point de reprise : `handoff.md`.
   - Formuler une hypothèse : dans les six blueprints vanilla extraits (`WOTR-code/blueprints-vanilla/`), relever ce qui porte le nom, l'icône et la description de l'effet ; comparer à ce que `BuildComplexMetamagicRod` réaffecte au clonage (`src/CustomEnchantmentsBuilder.cs` à partir de la ligne 1464) — par grep et plages de lignes, sans lire le fichier en entier.
   - Vérifier l'hypothèse par un moyen ciblé (au besoin un type du jeu dans `WOTR-code/`) ; si elle ne tient pas, consigner l'état dans `handoff.md` et demander à l'utilisateur.
   - Corriger la cause dans le builder, sans toucher au format de GUID `c2af`.
   - Build (`tests/RunPreflightChecks.ps1`), puis validation en jeu sur 1.9.5 ou plus (effet visible, animations d'inventaire) : test à faire par l'utilisateur.
   - Répondre à `Retours-Utilisateurs` dans son `inbox.md`, puis supprimer le message traité de `inbox.md`.
