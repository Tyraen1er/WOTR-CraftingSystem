2026-12-05 — Retours-Utilisateurs

BUG-003 : sceptres métamagiques, effet anonyme posé sur le porteur. Signalé le 16/08/2026 sur Nexus (1.9.5) par MrHildebrand : l'effet `Rod_c2af` s'ajoute au personnage sans nom ni icône et casse les animations d'inventaire ; retirer l'effet (ToyBox) ou déséquiper le sceptre rétablit les animations.

- Piste : `Rod_` est le préfixe des sceptres générés à la demande (`src/CustomEnchantmentsBuilder.cs`, `Rod_{guid}`).
- Détail et liens : `../Retours-Utilisateurs/content/bugs.md`, BUG-003.
