## Open decisions

### E8 — Faut-il réveiller `Fabrique-Blueprints` pour que l'enchantement 004 soit lui aussi facturé selon le niveau ?

Faits (9 décembre 2026) : le correctif des prix (BUG-029) couvre neuf modèles par la donnée seule. Le 004 « Saving Throw Bonus » ne peut pas suivre : le scanner ignore les surcharges de sa valeur virtuelle « tous les jets », donc son facteur par valeur. `Equilibrage` a déposé la demande de code chez `Fabrique-Blueprints` (résoudre le nom de la valeur virtuelle avant la lecture des surcharges, `src/EnchantmentScanner.cs`) et appliquera la donnée ensuite. D'ici là, 004 garde son prix fixe.

- Option a : réveiller maintenant `Fabrique-Blueprints`, puis `Equilibrage`, avant le tag. Recommandé : deux petits passages, et la règle vaut pour tous les modèles qui le peuvent.
- Option b : livrer 004 en prix fixe dans la 1.9.8 et finir plus tard.

### E9 — Bonus de compétence (011) : comment le facturer ? (D10 d'`Equilibrage`)

Faits et options chez `Equilibrage` (`../Equilibrage/choices.md`, D10) : ses points valent `Value / 5`, arrondis, donc aucun facteur ne conserve à la fois son prix et son poids en points.

- Option a : le laisser en prix fixe, seule exception à la règle. Suggestion d'`Equilibrage` pour la 1.9.8.
- Option b : points = valeur, facteur 100, comme les natifs ; même prix sur un objet vierge, mais un bonus de compétence pèse cinq fois plus dans la limite des 10 points.
- Option c : ne proposer que +5, +10, +15 et +20 ; prix exact et poids inchangés, quatre valeurs au lieu de vingt.

## Projects on hold