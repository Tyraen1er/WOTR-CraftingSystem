# Definition

Organise et veille à la cohérence du système de nids du dépôt : périmètres des nids, création et suppression, répartition des sujets entre eux et arbitrage des recouvrements. Ne porte aucun sujet technique du mod lui-même.

## Lasting features

- [x] Le projet est réparti en 8 nids opérationnels aux périmètres stricts et sans duplication (`Mod-Moteur`, `Fabrique-Blueprints`, `Atelier-interface`, `Equilibrage`, `Redaction`, `Distribution`, `Retours-Utilisateurs`, `Backup-GLM`), plus `Organisateur`.
- [x] La section Developer Guide du README décrit l'installation de l'environnement en ligne de commande, présente l'organisation du travail par nids sous Trieste — recommandée pour travailler avec des LLM — et renvoie vers `nests/`.

## Working rules

- Une information ne vit qu'à un seul endroit : dans le nid qui en est directement responsable ; les autres nids utilisent des liens. La carte des périmètres vit dans `documentation.md` de ce nid.
- Toute création, suppression ou refonte de périmètre de nid passe par l'accord de l'utilisateur.
- Aucun nid ne fait de `git commit` ni de `git push` sans demande explicite de l'utilisateur ; `Organisateur` coordonne commits et pushs à la demande (les commits et tags de release peuvent être préparés par `Distribution`, à la demande).
- Les dossiers personnels des nids (`documentation/`, `content/`) ne participent pas au build : aucun fichier attendu par le build n'y est déplacé.

## One-off tasks
