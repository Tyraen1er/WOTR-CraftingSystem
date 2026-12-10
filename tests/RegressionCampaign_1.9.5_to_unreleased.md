# Campagne de régression 1.9.5 → version en préparation (partie neuve)

Consignes pour jouer la campagne vous-même, en partie neuve. Tout se fait dans l'acte 1 au plus tard : ni Drezen, ni la tour des mages. Comptez environ 25 minutes dès la création du personnage, puis 6 minutes une fois le niveau 3 atteint. Le détail technique, utile aux nids au moment du compte rendu, se trouve à la fin.

## Avant de lancer la partie

1. Ouvrez le jeu et restez sur l'écran-titre. Dans Unity Mod Manager, ouvrez le panneau du mod et affectez une touche à « Enchantment Menu (IMGUI) ». Retenez cette touche : elle sert dès le début.

## La création du personnage

2. Créez un personnage **Magus**, archétype **Eldritch Scion**. C'est le seul personnage de toute la campagne.
3. Quand il atteindra le niveau 3, prenez l'arcane **Wand Wielder**. Ce choix ne sert qu'à la phase B.

## Phase A — dès le début de la partie (environ 25 minutes)

4. **Réglez le mod** (test A2). Entrez dans la partie et ouvrez l'atelier par le menu UMM. Une fenêtre d'avertissement s'affiche : acceptez-la. Dans les réglages, activez « Instant Crafting » et mettez « Cost Multiplier » à 0. Ne touchez à rien d'autre, surtout pas au filtre de source ni à « Enforce Bonus Limits ». La fenêtre de l'atelier doit s'afficher normalement, sans texte brut et sans message « Translation Error ».

5. **La touche rapide** (test A1). Appuyez sur la touche choisie à l'étape 1. La fenêtre du menu d'enchantement doit s'ouvrir.

6. **L'objet équipé** (test A3). Laissez votre arme de départ équipée. Ouvrez la fenêtre de dépôt : dans UMM, « Workshop Interface (Vanilla) », puis « Open Now ». Votre arme ne doit pas figurer dans la liste, puisqu'elle est équipée. Refermez la fenêtre, déséquipez l'arme pour la remettre dans l'inventaire, puis rouvrez : elle apparaît cette fois. Déposez-la dans l'atelier. Elle doit alors apparaître dans le menu d'enchantement.

7. **Le fer froid** (test A4, bug 004). Dans le menu principal de l'atelier, choisissez « Create Weapon » et achetez l'arme la moins chère. Allez dans « Workshop Inventory », sélectionnez cette arme et ouvrez l'onglet « Available Enchantments ». Cherchez « cold » ou « fer » ; sinon, regardez entre « Adamantine » et « Mithral ». La ligne « Cold Iron » doit être là, avec l'étiquette « [Weapon] » en vert, à 0 point et 0 pièce d'or, sans délai. Cochez-la et validez. L'infobulle de l'arme doit maintenant citer le fer froid. Si la ligne est absente, notez-le sans conclure à un échec : c'est un point à renvoyer à `Equilibrage`.

8. **Deux enchantements personnalisés sur l'arme** (test A5). Sur la même arme, appliquez « Enhancement +1 », puis l'enchantement qui ajoute un dé de dégâts +1d6. L'infobulle de l'arme doit afficher ce dé. Si la validation reste grisée avec le message « Invalid Formula (cost -1) », notez la famille d'enchantement en cause.

9. **Un enchantement personnalisé sur un accessoire** (test A6). Achetez un accessoire vierge, en page « Create Accessory » (50 pièces d'or). Appliquez-lui un enchantement de la famille des jets de sauvegarde, puis ouvrez la fiche du personnage : ses sauvegardes ont changé. Au passage, le nom du nouvel accessoire doit se terminer par « (Vierge) » en français, « (Blank) » en anglais.

10. **Un accessoire déjà enchanté** (test A7, bug 010). Il vous faut un brassard qui porte déjà un enchantement. Avec ToyBox, faites apparaître « Engraved Lucky Bracers » ; si ToyBox ne les propose pas, prenez « Bracers of Armor +1 ». Sans ToyBox, achetez le brassard enchanté le moins cher chez un marchand de l'acte 1 ; s'il n'y en a pas à portée, sautez ce test plutôt que d'aller le chercher. Déposez le brassard dans l'atelier et refermez la fenêtre de dépôt. Dans « Workshop Inventory », sélectionnez-le : son enchantement d'origine doit figurer dans « Applied Enchantments » et ne pas vous être proposé de nouveau. Choisissez un enchantement autorisé sur les brassards et validez : le brassard doit changer aussitôt, par son nom et son infobulle. Regardez enfin si « Unarmed Agile » figure dans la liste : il ne devrait pas.

11. **Le sceptre métamagique** (test A8, bug 003). Commencez par trois gestes dans l'inventaire, pour avoir un point de comparaison : survolez un objet (surbrillance et infobulle), équipez un objet par double-clic ou par glisser-déposer (il change de case immédiatement), changez de personnage (la figurine s'anime sans à-coup). Fabriquez ensuite un sceptre métamagique mineur, avec une seule métamagie, et équipez-le. Un effet apparaît dans la barre près du portrait : il doit porter le nom du sceptre, le même que dans l'inventaire, avoir une icône et afficher sa description quand vous le survolez. Refaites les trois gestes, déséquipez le sceptre, puis refaites-les une dernière fois. Tout doit rester fluide dans les trois cas. Si l'effet est anonyme ou s'appelle « Rod_c2af… », s'il n'a pas d'icône, ou si un des gestes devient anormal seulement quand l'effet est actif, sauvegardez avant de déséquiper le sceptre. Si le sceptre n'est pas proposé à ce stade, notez-le et passez : ce n'est pas un échec du correctif, et il ne faut pas le remplacer par un sceptre donné par ToyBox.

12. **Sauvegarde et rechargement** (test A9). Sauvegardez, puis rechargez. L'arme et l'accessoire doivent avoir gardé leurs enchantements, et l'effet du sceptre doit toujours avoir son nom et son icône.

13. **Le Conteur** (test A10, en passant). Quand vous passez à l'auberge du Cœur du Défenseur, parlez au Conteur. L'une de ses réponses doit concerner l'atelier. Choisissez-la : l'atelier doit s'ouvrir. Seul un succès compte pour ce test.

## Phase B — une fois le niveau 3 atteint (environ 6 minutes)

14. **La baguette** (test B1). Prenez l'arcane **Wand Wielder** à la montée de niveau. Fabriquez une baguette de **Frigid Touch** de niveau de lanceur 1, depuis le menu UMM, et placez-la dans un emplacement rapide.

15. **Spellstrike** (test B2, bug 001). En combat, une arme de corps à corps en main et le mode Spellstrike activé, utilisez la baguette sur un ennemi au contact. Vous devez voir une attaque à l'arme qui inflige en même temps les dégâts de Frigid Touch. Si vous voyez seulement une attaque de contact, ou un sort lancé à distance sans coup d'arme, le correctif échoue.

16. **Les effets de bord** (test B3). Regardez vos emplacements de sort de niveau 1 et retenez combien il y en a de disponibles. Utilisez la baguette : le nombre ne doit pas bouger. Videz ensuite ces emplacements, par exemple en lançant Frigid Touch depuis un emplacement, puis utilisez la baguette une dernière fois : elle doit rester utilisable. Si un emplacement disparaît à chaque usage, ou si la baguette devient grise, c'est un effet de bord à signaler.

## Uniquement si

- **Tabletop Tweaks Base est installé** (5 à 8 minutes). Déposez une arme dans l'atelier et renommez-la. Récupérez-la et lisez son infobulle. Désactivez ensuite le réglage « Dynamic Item Naming », en retenant le chemin des menus que vous suivez, puis relisez l'infobulle sans redémarrer. Le nom personnalisé doit avoir été écrasé, puis rétabli, tout de suite ou après un redémarrage.
- **Vous annoncez la traduction chinoise dans cette version.** Lancez une fois le jeu en chinois simplifié et cherchez une chaîne non traduite ou illisible dans l'interface du mod. Elle n'a jamais été affichée en jeu.

## Compte rendu

Notez le numéro du test et ce que vous avez vu dans le tableau « Résultats », puis transmettez-le : le routage vers les nids est décrit dans `nests/Organisateur/choices.md`. En cas d'échec, le journal du jeu aide le nid concerné : `tests/ExtractCraftingLogSignals.ps1 -LogPath <chemin de Player.log>`. Sa situation : `%localappdatalow%\Owlcat Games\Pathfinder Wrath Of The Righteous\`.

## Ce qui est déjà prouvé hors du jeu

| Point | Preuve |
| --- | --- |
| Compilation, JSON, formules | `RunPreflightChecks.ps1` : réussite le 5 décembre 2026, validateur étendu et son test compris |
| Fer froid : le blueprint existe dans cette version | `Weapons/Enchantments/ColdIronWeaponEnchantment.jbp` est dans `blueprints.zip` du jeu |
| Sceptres : aucun prérequis de don ni de niveau | le modèle `007` ne porte aucun champ de prérequis |
| BUG-001 : à quel niveau le test est possible | données du jeu : l'Eldritch Scion reçoit Spellstrike au niveau 2 et son premier arcane au niveau 3 ; *Wand Wielder* est un arcane, sans prérequis |

## Pourquoi chaque test reste nécessaire en jeu

| Test | Ce qu'il établit | Pourquoi pas hors du jeu |
| --- | --- | --- |
| A1 | le raccourci réglé dans UMM ouvre la fenêtre | fermé sans vérification (BUG-021) |
| A2 | la fenêtre et ses libellés s'affichent | l'affichage ne se lit pas dans le code |
| A3 | un objet équipé n'entre pas dans l'atelier | comportement établi par le code, à constater une fois pour la FAQ |
| A4 | le fer froid est proposé, avec son étiquette, son prix et son effet | le blueprint est prouvé ; le reste ne se voit que dans l'interface |
| A5, A6 | deux familles d'enchantements personnalisés | l'effet en jeu ne se lit pas hors du jeu ; les sept autres familles en sont déduites |
| A7 | un accessoire déjà enchanté est traité correctement | défaut silencieux, sans trace dans le journal |
| A8 | l'effet du sceptre est nommé, icôné, et l'inventaire reste fluide | le code pose les champs, pas l'affichage |
| A9 | les enchantements survivent à un rechargement | le commit `4ddc112` porte sur la persistance |
| A10 | le Conteur ouvre l'atelier en acte 1 | les listes de réponse sont des données de dialogue non lues |
| B1 à B3 | Spellstrike avec une baguette fabriquée, et ses effets de bord | l'endroit où le jeu lit le grimoire fourni n'a pas été trouvé |

## Reportés ou retirés

| Test | Sort | Raison |
| --- | --- | --- |
| Magus qui prépare ses sorts | reporté | exige un second personnage ; avant publication si B3 ne montre rien |
| Accès par le Conteur en acte 4 (BUG-011) | reporté | acte 4 inatteignable ; remplacé par A10 |
| Étiquette « Settings » d'UMM, échelle et dimensions de la fenêtre | retirés | établis par le code ; la page Nexus ne les cite pas ou les tient du code |
| Installation en cours de partie, retrait après usage | retirés | confirmés par l'utilisateur et établis par le code |
| Prérequis .NET, achats, bouton « Cheats », page de réglages | retirés | rien à tester en jeu, ou établis par le code et inchangés |
| Sceptres, fer froid, baguettes côté page Nexus | retirés | validés par leurs nids (A4, A8, B2) |
| Cœur de craft, sécurité d'inventaire, moteur JSON, réglages, compatibilité, endurance | non rejoués | code inchangé depuis 1.9.5 |
| Formules et tables de prix | remplacés | validateur de formules et son test de non-régression |

## Résultats

Compte rendu de la session du 5 décembre 2026, rapporté par l'utilisateur : les tests qu'il n'a pas signalés comme posant problème sont marqués réussis.

| Test | Résultat (réussi, échoué, bloqué, passé) | Remarque |
| --- | --- | --- |
| A1 | réussi | aucun problème signalé |
| A2 | réussi | aucun problème signalé |
| A3 | réussi | aucun problème signalé |
| A4 | réussi | BUG-004 validé : le fer froid est proposé et appliqué |
| A5 | réussi | aucun problème signalé |
| A6 | réussi | aucun problème signalé |
| A7 | réussi, défaut à part | l'enchantement natif des « Engraved Lucky Bracers » est reconnu (BUG-010 non reproduit) ; en revanche « Unarmed Agile » est proposé sur les objets merveilleux, brassards comme ceinture, avec une description « TODO ». Corrigé (BUG-023) et validé en jeu par l'utilisateur le 5 décembre 2026 : réservé à l'amulette, description affichée dans l'infobulle de l'objet |
| A8 | réussi | BUG-003 validé : aucun problème signalé |
| A9 | réussi | aucun problème signalé |
| A10 | passé | non testé, par choix de l'utilisateur |
| B1 | réussi | baguette de Frigid Touch fabriquée |
| B2 | réussi | Spellstrike déclenché avec la baguette fabriquée, après montée de niveau ; à bas niveau, la baguette semblait inutilisable, faute d'emplacements de sort |
| B3 | échoué | l'usage de la baguette consomme des emplacements de sort de l'Eldritch Scion ; épuisés, la baguette devient inutilisable. Une baguette de Lumière (niveau 0) s'utilise sans difficulté. Décision D1 de `Mod-Moteur` ouverte |

## Suite pour la 1.9.7 : correctif de BUG-026 (accessoires « vierges »)

Le correctif retire aux accessoires « vierges » les pouvoirs de leur original et toutes ses restrictions, sauf celle de contenu téléchargeable. Il est écrit, non commité, et attend cette validation. ToyBox sert pour l'or ; sinon 50 pièces d'or par accessoire.

| Test | Objet à acheter, page « Create Accessory » | Personnage | Attendu |
| --- | --- | --- | --- |
| V1 | « Présence écrasante » / « Crushing Presence » (Vierge) | n'importe lequel | équipé, il n'offre plus son pouvoir, trois usages par jour avant |
| V2 | « Cri glacé » / « Frozen Shout » (Vierge), puis « Ceinture de peau de pierre » / « Belt of Stoneskin » (Vierge) | n'importe lequel | aucune capacité n'apparaît |
| V3 | « Cape d'héroïsme » / « Cloak of Heroism » (Vierge) | n'importe lequel | aucune capacité activable n'apparaît |
| V4 | « Anneau de circonstance » / « Ring of Circumstances » (Vierge), puis « Masque de Razmir » / « Razmiri Mask » (Vierge) | n'importe lequel | la fiche du personnage ne change pas à l'équipement |
| V5 | « Trame des possibilités » / « The Bound of Possibility » (Vierge) | un compagnon, hors voie mythique d'ange | s'équipe |
| V6 | « Anneau de loi » / « Ring of Law » (Vierge) | un compagnon chaotique | s'équipe |
| V7 | « Masque du néant » / « Mask of Nothing » (Vierge), puis « Bracelets porte-bonheur gravés » / « Engraved Lucky Bracers » (Vierge) | un compagnon | s'équipent |
| V8 | « Crâne orné de peintures de guerre de Duthica » / « Warpainted Skull of Duthica » (Vierge) | un compagnon de Force inférieure à 15 | s'équipe, et n'offre plus son sort |
| V9 | « Anneau de vie sombre » / « Dark Life Ring » (Vierge) | n'importe lequel | se comporte comme avant : s'équipe si le DLC 5 est possédé, bloqué sinon |
| V10 | « Présence écrasante » (Vierge) | n'importe lequel | déposé dans l'atelier, il reçoit normalement un enchantement, qui s'affiche et fonctionne |
| V11 | journal du jeu, après la session | — | `tests/ExtractCraftingLogSignals.ps1` : les quatre compteurs critiques à zéro (`Error in BlueprintsCache.Init`, `Blueprint introuvable`, `Binder FATAL`, `EXCEPTION CRITIQUE`). Les compteurs de tags comptent aussi les messages normaux du mod : on lit donc leur contenu, et aucune ligne marquée `[CUSTOM_ENCHANTS]` ne doit être une erreur |

Jouée par l'utilisateur le 7 décembre 2026, jeu en anglais, correctif déployé à 20 h 11. Pour V1, V2 et V4, le compte rendu de l'utilisateur ne donne pas de détail.

| Test | Résultat | Remarque |
| --- | --- | --- |
| V1 | réussi | |
| V2 | réussi | |
| V3 | réussi | aucune capacité activable. Observation sur le modèle non visible : clos sans défaut, voir « Cape d'héroïsme (Vierge) » ci-dessous |
| V4 | réussi | |
| V5 | réussi | s'équipe sur un compagnon |
| V6 | réussi | s'équipe sur un compagnon chaotique |
| V7 | non testé | jugé redondant : ces deux objets ne portent que la restriction « personnage principal », retirée par la règle déjà vérifiée en V5 et V6 |
| V8 | non testé | jugé redondant : la restriction de Force est retirée par la règle déjà vérifiée en V5 et V6 |
| V9 | réussi | s'équipe, le DLC 5 étant possédé |
| V10 | réussi | l'enchantement se pose, son bonus et son infobulle fonctionnent, l'apparence est inchangée |
| V11 | à moitié | quatre compteurs critiques à zéro ; aucune erreur de réflexion dans `ItemScanner.cs`, `CustomItemBuilder.cs` ni `Helpers.cs` ; deux erreurs antérieures au correctif, décrites ci-dessous |

### Lecture du journal du 7 décembre 2026

Le script compte toutes les lignes qui portent un tag, y compris les messages normaux du mod : les 45 lignes `[CUSTOM_ENCHANTS]` sont 44 messages d'inscription des enchantements et une seule erreur.

- Correctif de BUG-026 : rien à signaler.
- BUG-025, déjà ouvert au registre : la baguette « Décharge électrique » est fabriquée sans son visuel, la copie du modèle du jeu échouant (`[WAND-BUILD] Failed to copy vanilla wand template: Collection was modified`). L'échec figure déjà dans le journal de 19 h 06 : il est antérieur au correctif.
- Conséquence en jeu : 22 `NullReferenceException` dans `UnitViewHandsEquipment.UpdateBeltPrefabs`, et trois envois automatiques de rapport par le jeu, à chaque ouverture de l'inventaire. Ce ne sont pas des plantages, la session s'est terminée normalement. Cause : aucun objet fabriqué par le mod (rouleau, baguette, potion, sceptre) ne reçoit `m_BeltItemPrefab`, que le jeu lit pour chaque objet placé en emplacement rapide.
- Bruit de journal : `Champ 'm_Charges' introuvable sur 'BlueprintItemEquipmentUsable'`, une fois par sceptre fabriqué. Le champ n'existe pas : le jeu nomme `Charges` un champ public de `BlueprintItemEquipment`, déjà posé à la ligne précédente. Ligne morte à retirer.
- Cinq avertissements « Model 'xxx' has no slots defined » : les modèles qui servent de gabarit aux enchantements dynamiques, sans effet pour le joueur.

### Cape d'héroïsme (Vierge) : modèle non visible — clos sans défaut

Tranché en jeu par l'utilisateur le 7 décembre 2026 : l'original « Cloak of Heroism » ne montre rien sur le personnage non plus. La copie vierge est donc fidèle à un objet que le jeu n'affiche pas lui-même ; il n'y a pas de défaut du mod et rien à corriger. Pour mémoire : sur les 382 originaux achetables, la cape d'héroïsme est la seule à utiliser son modèle d'apparence, partagé avec dix autres capes du jeu ; dans ce jeu, un modèle d'apparence dépend de la race et du sexe du porteur, et peut n'avoir aucune variante pour un personnage donné.

## Suite pour la 1.9.7 : correctif de BUG-025 (objets fabriqués en emplacement rapide)

Le correctif est écrit (un fichier, `src/CustomEnchantmentsBuilder.cs`), non commité, et le mod corrigé est déployé depuis le 7 décembre à 23 h 25. Validé en jeu par l'utilisateur le 7 décembre au soir. Il donne à chaque objet fabriqué par le mod (baguette, rouleau, potion, sceptre) le petit modèle que le jeu affiche sur la ceinture quand l'objet est en emplacement rapide, recopié d'un objet du jeu de même type. Les objets déjà possédés devraient en profiter aussi : d'après `Mod-Moteur`, leur fiche est reconstruite à chaque chargement.

| Test | À faire | Attendu |
| --- | --- | --- |
| W1 | fabriquer ou prendre une baguette, un rouleau et une potion du mod, les placer en emplacement rapide, puis ouvrir et refermer l'inventaire | aucune gêne à l'affichage ; les trois icônes sont correctes dans les emplacements rapides et dans l'inventaire |
| W2 | utiliser la baguette en combat | elle fonctionne comme avant |
| W3 | fabriquer un sceptre métamagique et l'utiliser | il se fabrique et fonctionne comme avant |
| W4 | journal du jeu, après la session | plus aucune ligne `get_BeltItemPrefab`, `m_Charges` ni `Failed to copy vanilla wand template` ; les quatre compteurs critiques à zéro |

| Test | Résultat | Remarque |
| --- | --- | --- |
| W1 | réussi | aucune gêne à l'affichage, les icônes sont correctes ; rien ne change après rechargement de la sauvegarde. Deux baguettes, un rouleau et une potion ont été fabriqués pendant la session, sans échec |
| W2 | réussi | compte rendu de l'utilisateur sans détail |
| W3 | réussi | compte rendu de l'utilisateur sans détail ; au démarrage, le sceptre « Greater (Lvl 1-9) Empower » se crée sans erreur, là où l'erreur `m_Charges` apparaissait |
| W4 | réussi | plus aucune ligne `get_BeltItemPrefab` (22 dans la session précédente), `m_Charges` ni `Failed to copy vanilla wand template` ; les quatre compteurs critiques à zéro ; `[CUSTOM_ENCHANTS]` à 44, soit les seuls messages d'inscription |

Lecture du journal : la seule exception survient à la fermeture du jeu, dans `CameraRig.OnDisable` (code du jeu, aucune frame du mod). Elle figure déjà dans le journal de 22 h 45, donc antérieure au correctif, et sans conséquence : ne pas enquêter.

### Reproduction de l'issue GitHub de NakedGranny (8 décembre 2026)

Signalement reçu sur GitHub : une baguette de Cure Moderate Wounds (niveau de lanceur 3) fabriquée, placée en emplacement rapide, casse le papier-poupée (armes mal orientées, animation figée, réglages visuels inutilisables). Le jeu lit sur chaque objet porté une seconde référence, `m_EquipmentEntity`, que les objets fabriqués laissaient nulle ; le correctif de BUG-025 la recopie depuis un objet du jeu.

| Test | À faire | Résultat |
| --- | --- | --- |
| X1 | fabriquer la baguette décrite et la placer en emplacement rapide ; ouvrir l'inventaire | réussi : papier-poupée normal |
| X2 | ouvrir les réglages visuels du personnage (icône d'engrenage) | réussi : la fenêtre s'ouvre sans anomalie |
| X3 | sauvegarder, revenir au menu principal, recharger | réussi : les personnages s'animent normalement ; deux chargements dans la session |
| X4 | journal | réussi : aucune ligne `get_EquipmentEntity`, `CanChangeColor`, `RemoveItemEquipment`, `AddItemEquipment` ni `get_BeltItemPrefab`, dans le journal d'Unity comme dans celui de ToyBox ; seule l'exception de fermeture connue |

« Tout normal » rapporté par l'utilisateur. Le journal confirme que la baguette « Cure Moderate Wounds (CL:3, SL:2) » a été fabriquée pendant la session. Visual Adjustments 2 n'est pas installé chez l'utilisateur : ce chemin repose sur la même référence, sans test direct.

## Campagne de la 1.9.8 : filtre de source et « Additional Force Damage » (9 décembre 2026)

À jouer avant le tag. Prouvé hors du jeu : préflight au vert (compilation, JSON, validateur à 41 modèles et son test de non-régression) ; composant de Force comparé à son modèle dans le jeu ; textes en quatre langues. Non prouvé, donc à essayer ci-dessous : l'effet en jeu du nouvel enchantement, le filtre dans l'onglet des personnalisés, l'affichage, et le journal.

Le filtre de source se règle dans l'atelier, « Source display » : TTRPG par défaut, puis Owlcat, Owlcat+, Mod, Tout. Deux modèles sont en `Owlcat+` : « Attack and Damage Stat » (111) et « Additional Force Damage » (113). Les tests se jouent dans cet ordre, sur une sauvegarde existante.

| Test | À faire | Attendu |
| --- | --- | --- |
| Y1 | ouvrir l'atelier sur une arme, onglet des enchantements personnalisés ; passer le filtre sur TTRPG, puis Owlcat, puis Mod | ni « Attack and Damage Stat » ni « Additional Force Damage » dans la liste ; sous TTRPG, les modèles habituels sont tous là, par exemple « Additional Elemental Damage » et « Spell DC Bonus » |
| Y2 | passer le filtre sur Owlcat+, puis sur Tout | les deux figurent dans la liste |
| Y3 | sur un objet enchantable, parcourir la liste classique avec chaque filtre | rien ne change par rapport à avant |
| Y4 | filtre sur Owlcat+ : poser « Additional Force Damage +1d6 » sur une arme de mêlée, puis sur une arme à distance, et frapper avec chacune | à chaque coup, 1d6 de dégâts de force en plus dans le journal de combat ; prix : 2 points et 8 000 po |
| Y5 | essayer +3d6, puis +5d6 | 4 points et 32 000 po, puis 6 points et 72 000 po |
| Y6 | infobulle de l'arme enchantée | le nom complet (« … +1d6 ») et la description (« Ajoute 1d6 dégâts de force ») dans la langue du jeu |
| Y7 | retirer « Additional Force Damage » de l'arme | l'arme reprend son nom et son infobulle d'avant, comme pour tout retrait |
| Y8 | poser « Attack and Damage Stat » avec une caractéristique, puis lire l'infobulle | nom composé (« Toucher et dégâts : Force » en français) et description dans la langue du jeu ; 2 points, et un prix d'équivalent +2 qui suit le niveau de l'arme : 8 000 po sur une arme nue, 16 000 po sur une arme +1 |
| Y9 | dans « Physical Attribute Bonus », ouvrir le sélecteur de caractéristique | les noms des caractéristiques sont traduits dans la langue du jeu |
| Y10 | sur une amulette, puis sur un autre objet merveilleux, chercher « Unarmed Agile » | proposé sur l'amulette, sans pénalité d'emplacement ; absent ailleurs |
| Y11 | journal du jeu, après la session | aucune ligne « has no Source » ; les quatre compteurs critiques à zéro |
| Y12 | ouvrir le panneau d'un modèle (002, 109, 111 ou 113), régler un paramètre, presser « Back » | la liste des modèles revient, sans exception dans le journal |

Non essayable en jeu à ce jour : le masquage d'une valeur d'énumération par sa source, aucune donnée ne l'utilisant. Limite connue : un modèle sélectionné avant un changement de filtre garde son panneau tant qu'on ne quitte pas l'onglet.

| Test | Résultat | Remarque |
| --- | --- | --- |
Jouée par l'utilisateur le 9 décembre 2026, session close à 21 h 19 ; journal lu par `Organisateur`.

| Test | Résultat | Remarque |
| --- | --- | --- |
| Y1 | réussi | |
| Y2 | réussi | |
| Y3 | réussi | |
| Y4 | réussi | |
| Y5 | réussi | |
| Y6 | réussi | |
| Y7 | réussi | |
| Y8 | en échec | prix faux : 8 000 po fixes, au lieu d'un équivalent +2 fonction du niveau de l'arme. Défaut commun aux enchantements personnalisés (BUG-029) |
| Y9 | réussi | |
| Y10 | réussi | |
| Y11 | en échec | aucune ligne « has no Source » ; mais cinq `NullReferenceException` dans `CraftingUI.DrawCustomEnchantmentGUI_Content` et trois envois automatiques de rapport, sans rien de visible à l'écran (BUG-028) |
| Y12 | | |

Seconde passe, après les correctifs du 9 décembre 2026 (BUG-028 : sortie propre du panneau par « Back » ; BUG-029 : onze modèles facturés selon le niveau de l'objet, dont les jets de sauvegarde et le bonus de compétence). À rejouer : Y8, Y11 et Y12, plus des points de prix, multiplicateur de coût à 1 et hors majoration éventuelle d'objet merveilleux :

- « Additional Elemental Damage » +1d6 : 2 000 po sur une arme nue, 10 000 po sur une arme +2.
- « Additional Force Damage » +1d6 : 8 000 po sur une arme nue, 16 000 po sur une arme +1.
- « Saving Throw Bonus » +2, sur un objet vierge : 4 000 po pour les trois sauvegardes, 1 332 po pour une seule.
- « Skill Bonus » : quatre valeurs seulement (+5, +10, +15, +20), à 2 500, 10 000, 22 500 et 40 000 po sur un objet vierge.

Jouée par l'utilisateur le 9 décembre 2026, session close à 22 h 22 ; journal lu par `Organisateur`.

| Test | Résultat | Remarque |
| --- | --- | --- |
| Y8 (seconde passe) | réussi | « tout fonctionne » d'après l'utilisateur : les prix suivent le niveau de l'objet |
| Y11 (seconde passe) | en échec | plus aucune exception dans l'onglet des personnalisés ; mais 33 aperçus fabriqués avec `Stat: 1 -> 'Strength'` (BUG-030), et 355 erreurs de formule `SpellMinCasterLevel` plus un échec de fabrication à l'ouverture du panneau de l'enchantement de sorts (BUG-031) |
| Y12 (seconde passe) | réussi | aucune exception de `DrawCustomEnchantmentGUI_Content` dans le journal |

Troisième passe, après le correctif attendu des deux défauts suivants. Les deux sont corrigés dans le code et le préflight passe ; ils ne sont pas testés en jeu. Le tag de la 1.9.8 est posé sur consigne de l'utilisateur (10 décembre 2026) ; cette passe reste à jouer avant la publication.

| Test | À faire | Attendu |
| --- | --- | --- |
| Y13 | ouvrir le panneau de « Saving Throw Bonus », de « Mental Attribute Bonus » et de « Skill Bonus », sans toucher au menu de caractéristique | la valeur proposée est la première de la liste : Fortitude, Intelligence, SkillMobility ; puis poser l'enchantement sans toucher au menu : il agit bien sur cette caractéristique |
| Y14 | ouvrir le panneau de l'enchantement de sorts, choisir un sort, régler les valeurs | aucun ralentissement, et dans le journal aucune erreur `SpellMinCasterLevel` ni `Failed to construct custom blueprint` |
| Y15 | fabriquer un enchantement de sorts (par exemple « Bless Weapon », 3 fois par jour, niveau de lanceur 1), équiper l'objet | le sort apparaît comme aptitude avec ces charges, ce niveau et ce dd ; aucune ligne `[CRITICAL]` ni « Missing » dans le journal ; pas de « [Missing Feature] » sur le personnage. Défaut ancien : par lecture de code, aucun enchantement de sorts n'avait pu être fabriqué depuis le 30 mai 2026 |

| Test | Résultat | Remarque |
| --- | --- | --- |
| Y13 | | |
| Y14 | | |
| Y15 | | |
