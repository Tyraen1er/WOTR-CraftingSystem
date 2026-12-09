## Open decisions

### E7 — Faut-il lancer la correction des deux défauts de la campagne de la 1.9.8 avant le tag ?

Faits (9 décembre 2026, campagne jouée par l'utilisateur, journal lu par `Organisateur`) : neuf tests sur onze réussis. Deux défauts bloquent le tag : cinq exceptions dans l'onglet des enchantements personnalisés (`CraftingUI.DrawCustomEnchantmentGUI_Content`), sans rien de visible à l'écran ; et le prix des enchantements personnalisés, fixe au lieu de suivre le niveau d'altération de l'objet. Messages d'action déposés chez `Atelier-interface` et `Equilibrage`, inscriptions proposées à `Retours-Utilisateurs` (BUG-028 et BUG-029).

- Option a : réveiller dans l'ordre `Atelier-interface` (exceptions), puis `Equilibrage` (prix) ; l'utilisateur rejoue les tests Y8 et Y11 ; puis `Distribution` tague. Recommandé.
- Option b : ne corriger que les prix, les exceptions n'ayant rien cassé de visible ; le tag suit après un nouveau test Y8.
- Option c : tagger malgré tout et corriger dans une 1.9.9.

## Projects on hold