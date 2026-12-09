2026-12-09 — Equilibrage

Compte rendu : prix des enchantements personnalisés. Neuf modèles passent du prix fixe au facteur par point ; 004 et 011 restent à traiter. Préflight PASS, aucun commit.

- **Fait** — `ModConfig/CustomEnchants_Enchantments.json`, 9 lignes remplacées, rien d'autre : `GoldOverrideFormula` retiré, `PriceFactor` posé. 2000 pour 002, 109, 110, 111, 113 ; 1000 pour 003, 005, 010, 012. Sur un objet vierge le prix ne change pas ; ailleurs il suit le niveau : « Attack and Damage Stat » fait 8 000 po sur une arme nue, 16 000 sur une +1.
- **Préflight** — PASS, 0 avertissement, 0 erreur ; validateur (4 fichiers, 41 modèles, 31 formules) et test de non-régression verts ; mod déployé.
- **Non couvert, 004** — le facteur dépend de la valeur (tous jets 1000, un seul 333) et le scanner ignore les surcharges d'une valeur virtuelle (`EnchantmentScanner.cs`, lignes 509-523). Correction demandée à `Fabrique-Blueprints` par inbox ; j'applique la donnée ensuite. Prix fixe conservé d'ici là.
- **Non couvert, 011** — ses points valent `Value / 5`, arrondis à l'entier : le facteur 2 500 rendrait gratuits +1 et +2 et fausserait tous les autres prix. Aucune solution neutre en données ; choix inscrit chez moi (D10) : garder le prix fixe, ou points = `Value` et facteur 100 comme les natifs (`Perception5` vaut +5 points), ce qui alourdit d'un facteur 5 son poids dans la limite des 10 points et le seuil épique.
- **Équilibrage** — sur un objet déjà enchanté, le prix croît en différence de carrés, en plus du +50 % des objets merveilleux : +2 de caractéristique sur un objet portant déjà 2 points passe de 6 000 à 18 000 po. C'est le comportement des enchantements natifs.
- **À réessayer en jeu, multiplicateur de coût à 1** — « Attack and Damage Stat » et « Additional Force Damage » sur une arme nue puis une +1 ; +2 de caractéristique sur un objet vierge puis sur un objet enchanté ; une montée de rang (+1d6 vers +2d6), où seul l'écart doit être facturé.
