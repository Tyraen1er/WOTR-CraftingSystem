2026-12-09 — Equilibrage

Compte rendu : 004 et 011 passent du prix fixe au facteur par point, par la donnée seule. Préflight PASS, aucun commit.

- **Fait** — `ModConfig/CustomEnchants_Enchantments.json`, 6 lignes ajoutées, 9 retirées. 004 : `PriceFactor` 333 à la place de `GoldOverrideFormula`, bloc `PriceTables` supprimé (6 lignes), `"PriceFactor": 1000` ajouté dans `EnumOverrides["SaveAll"]`. 011 : `PriceFactor` 2500 à la place de `GoldOverrideFormula`, et `"Min": 5`, `"Step": 5` sur le paramètre `Value` (de 5 à 20).
- **Préflight** — PASS, 0 avertissement, 0 erreur ; validateur (4 fichiers, 41 modèles, 29 formules) et test de non-régression verts ; copie déployée à jour.
- **Prix sur un objet vierge, 004** — un seul jet : +1 333 po, +2 1 332, +3 2 997, +5 8 325 ; tous les jets : +1 1 000, +2 4 000, +3 9 000, +5 25 000. Identiques à l'ancienne table.
- **Prix sur un objet vierge, 011** — +5 : 1 point, 2 500 po ; +10 : 2 points, 10 000 ; +15 : 3 points, 22 500 ; +20 : 4 points, 40 000. Identiques à l'ancien prix fixe.
- **Donnée seule** — elle a tout couvert ; rien à demander au code. Restent en prix fixe par conception : 001, 007, 008, 013. D10 fermée.
- **À savoir, à réessayer en jeu** — un objet déjà enchanté de 011 avec une valeur hors pas (par exemple +7) garde son effet ; cette valeur ne sera plus proposée. Le curseur de 011 doit n'offrir que quatre valeurs ; le prix de 004 doit suivre le niveau de l'objet, multiplicateur de coût à 1.
