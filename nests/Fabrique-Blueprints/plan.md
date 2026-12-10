# Plan

1. Modèle 013 « Spellcasting » : correctif écrit dans `src/CustomEnchantmentsBuilder.cs` (paramètres sans champ cible ignorés ; composant d'équipement retiré faute de modèle de fait), prévol PASS, poussé par `Organisateur` ; `Distribution` prépare le tag 1.9.8. Reste : test en jeu par l'utilisateur (Y15 de la campagne) — fabriquer un 013 (ex. « Bless Weapon », 3/jour), équiper l'objet : le sort apparaît comme aptitude avec ces charges, ce niveau et ce DD ; aucune ligne `[CRITICAL]` ni « Missing » dans le journal. La publication attend ce test.
2. Prix de l'enchantement 004 : donnée d'`Equilibrage` (facteur 1000 dans `EnumOverrides["SaveAll"]`), puis vérification en jeu — « All Saves » vaut trois fois un jet seul en or.
3. Enchantement 113 « Additional Force Damage » : test en jeu par l'utilisateur (dés de Force sur l'arme, mêlée et distance, journal de combat).
4. Enchantement 111 : vérification en jeu du filtre de source quand `Atelier-interface` l'aura ajouté à l'onglet des personnalisés.
