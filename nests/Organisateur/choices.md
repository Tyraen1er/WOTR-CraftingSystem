## Open decisions

### E10 — Faut-il corriger les deux défauts de la seconde passe avant le tag de la 1.9.8 ?

Faits (9 décembre 2026, seconde passe jouée par l'utilisateur, journal lu par `Organisateur`) : les prix et le bouton « Back » sont conformes. Le journal révèle deux défauts de plus, tous deux dans l'initialisation par défaut d'un panneau. BUG-030 : la valeur par défaut « Strength » de trois sélecteurs, qui sert aussi à fabriquer l'enchantement posé. BUG-031 : 355 erreurs de formule et un échec de fabrication à l'ouverture du panneau de l'enchantement de sorts. Message d'action déposé chez `Atelier-interface`, inscriptions proposées à `Retours-Utilisateurs`.

- Option a : réveiller maintenant `Atelier-interface` pour les deux ; puis troisième passe en jeu (Y13, Y14) et lecture du journal ; puis `Distribution` tague. Recommandé : BUG-030 laisse poser un bonus sur Strength à la place d'un jet de sauvegarde ou d'une compétence.
- Option b : corriger BUG-030 seul avant le tag, et enquêter sur BUG-031 après.
- Option c : tagger malgré tout.

## Projects on hold