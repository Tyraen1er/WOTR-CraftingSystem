# Audit des nids — première passe (5 décembre 2026)

Demandé par l'utilisateur, pour vérifier que chaque nid reste dans son domaine sans se charger d'informations qui ne le concernent pas. Constats chiffrés et structurels ; les décisions qui en découlent sont dans `../choices.md` (D4 à D8).

## Méthode et limites

- Mesures automatiques des six fichiers canoniques, des sous-dossiers `documentation/` et `content/`, et de la densité de mentions étrangères (fichiers d'autres nids cités dans les fichiers d'un nid).
- Consommation des conversations d'après les résumés Trieste : seuls les tours reconnus par ce format sont comptés, les totaux sont des minima.
- Lecture des titres des documentations, des intentions et des handoffs ; contenu des documentations parcouru par échantillonnage, pas ligne à ligne.

## Mesures

### Ce que chaque agent ingère à son arrivée

| Nid | Six fichiers (kcar.) | Dont handoff | Hors fichiers canoniques |
| --- | --- | --- | --- |
| Mod-Moteur | 24,7 | 10,7 | — |
| Organisateur | 18,0 | 7,6 | — |
| Fabrique-Blueprints | 16,0 | 4,4 | `content/` 256 (dump), `documentation/` 20 |
| Retours-Utilisateurs | 15,5 | 3,5 | `content/` 22,6, `documentation/` 10,7 |
| Equilibrage | 14,9 | 8,1 | `content/` 7,8 (test) |
| Atelier-interface | 11,9 | 2,2 | — |
| Redaction | 7,0 | 1,2 | — |
| Distribution | 4,7 | — | — |
| Backup-GLM | 2,8 | 1,2 | — |

Les fichiers de nids ne sont pas le problème de poids : 3 à 25 milliers de caractères par nid.

### Ce que les conversations ont lu

| Conversation | Caractères produits par les outils | Tour le plus coûteux |
| --- | --- | --- |
| Atelier-interface | 213 000 (minimum) | 96 000 pour répondre à `Retours-Utilisateurs` |
| Fabrique-Blueprints, première conversation, abandonnée | 440 000 | 409 000, sans résultat |
| Fabrique-Blueprints, deuxième conversation | 130 000 | 115 000, correctif de BUG-003 obtenu |
| Equilibrage | 124 000 (minimum) | 124 000 pour « dis-moi ce qu'il te reste à faire » |
| Mod-Moteur | 113 000 (minimum) | 83 000 pour répondre à `Retours-Utilisateurs` |
| Retours-Utilisateurs | 111 000 (minimum, 17 tours) | 53 000 |
| Redaction | 77 000 | 64 000 pour « dis-moi ce qu'il te reste à faire » |

Le poids se joue pendant les sessions, pas dans les fichiers.

### Intentions et mentions étrangères

- Règles de travail : `Fabrique-Blueprints` 13, `Mod-Moteur` 10, `Equilibrage`, `Redaction`, `Retours-Utilisateurs` 9, `Atelier-interface` 8, les autres 4 à 6. La politique Git figure partout ; les règles de méthode, dans quatre nids.
- Part des mentions de fichiers d'autres nids : `Organisateur` 96 % (c'est la carte, normal), `Atelier-interface` 67 %, `Distribution` 38 %, `Redaction` 31 %, `Mod-Moteur` 29 %, `Equilibrage` 24 %, `Fabrique-Blueprints` et `Retours-Utilisateurs` 22 %.

## Constats transversaux

1. **Les tours d'initialisation deviennent des jours de travail.** « Initialise-toi et dis-moi ce qu'il te reste à faire » a coûté 124 000 caractères à `Equilibrage` et 64 000 à `Redaction`, qui vérifiait par script des informations de sa boîte de réception. Le guide ne demande qu'une très brève synthèse.
2. **Une documentation joueur éclatée.** Pour la FAQ et la page Nexus, `Retours-Utilisateurs` demande des faits aux nids techniques, et chacun enquête puis documente chez lui : réglages chez `Atelier-interface`, sauvegardes chez `Mod-Moteur`, familles d'enchantements chez `Equilibrage`. Les renvois sont corrects, mais les réglages décrits chez `Atelier-interface` portent sur des fichiers de `Mod-Moteur` (D8).
3. **Des couplages qui imposent des lectures croisées.** Le validateur d'`Equilibrage` reproduit du code de trois autres nids ; l'API de localisation vit dans `Helpers.cs` (`Mod-Moteur`) pour `Redaction` ; les réglages sont partagés entre `Main.cs` et `CraftingUI.cs`. Acceptés et documentés, mais ils expliquent une partie des lectures hors périmètre.
4. **Le registre des bugs est recopié.** Un signalement existe dans `content/bugs.md` de `Retours-Utilisateurs`, en entier dans la boîte de réception du nid technique, et une troisième fois dans son plan : chez `Mod-Moteur`, 20 lignes de double.
5. **Les handoffs sont des journaux.** `Mod-Moteur` 60 lignes, `Equilibrage` 52, `Organisateur` 7 600 caractères, lus en entier à chaque arrivée (D5).
6. **Un artifact lourd dans un nid.** `blueprint_dumps.txt`, 256 000 caractères suivis par Git, rangé dans le `content/` de `Fabrique-Blueprints` et déjà lu en entier une fois sans profit (D6).
7. **Un test hors de la chaîne.** Le test de non-régression du validateur vit dans le `content/` d'`Equilibrage` ; rien ne le lance (D7).
8. **`Organisateur` lui-même.** Il a pris en charge des tâches techniques (environnement, compilation, décompilation, guide du développeur, campagne de tests) alors que sa définition l'exclut ; il modifie directement les fichiers des autres nids et dépose des messages sans action attendue ; sa conversation est très chargée (D4).

## Verdict par nid

| Nid | Périmètre | Ce qui pèse |
| --- | --- | --- |
| Mod-Moteur | tenu | handoff de 60 lignes ; bugs en double entre boîte de réception et plan |
| Fabrique-Blueprints | tenu depuis la correction de méthode | intention de 13 règles ; dump de 256 000 caractères dans son `content/` |
| Atelier-interface | tenu | documentation des réglages d'un autre nid ; 213 000 caractères lus |
| Equilibrage | tenu | validateur couplé à trois nids ; initialisation de 124 000 caractères ; handoff de 52 lignes ; test isolé |
| Redaction | tenu, le plus sobre | initialisation de 64 000 caractères |
| Distribution | tenu, jamais démarré | trois messages non lus depuis deux jours |
| Retours-Utilisateurs | élargi à la documentation joueur | pivot de faits vers trois nids ; procédure et outil de lecture Nexus dans son nid |
| Backup-GLM | intact | — |
| Organisateur | hors de sa définition dans la pratique | voir constat 8 |

## Ce qui fonctionne

- `Redaction`, `Distribution` et `Backup-GLM` restent minces et centrés.
- La deuxième conversation de `Fabrique-Blueprints` a respecté les règles de méthode : trois fois moins lu que la première, et un correctif.
- Les nids citent les faits des autres par renvoi au lieu de les recopier.
- Les cinq nids ont répondu aux demandes de tests dans le format demandé, en 12 lignes par test.

## Suites

- Décisions D4 à D8 tranchées le 5 décembre 2026, option A, et appliquées le même jour : les nids ont été réveillés l'un après l'autre par `Organisateur`, sur l'ordre de l'utilisateur.
- Mesure refaite après application :

| Nid | Handoff, avant | Handoff, après | Règles, avant | Règles, après | Remarque |
| --- | --- | --- | --- | --- | --- |
| Mod-Moteur | 60 lignes | 9 lignes non vides | 10 | 10 | boîte de réception vidée ; réglages du joueur accueillis |
| Equilibrage | 52 lignes | 4 | 9 | 9 | test du validateur installé dans `tests/` |
| Retours-Utilisateurs | 40 lignes | 6 | 9 | 9 | boîte de réception vidée |
| Fabrique-Blueprints | 44 lignes | 8 | 13 | 11 | dump de 256 000 caractères sorti du nid et du dépôt |
| Atelier-interface | 9 lignes | 9 | 8 | 8 | réglages remplacés par des renvois |
| Redaction | 24 lignes | 8 | 9 | 9 | — |
| Organisateur | 23 lignes | 8 | 4 | 6 | protocole d'intervention et règle des dossiers personnels ajoutés |

- Règles propres au projet présentes dans `nests/GUIDE.fr.md` : handoff court, intention allégée, environnement de travail protégé.
- Non mesuré : le coût en caractères des conversations de cette séquence de résolution ; les boîtes de réception de `Distribution` (jamais démarré) et d'`Equilibrage` (messages arrivés après son passage) restent à traiter.
- Reste en réserve : la refonte des zones grises (voir `../choices.md`).
