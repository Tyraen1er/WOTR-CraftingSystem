# Session des 4 au 8 décembre 2026

- Réseau de 9 nids créé et outillé (carte et règles dans `documentation.md`) ; environnement de compilation installé et vérifié ; référence C# du jeu dans `WOTR-code/` (hors Git).
- Audit des nids (`documentation/audit-des-nids-2026-12-05.md`) : décisions D4 à D8 prises en option A et appliquées ; règles propres au projet dans `nests/GUIDE.fr.md` ; protocole d'intervention en vigueur.
- Campagne de tests en partie neuve jouée par l'utilisateur, puis résolution menée en réveillant les nids l'un après l'autre : BUG-001, BUG-003, BUG-004 et BUG-023 validés en jeu.
- Release 1.9.6 : travail remis en huit commits thématiques poussés sur `origin/main`, puis version et tag posés par `Distribution` (`9d94d0a`).
- 7 décembre : BUG-026 (accessoires vierges conservant pouvoirs et restrictions de l'original) corrigé par `Fabrique-Blueprints` et `Mod-Moteur` ; le journal de la session de validation établit la cause de BUG-025 (objets fabriqués en emplacement rapide), corrigé par `Fabrique-Blueprints` dans un seul fichier. Tous deux validés en jeu par l'utilisateur, journal relu propre. La cape d'héroïsme vierge sans modèle visible est close sans défaut.
- 8 décembre : release 1.9.7 ordonnée par l'utilisateur et préparée : quatre commits puis, par `Distribution`, préflight PASS, commit de version `83efb07`, tag `1.9.7`, archive dans `Downloads` (SHA-256 vérifié), brouillons du changelog.
- 8 décembre : sur ordre de l'utilisateur, `nests/Retours-Utilisateurs/content/nexus-posts-2026-12-04.md` (114 commentaires Nexus) supprimé via la corbeille de Windows ; ses citations chez `Retours-Utilisateurs` corrigées.
- 8 décembre : issue GitHub #8 de NakedGranny (baguette fabriquée : papier-poupée cassé, pose figée), même cause que BUG-025 avec une seconde référence nulle, `m_EquipmentEntity`. Reproduction exacte validée en jeu par l'utilisateur, journal propre. Inscrite comme BUG-027 par `Retours-Utilisateurs`, qui a fermé BUG-025 et BUG-026 et rédigé la réponse en anglais ; `Distribution` a complété le changelog ; fichiers de nids committés et poussés.
- État Git : tag `1.9.7` sur `83efb07` ; `main` = `origin/main`, en avance sur le tag de commits de documentation seuls.
- Prochaine étape, par l'utilisateur : release GitHub depuis le tag avec l'archive et le changelog anglais, publication Nexus, réponse à l'#8.
- Constat à remonter : les issues GitHub ne sont pas une source de `Retours-Utilisateurs` ; #1, #5 et #6 ne sont pas au registre.
- `Fabrique-Blueprints` travaille dans `tri-chga478p`, `Distribution` dans `tri-qywt3qkj`, `Retours-Utilisateurs` dans `tri-fhhk4he4` ; l'ancienne conversation de `Fabrique-Blueprints` (`tri-24bysh72`), trop chargée, est à fermer par l'utilisateur.
