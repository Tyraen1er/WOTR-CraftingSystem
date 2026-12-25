# Handoff — Fabrique-Blueprints

- **19 décembre, D9**. La Fabrique fournit le catalogue, les blueprints `904` à `909`, la livraison des sorts et la commande de soutien. Contrats et repères dans `documentation.md`.
- Le moteur garde le stock, la capacité actuelle et le droit à la recharge intégrale de l'exemplaire. Il reprend les anciens quotas payés. Les tarifs viennent d'Equilibrage. Le tir de soutien utilise le projectile sans dégâts d'arme fourni par Mod-Moteur et se trouve dans le groupe Aptitudes du jeu.
- Le Tir de soutien reprend l'autorisation de viser les morts et le `CanTarget` de la livraison native. Le moteur reçoit `allowDeadTarget`. Les sorts examinés à plusieurs projectiles, rebonds ou bénéficiaires partent chacun d'une seule cible choisie.
- Le catalogue transmet `QuiverRecipe.Source` pour les effets. Sources déclarées des douze effets natifs `TTRPG`, Force `Owlcat+`, Ralentissement `Mod`. Le codec et les identifiants de recette restent compatibles avec la capacité de création 1–50. Le filtre relève de l'écran de création.
- Le catalogue appelle le constructeur `QuiverRecipe` de recharge intégrale sans l'ancien argument de quota. L'API du barème retourne toujours les tarifs, la capacité commune et le DD/NLS. Compilation Release isolée et contrôle hors jeu des 14 tarifs d'effets et des niveaux 0 à 10 réussis.
- Le catalogue renseigne `CanTargetEnemies` et `CanTargetAllies` selon la livraison. Lumière utilise le Tir de soutien. `EnemyRequiresNegativeAffinity` indique sur la fiche de Soins légers que l'affinité négative est requise pour le tir hostile.
- Compilation Release isolée `/t:Compile` et contrôles sur les actifs vanilla effectués. Vérification en jeu ouverte pour le ciblage des compagnons morts et le débit à l'impact, notamment Rappel à la vie et Souffle de vie, ainsi que pour les scénarios D9 de `documentation.md`.
- Modèle 013 et autres vérifications antérieures dans `plan.md`. Le modèle 013 attend toujours le scénario en jeu Y15.
