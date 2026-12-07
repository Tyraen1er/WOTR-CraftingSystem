# Handoff — Mod-Moteur

Sessions des 5 et 7 décembre 2026.

- BUG-001 clos : postfix `AbilityData.Spellbook` retiré, validé en jeu par l'utilisateur ; correction non publiée, `Retours-Utilisateurs` prévenu.
- BUG-025 (icône d'une baguette fabriquée) : avis rendu dans la conversation ; faits dans `documentation.md`, « Sauvegardes et installation » ; attend le test de l'utilisateur.
- BUG-026 : journalisation des membres introuvables faite dans `src/Helpers.cs` (erreur `[CUSTOM_ENCHANTS]`) ; deux fausses alertes retirées après relecture (`ComponentsArray`, `m_Dialog`). Préflight PASS, déployé, non commité.
- En attente de l'utilisateur sur BUG-026 : `Shared` attendu ou facultatif, dédoublonnage des erreurs, extension aux autres fichiers.
- Accès par le Conteur (BUG-011) : test A10 non validé, détail à faire préciser.
- Restent : BUG-002, BUG-006. Aucune décision ouverte.
- Boîte de réception vide.
- Savoir durable dans `documentation.md` : réglages du joueur, préflight en cinq étapes, Spellstrike, réflexion surveillée.
- Aucun commit ; l'annonce Nexus de BUG-001 reste la main de l'utilisateur.
