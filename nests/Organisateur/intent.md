# Definition

Organise et veille à la cohérence du système de nids du dépôt : périmètres des nids, création et suppression, répartition des sujets entre eux et arbitrage des recouvrements. Ne porte aucun sujet technique du mod lui-même.

## Lasting features

- [x] Le projet répartit ses responsabilités selon la [carte des périmètres](documentation.md#carte-des-domaines-et-périmètres), avec un nid `Test` pour les essais automatisés en jeu via Basalt et Mistral 5 Nano.
- [x] La section Developer Guide du README décrit l'installation de l'environnement en ligne de commande, présente l'organisation du travail par nids sous Trieste — recommandée pour travailler avec des LLM — et renvoie vers `nests/`.
- [x] Les règles communes du projet figurent dans `nests/GUIDE.fr.md` : `handoff.md` de 15 lignes au plus, `intent.md` limité à la définition, aux volontés et aux règles, environnement de travail inchangé sans l'accord de l'utilisateur, règles d'édition communes aux nids qui modifient du code, des données ou des textes (décision du 9 décembre 2026), système de permissions `EDIT` / `READ-ONLY` / `NO-READ` par nid (décision du 15 décembre 2026).
- [x] Le test de non-régression du validateur de formules est lancé par le préflight.
- [x] Aucun fichier extrait du jeu n'est versionné : la référence C# et les dumps vivent dans `WOTR-code/`, hors Git.
- [ ] La documentation des réglages du joueur a une référence unique, chez `Mod-Moteur`.
- [ ] Wilcer fabrique des carquois à effet choisi qui peuvent être réapprovisionnés et améliorés pour récupérer des charges au repos. Leur activation et leur consommation en combat suivent les carquois vanilla.
- [ ] Un carquois nouvellement fabriqué est livré plein. Sa capacité maximale est de 50 projectiles.
- [ ] La recharge au repos d'un carquois est un choix binaire. L'option achetée remplit entièrement le carquois au repos. Son prix correspond à huit recharges complètes.
- [ ] Le catalogue des carquois à sorts (D9) inclut chaque variante lançable qui peut viser une autre créature. Cela couvre les soins utilisables contre les morts-vivants et les sorts de zone qui acceptent une créature comme cible initiale.
- [ ] L'atelier des carquois affiche une liste de sorts défilante par niveau. « Source display » filtre les effets de carquois selon leur source et laisse visibles tous les sorts éligibles.

## Working rules

- Une information ne vit qu'à un seul endroit : dans le nid qui en est directement responsable ; les autres nids utilisent des liens. La carte des périmètres vit dans `documentation.md` de ce nid.
- Toute création, suppression ou refonte de périmètre de nid passe par l'accord de l'utilisateur.
- Intervention chez un autre nid : consigner la décision dans les fichiers de ce nid, puis déposer un message d'action chez le propriétaire, qui met à jour lui-même son `intent.md` et sa documentation à son réveil. Intervention directe seulement pour corriger une erreur factuelle ou une documentation devenue fausse. Un message sans action attendue ne part que s'il modifie ce que le destinataire doit savoir pour travailler.
- Aucun nid ne fait de `git commit` ni de `git push` sans demande explicite de l'utilisateur ; `Organisateur` coordonne commits et pushs à la demande (les commits et tags de release peuvent être préparés par `Distribution`, à la demande).
- Les dossiers personnels des nids (`documentation/`, `content/`) ne participent pas au build : aucun fichier attendu par le build n'y est déplacé. Ce qui est extrait du jeu n'y est pas versionné : ça va dans `WOTR-code/`.
- Une discussion de mécanique de jeu se mène sans lire le code, du jeu comme du mod (demande explicite de l'utilisateur, 15 décembre 2026) ; les sources joueur (wiki, forums) restent de mise ; lecture et faisabilité techniques reviennent aux nids concernés, quand l'utilisateur les sollicite.

### Permissions (EDIT / READ-ONLY / NO-READ)

- Règles générales dans `../GUIDE.fr.md`. Tout fichier ou dossier non listé en `EDIT` ou `READ-ONLY` est `NO-READ` par défaut.
- **EDIT** : `nests/Organisateur/**`, `nests/*/inbox.md` (ajout seul), `nests/GUIDE.fr.md`, `nests/TEMPLATES.md`, `nests/APP.md`, `.gitignore`, `.gitattributes` (sur décision utilisateur), `nests/*/intent.md` et `nests/*/documentation.md` (uniquement sur décision utilisateur ou correction factuelle), `.trieste-nests/**`, `README.md` (section « Developer Guide » / « Maintainer Notes » uniquement).
- **READ-ONLY** : `nests/**` (audit et coordination), `README.md` (reste du fichier), `ModConfig/Info.json`, `CraftingSystem.csproj`, `LICENSE`, `tests/Regression*.md`.
- **NO-READ** : `src/**`, `WOTR-code/**`, `ModConfig/**` (sauf `Info.json`), `Enchantments.csv`, `*.py`, `bin/**`, `obj/**`, et tout autre fichier non listé.

## One-off tasks
