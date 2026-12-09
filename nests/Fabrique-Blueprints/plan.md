# Plan

1. Prix de l'enchantement 004 par les surcharges : correctif livré dans `src/EnchantmentScanner.cs` (valeurs virtuelles d'énumération), prévol PASS. Reste, chez `Equilibrage` : la donnée (004 sans formule ni table, facteur 333, `PriceFactor` 1000 dans `EnumOverrides["SaveAll"]`) ; puis vérification en jeu — sur un objet d'épaules, « All Saves » doit valoir trois fois un jet seul en or et suivre le niveau de l'objet.
2. Enchantement 113 « Additional Force Damage » : composant, données et textes en place, prévol PASS ; test en jeu par l'utilisateur (dés de Force sur l'arme, mêlée et distance, journal de combat).
3. Enchantement 111 : vérification en jeu du filtre de source quand `Atelier-interface` l'aura ajouté à l'onglet des personnalisés.
