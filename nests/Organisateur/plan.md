## Tests en jeu automatisés

Reprendre la [mise en service du nid Test](../Test/plan.md) sur le PC équipé de Basalt et Mistral 5 Nano, puis appliquer les résultats à la campagne des carquois.

## Carquois

### Vérifications en jeu

1. Vérifier les carquois en jeu dans une sauvegarde de test. Le build avec recharge intégrale a passé le préflight et est installé dans le jeu.
   - Parcourir les niveaux dans l'onglet Sort et contrôler le défilement, la recherche et la disposition à largeur réduite. Changer « Source display » et vérifier le catalogue Effet, la conservation de tous les sorts et l'accès à la fiche d'un carquois déjà acquis.
   - Afficher *Disrupt Undead* dans le panneau de recette et contrôler la lisibilité des termes de l'encyclopédie et le retour à la ligne.
   - Vérifier les filtres Ennemis, Alliés et Tous. Utiliser *Lumière* sur un autre membre du groupe via Tir de soutien et vérifier la présence de *Soins légers* sous Ennemis pour une cible d'affinité négative.
   - Fabriquer un carquois de 50 places et confirmer qu'il est livré avec 50 charges. Vérifier le devis avec et sans recharge.
   - Fabriquer deux carquois de la même recette, dont un seul rechargeable. Les vider, les rééquiper et sauvegarder puis recharger. Vérifier qu'au repos seul le rechargeable retrouve son plein. Acheter un lot partiel et vérifier que le service cible le même exemplaire. Essayer aussi le devis d'un ancien carquois à recharge partielle et le crédit de son acquisition.
   - Tirer avec `Manyshot` et une seule charge, vérifier le feu, le fer froid et un sort à la touche. Vérifier aussi un raté ordinaire et une flèche déviée.
   - Déclencher *Soins légers* sur un mort-vivant et utiliser un tir de soutien sur un allié. Vérifier l'absence de dégâts d'arme sur l'allié et le débit d'une charge. Essayer *Rappel à la vie* ou *Souffle de vie* sur un allié mort, une zone ancrée à une unité et un sort dont le niveau de lanceur fixe est visible dans le résultat.
   - Cocher les fonctionnalités dans `intent.md` après vérification.
2. Faire relire les nouveaux textes russe et chinois simplifié.

## Suivi des releases

Le statut de publication sur Nexus reste à confirmer. Les archives sont en ligne sur GitHub pour la [1.9.9](https://github.com/Tyraen1er/WOTR-CraftingSystem/releases/tag/1.9.9) et la [1.9.8](https://github.com/Tyraen1er/WOTR-CraftingSystem/releases/tag/1.9.8). Le ZIP 1.9.9 publié a la même empreinte que l'archive validée dans la [campagne de régression](../../tests/RegressionCampaign_1.9.9.md).

1. Relever les résultats de la [troisième passe de la campagne 1.9.8](../../tests/RegressionCampaign_1.9.5_to_unreleased.md#campagne-de-la-198--filtre-de-source-et--additional-force-damage--9-décembre-2026), de Y13 à Y15. Le jeu est équipé du build D9 pour les essais.
2. Ce que la campagne n'a pas prouvé en jeu : les valeurs par défaut des sélecteurs, la fabrication et le fonctionnement d'un enchantement de sorts (défaut ancien par lecture de code, depuis le 30 mai 2026) ; le masquage d'une valeur d'énumération par sa source (aucune donnée ne l'utilise) ; un modèle sélectionné avant un changement de filtre garde son panneau tant qu'on ne quitte pas l'onglet ; le coût du 113 (`DiceCount + 1` points et 2 000 po × (DiceCount + 1)², défini par `Equilibrage` sur délégation) est une estimation non mesurée en jeu ; les traductions russe et chinoise des nouveaux textes attendent la relecture des contributeurs.
3. Release 1.9.7 publiée sur GitHub (vérifié le 9 décembre 2026 ; Nexus non vérifié) ; réponse à l'issue GitHub #8 : faite ou non, à demander.
4. Décision de l'utilisateur à demander : les issues GitHub ne sont pas une source de `Retours-Utilisateurs` ; #1 (filtre de recherche, réouverte, 45 commentaires), #5 (suggestions) et #6 (sorts d'invocation inopérants en 1.9.3, fermée par son signalant) ne sont pas au registre.
5. En attente, facultatif : `ModConfig/CustomEnchants.json`, fichier legacy non lu et non déployé que le validateur examine encore (à retirer du validateur et du dépôt, ou à marquer obsolète) ; une valeur d'énumération surchargeant sa source, pour essayer en jeu le masquage des valeurs ; le repli « Custom » de `EnchantmentScanner.cs` et la valeur « Mod » attendue par `CustomEnchantmentsBuilder.cs` ne partagent pas le même vocabulaire ; la règle « liste de types d'arme vide = toutes les armes » face à `MaskOfEllegancyFeature` (`Fabrique-Blueprints`, `Mod-Moteur`) ; `Repository.json` absent du dépôt alors qu'`Info.json` le désigne pour les mises à jour UMM ; BUG-024 (D2 de `Fabrique-Blueprints`) ; n'écrire qu'une fois par membre les erreurs de réflexion ; étendre cette journalisation aux autres fichiers de `Mod-Moteur` ; rendre explicite ce que compte le script de journal ; icône de repli vers le modèle du jeu quand un sort n'a pas d'icône ; repli « référence vide » sur `m_EquipmentEntity` des objets fabriqués ; option « masquer le détail des modifications dans l'infobulle », demandée par un seul joueur.
