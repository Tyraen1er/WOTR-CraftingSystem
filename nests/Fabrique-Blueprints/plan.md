# Plan

1. BUG-025 — objets fabriqués en emplacement rapide : correctif écrit dans `src/CustomEnchantmentsBuilder.cs`, prévol valide, `Organisateur` prévenu ; cause et principe dans `documentation.md`.
   - Validation en jeu par l'utilisateur, sur le build déployé : une baguette, un rouleau et une potion du mod en emplacement rapide, inventaire ouvert — aucune ligne `get_BeltItemPrefab` dans le journal, icônes correctes ; un sceptre fabriqué — plus d'erreur `m_Charges` ; la première baguette de la session — plus d'échec de copie du modèle.
