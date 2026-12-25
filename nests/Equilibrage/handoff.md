# Handoff — Equilibrage, 19/12/2026

- D9 : `QuiverPricing.json` charge `RestRefillMultiplier = 8` avec les mêmes tarifs, profils et paramètres fixes. Les 35 plafonds `MaxRestQuota` ont été retirés. `documentation.md` décrit le droit au plein, son extension, le crédit historique et les exemples. Mod-Moteur et Fabrique utilisent le contrat sans plafond par recette.
- Vérifications : compilation Release `/t:Compile` en dossier temporaire, lecture C# du nouveau barème et de la clé historique de secours, 387 400 comparaisons de prix et 303 875 cas de crédit calculés. Le validateur et son test de non-régression passent. Restent les essais en partie décrits dans `plan.md`.
- Les tests en jeu des enchantements restent listés dans `intent.md`.
