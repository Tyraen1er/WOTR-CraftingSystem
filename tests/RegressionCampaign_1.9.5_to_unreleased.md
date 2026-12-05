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

Suites données le 5 décembre 2026 : « Unarmed Agile » routé à `Equilibrage` (classement dans `Enchantments.csv`) et à `Redaction` (description) ; effets de bord de BUG-001 routés à `Mod-Moteur`.
