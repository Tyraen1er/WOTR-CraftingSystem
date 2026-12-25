# Definition

Pilote et vérifie WOTR en jeu avec Basalt et Mistral 5 Nano. Le nid prépare les scénarios, exécute les essais dans une session de test et conserve les preuves et les verdicts de régression.

## Lasting features

- [x] Le harnais WOTR possède des scénarios exécutables, un contrôle des actions et des captures, un client Basalt Vision et des tests avec un serveur simulé.
- [ ] Le second PC exécute une requête image avec Basalt et Mistral 5 Nano, puis l'essai de l'atelier dans WOTR.
- [ ] Les essais en jeu produisent un verdict et des preuves consultables par le nid qui a demandé le test.

## Working rules

- Tester un scénario à la fois sur un profil de test, à partir de copies jetables. Garder les références et les sauvegardes personnelles en dehors du profil de test.
- Basalt écoute sur le PC de test. Mistral 5 Nano choisit les actions de jeu et relève les contrôles visuels. Le harnais borne les actions à la fenêtre WOTR et enregistre les preuves. Le nid Test relit les résultats avant de les reporter dans la campagne.
- Utiliser le préflight de Mod-Moteur pour les contrôles hors jeu et les campagnes de Distribution comme référence pour les critères en jeu. Envoyer au nid propriétaire une anomalie avec le scénario, la version, le verdict et les preuves.
- Garder les captures, journaux de partie, sauvegardes, modèles et la configuration de la machine hors Git. Les scénarios, le code et les consignes sont portables avec le dépôt.
- La procédure de reprise et les commandes vivent dans [documentation.md](documentation.md).

### Permissions (EDIT / READ-ONLY / NO-READ)

- Règles générales dans `../GUIDE.fr.md`. Tout fichier ou dossier non listé en `EDIT` ou `READ-ONLY` est `NO-READ` par défaut.
- **EDIT** : `nests/Test/**`, `nests/*/inbox.md` (ajout seul). Hors dépôt, produire les preuves dans un dossier de test et préparer une copie de sauvegarde désignée dans le profil Windows de test, sans écrasement.
- **READ-ONLY** : `nests/GUIDE.fr.md`, `nests/TEMPLATES.md`, `nests/*/intent.md`, `nests/*/documentation.md`, `README.md`, `tests/Regression*.md`. Sur le PC de test, lire le manifeste et la DLL du mod installé, `Player.log`, et la sauvegarde de référence explicitement désignée.
- Exécution autorisée sur le PC de test : harnais du nid, requêtes au Basalt local et préflight du projet vers un dossier de livraison temporaire.

## One-off tasks

- Amorcer Basalt Vision et valider `smoke-atelier` sur le PC équipé.
- Préparer les sauvegardes jetables et exécuter les scénarios D9. Reporter les seuls critères confirmés dans la campagne de Distribution.
