# Handoff — Mod-Moteur

19 décembre 2026.

- Tranche moteur D9 en place. Voir « Contrat D9 » dans `documentation.md` pour les appels, les prix et les objets sauvegardés.
- Recharge binaire intégrée avec Atelier, Fabrique et Equilibrage. L'ancien quota partiel devient un crédit, l'ancien quota intégral donne le droit au plein, les projets payés reprennent leur quantité et leurs conditions. Voir « Contrat D9 ».
- Le catalogue D9 expose `CanTargetEnemies` et `CanTargetAllies` en `bool?`, plus `EnemyRequiresNegativeAffinity` pour l'aide de fabrication. Fabrique et Atelier utilisent ce contrat de catalogue. Un sort hors catalogue garde les deux capacités inconnues. Sauvegarde et trajet moteur de Tir de soutien inchangés.
- Release sans incrémental et sans serveurs de build verte dans `C:/Users/emman/AppData/Local/Temp/wotr-d9-release-sans-cache-683a7dc6833f4052802df11a75a803c7`. Préflight D9 complet vert, données copiées conformes, 14 empreintes de l'installation 1.9.8 identiques. Tester notamment Light sur un autre allié.
- Fabrique a terminé le ciblage des alliés morts. La localisation contient `d9_support_shot_inactive`. Le débit Manyshot, le soutien et la résurrection, le cycle coffre/sauvegarde à zéro et la recharge restent à vérifier en jeu.
- BUG-025 attend le test de l'utilisateur. BUG-026 attend les choix sur `Shared`, le dédoublonnage et l'extension. BUG-002 et BUG-006 restent au plan.
