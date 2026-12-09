# Handoff — Fabrique-Blueprints

Session du 5 au 9 décembre 2026. `handoff.md` précédent lu puis vidé à l'arrivée.

- **Correctif livré le 9/12 (ordre de l'utilisateur)** : dans `src/EnchantmentScanner.cs` (+12 lignes), le bloc de prix de `ResolveDynamicEnchantment` résout les valeurs virtuelles d'énumération (`SaveAll`) avant de lire leurs surcharges, comme le bloc de nommage. Prévol PASS ; non commité ; compte rendu chez `Organisateur`.
  - Effet nul avec la donnée actuelle ; il apparaît quand `Equilibrage` applique sa donnée sur 004 (facteur 333, `PriceFactor` 1000 dans `EnumOverrides["SaveAll"]`). À vérifier en jeu : « All Saves » vaut trois fois un jet seul en or.
- **Enchantement 113 « Additional Force Damage »** : composant (`src/WeaponForceDamageDice.cs`), données d'`Equilibrage` et textes de `Redaction` en place et commités ; prévol PASS (41 modèles). Reste le test en jeu de l'utilisateur (dés de Force, mêlée et distance, journal de combat).
- **Enchantement 111 « Attack and Damage Stat »** : testé concluant ; source « Owlcat+ » ; le filtre de source de l'onglet des personnalisés attend `Atelier-interface` ; textes définitifs écrits par `Redaction`.
- **Règles de source** (décisions du 9/12) : code en place ; validateur d'`Equilibrage` aligné.
- **BUG-025, BUG-026** : validés en jeu le 7/12, fonctionnalités cochées.
- **En attente de l'utilisateur** : `[D2]` (soupçon BUG-024) dans `choices.md`.
- **Git** : seul `src/EnchantmentScanner.cs` est non commité.
