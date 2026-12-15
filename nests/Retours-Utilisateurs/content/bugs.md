# Registre des bugs

Un bug par entrée, identifiant `BUG-NNN` incrémenté ; statut parmi ouvert, routé, corrigé, fermé ; consigner la version du correctif déployé.

Lien vers un message : `https://www.nexusmods.com/pathfinderwrathoftherighteous/mods/1002?tab=posts&comment_id=<id>`. Sources : commentaires Nexus et traqueur de bugs, lus les 04 et 05/12/2026 ; issues GitHub, suivies seulement à la demande de l'utilisateur ; historique Git (tags 1.9.6 le 05/12, 1.9.7 le 08/12, 1.9.8 le 10/12 ; la publication Nexus de chaque version revient à l'utilisateur) ; comptes rendus des nids ; campagnes de tests en jeu (`tests/RegressionCampaign_1.9.5_to_unreleased.md`). Sauf mention contraire, les analyses citées sont des lectures de code, sans reproduction en jeu.

## Bugs ouverts

### BUG-002 — Renommer un objet ne fonctionne pas

- Signalé le 16/08/2026 dans le traqueur de bugs Nexus (« Renaming doesn't work : Just that. Renaming an item does not work. »), sur 1.9.5, sans détail ni réponse.
- Antécédents dans les commentaires : Gamestreamer, 16/04/2026 (#168336776), sans suite ; IEatYourBurgers, 08/05/2026 (#169333586) : la cause était le réglage « Dynamic Item Naming » de Tabletop Tweaks Base (groupe « UI Tweaks »), le renommage fonctionne une fois le réglage désactivé (confirmé par stewartce, #169472651).
- Variante : dkim0001, 30/05/2026 (#170284766), préfixe et suffixe `<null>` dans le nom ; cause externe trouvée par le joueur, Random Reinforcements per Encounter (#170321060).
- Analyse d'`Atelier-interface` (05/12/2026) : le nom choisi est appliqué par un patch sur le nom de l'objet (`src/NamingItem.cs`, `NamePostfix`) ; Tabletop Tweaks Base réécrit ce même nom d'après les enchantements des armes et armures, donc l'écrase. La parade est cohérente avec le code et rapportée efficace par des joueurs, non testée. Détail : `../Atelier-interface/documentation.md`.
- Statut : routé le 05/12/2026 vers `Mod-Moteur`.

### BUG-006 — Rouleaux fabriqués : copie impossible dans le grimoire

- Signalé le 21/06/2026 par Kimoshi (#171252875), sur 1.9.5, sans réponse.
- Symptôme : un rouleau créé par le mod ne peut pas être copié dans un grimoire. Aucun commit sur les rouleaux depuis le 09/05/2026 (dd17044).
- Statut : routé le 05/12/2026 vers `Mod-Moteur`.

### BUG-024 — Descriptions générées jamais posées (soupçon)

- Soupçon déductif, transmis le 05/12/2026 par `Fabrique-Blueprints` via `Organisateur` ; antérieur aux travaux en cours.
- La description générée d'un buff, d'un don ou d'une capacité ne serait jamais posée : la recherche du champ passerait par le type dérivé.
- À vérifier plutôt qu'à corriger ; aucune reproduction, aucun signalement joueur.
- Statut : ouvert (soupçon, à vérifier).

## Corrigés en 1.9.8, en attente de validation ou de publication

### BUG-030 — Valeur par défaut hors liste dans les sélecteurs

- Trouvé le 09/12/2026 par l'utilisateur en campagne de la 1.9.8 (journal de la session close à 22 h 22). Bloquait le tag.
- Symptôme : la valeur par défaut d'un sélecteur sans valeur déclarée est « Strength », hors de sa liste, dans « Saving Throw Bonus », « Mental Attribute Bonus » et « Skill Bonus ». Plus grave que l'affichage : l'aperçu, donc l'enchantement posé, est bâti sur cette valeur ; un joueur qui n'ouvre pas le menu obtient un bonus sur Strength.
- Cause : le « choix intelligent du défaut » de l'interface est inatteignable. Portée plus large que les trois modèles : tout sélecteur sans valeur déclarée.
- Correctif : `Atelier-interface`, 51d70d1 (09/12) : la première valeur valide de la liste devient le défaut. Commité, poussé ; non testé en jeu.
- Statut : corrigé en 1.9.8, à confirmer en jeu.

### BUG-031 — Enchantement de sorts : plus aucun n'a été fabriqué depuis la 1.9.4

- Trouvé le 09/12/2026 par le journal de l'utilisateur, seconde passe de la campagne de la 1.9.8 (355 erreurs de formule `SpellMinCasterLevel` à l'ouverture du panneau, échec de fabrication de l'aperçu, remplacé par un blueprint de remplacement). Bloquait le tag.
- Deux causes, toutes deux corrigées : l'interface ouvrait le panneau sans sort (`Atelier-interface`) ; et le constructeur ne parvenait pas à fabriquer l'enchantement (`Fabrique-Blueprints`, 34b9b94 du 10/12 : « build the spellcasting enchantment again »).
- Ancienneté établie par l'historique : les paramètres du modèle 013 n'ont pas de champ cible depuis le commit 6c354af du 30/05/2026, donc, par lecture de code, aucun enchantement de sorts n'a été fabriqué depuis la 1.9.4 — la fonctionnalité « Spells on Equipment » est donc muette dans les versions publiées de la 1.9.4 à la 1.9.7.
- À confirmer en jeu par l'utilisateur (test Y15) avant d'annoncer le correctif.
- Statut : corrigé en 1.9.8, à confirmer en jeu.

## Bugs fermés

### BUG-028 — Exceptions dans l'onglet des enchantements personnalisés

- Trouvé le 09/12/2026 par l'utilisateur en campagne de la 1.9.8 : cinq `NullReferenceException` dans `CraftingUI.DrawCustomEnchantmentGUI_Content` après des aperçus et une pose d'enchantement, rien de visible à l'écran ; signature absente des journaux antérieurs.
- Correctif : 7233fec (09/12), quitter proprement le panneau par « Back » ; avec ea4c9b1, la journalisation des membres de réflexion introuvables. Confirmé en jeu par l'utilisateur le 09/12.
- Statut : corrigé en 1.9.8, validé en jeu.

### BUG-029 — Prix des enchantements personnalisés : niveau d'altération ignoré

- Trouvé le 09/12/2026 par l'utilisateur en campagne de la 1.9.8 : « Attack and Damage Stat » facturé 8 000 po fixes au lieu d'un équivalent +2 ; tous les modèles à prix fixe concernés.
- Correctifs : 92eae59 (facturation selon le niveau d'altération de l'objet), 544da76 (lecture des remplacements d'énumération virtuelle), c951e65 (prix des modèles de jets de sauvegarde et de compétence selon le niveau). Confirmé en jeu par l'utilisateur le 09/12.
- Statut : corrigé en 1.9.8, validé en jeu.

### BUG-025 — Baguette fabriquée : icône de vêtement, surtout en slot rapide

- Signalé le 07/12/2026 sur Nexus par un joueur (identifiant à relever à la prochaine relecture).
- Causes établies le 07/12/2026 dans le journal de l'utilisateur : `[WAND-BUILD] Failed to copy vanilla wand template` (baguette fabriquée sans le visuel copié du modèle) ; et aucun objet fabriqué ne recevait `m_BeltItemPrefab`, lu par le jeu pour chaque objet en emplacement rapide.
- Correctif : `Fabrique-Blueprints`, 5739f37 (08/12) : les références visuelles manquantes sont recopiées depuis un objet du jeu. Validé en jeu par l'utilisateur le 07/12 au soir.
- Statut : corrigé en 1.9.7, validé en jeu.

### BUG-026 — Accessoires « vierges » : pouvoirs de l'original conservés

- Signalé le 07/12/2026 sur Nexus par un joueur (identifiant à relever à la prochaine relecture). Exemple sûr : « Crushing Presence (Blank) » donnait « Crushing Presence » trois fois par jour.
- Cause confirmée (`Fabrique-Blueprints`) : le clone ne vidait que les enchantements ; capacités et composants passaient (65 des 379 originaux concernés). Correctif : 4bc0be1 (08/12), avec les décisions de l'utilisateur : seules les restrictions de contenu téléchargeable sont conservées. Validé en jeu les 07 et 08/12.
- Réponse au signalant préparée le 08/12/2026 et remise à l'utilisateur. À annoncer en note de version : les accessoires vierges déjà possédés perdent leurs pouvoirs et restrictions au chargement.
- Statut : corrigé en 1.9.7, validé en jeu.

### BUG-027 — Issue GitHub #8 : animation du personnage figée, armes désorientées

- Issue GitHub #8 de NakedGranny, ouverte le 02/10/2026, transmise par l'utilisateur le 08/12/2026. Même cause que BUG-025 (`m_BeltItemPrefab`), avec une seconde référence nulle (`m_EquipmentEntity`) qui interrompt l'attachement du personnage à la scène.
- Correctif : celui de BUG-025 (5739f37). Reproduction exacte du signalant validée par l'utilisateur le 08/12 (X1 à X4). Son analyse était juste.
- Réponse préparée : `content/github-issue-8-reply-en.md`, à valider par l'utilisateur.
- Statut : corrigé en 1.9.7, validé en jeu.

### BUG-001 — Baguette fabriquée : pas de Spellstrike

- Signalé le 04/12/2026 par tommas666 (#181104327).
- Correction retenue : le retrait du correctif proposé par le signalant, qui n'agissait pas sur la décision de Spellstrike et consommait des emplacements. Validé en jeu par l'utilisateur le 05/12/2026 sur trois points.
- Remerciement au signalant à formuler avec l'utilisateur pour la note de version.
- Statut : corrigé en 1.9.6, validé en jeu.

### BUG-003 — Sceptres métamagiques : effet anonyme posé sur le porteur

- Signalé le 16/08/2026 par MrHildebrand (#173944464), sur 1.9.5.
- Cause et correctif (`Fabrique-Blueprints`, 05/12/2026) : nom, description et icône posés explicitement sur le buff et la capacité clonés. Validé en jeu le 05/12/2026 (A8).
- Statut : corrigé en 1.9.6, validé en jeu.

### BUG-004 — Fer froid absent des enchantements proposés à la création

- Signalé le 27/09/2026 par nexusno2000 (#176320077), sur 1.9.5.
- Cause (`Equilibrage`, 05/12/2026) : `Source = Owlcat+` masquée par le filtre de source à `TTRPG` par défaut. Correctif : `Source` → `TTRPG`, `Slots` → `Weapon`, `Categories` → `Material`. Validé en jeu le 05/12/2026 (A4).
- Statut : corrigé en 1.9.6, validé en jeu.

### BUG-007 — Blocages en tour par tour avec une arme modifiée

- Signalé les 28 et 31/05/2026 par FinaluFlash, confirmé le 02/06/2026 par jack1337 (#170422700). Correctif : 4cd67ad et 5b7fd20 (31/05), cache des paramètres de lancer de sort par objet. Non testé en jeu par un joueur.
- Statut : corrigé en 1.9.6, sans retour joueur.

### BUG-023 — « Unarmed Agile » : emplacement, description, infobulle

- Signalé le 05/12/2026 par l'utilisateur en campagne (A7). Corrigé (emplacement réservé à l'amulette, description en quatre langues, infobulle) et validé en jeu le 05/12/2026. Mineur et incertain, à la demande de l'utilisateur.
- Statut : corrigé en 1.9.6, validé en jeu.

### BUG-005 — Objet équipé absent de la fenêtre de fabrication

Yelso, 05/07/2026 (#171850034). Décision de l'utilisateur du 05/12/2026 : documentation seule. Cause : la fenêtre de butin du jeu ne liste que l'inventaire partagé. Constaté en jeu le 05/12/2026 (A3). Parade documentée : déséquiper, déposer, puis enchanter. Statut : fermé.

### BUG-008 — Vorpal tue aussi le porteur de l'arme

FinaluFlash, 26/05/2026 (#170156882). Statut : corrigé en 1.9.1 (de032ae).

### BUG-009 — Enchantement personnalisé refusé (« Invalid Formula (cost -1) »)

Signalé le 19/05/2026 par Vonbek777 (#169840340). Analyse (`Equilibrage`) : aucune formule livrée ne peut produire le défaut ; formule personnelle probable. Prévention : validateur étendu. Statut : fermé.

### BUG-010 — Objet refusé sans explication, payé sans effet

Signalé les 16 et 17/05/2026 par abi (#169713941). Non reproduit (A7, 05/12) ; son second point est devenu BUG-023. Mineur et incertain. Statut : fermé, non reproduit.

### BUG-011 — Pas d'accès au service en acte 4

Agarity, 04/05/2026 (#169154318). Présent dès 1.8.0 d'après l'analyse de `Mod-Moteur` (05/12) ; test du Conteur (A10) non fait, par choix de l'utilisateur ; rectificatif de `Mod-Moteur` du 09/12 : A10 n'a jamais été passé. Statut : corrigé en 1.8.0, non confirmé en jeu.

### BUG-012 — Fenêtre plus grande que l'écran sous Windows à 250 %

nerv1111, 18/04/2026 (#168442673). Refonte de la mise à l'échelle sortie en 1.9.0 ; le cas à 250 % n'a pas été reproduit. Statut : fermé, sans retour joueur.

### BUG-013 — Save de 1.8.5 illisible après mise à jour

FinaluFlash, 26 et 28/05/2026 (#170156882). Statut : corrigé en 1.9.1 puis 1.9.2.

### BUG-014 — ModFinder affiche une version obsolète

Kimoshi, 27/04/2026 (#168836354). Statut : corrigé en 1.7 (362a28d).

### BUG-015 — Boutiques de PNJ impossibles à ouvrir depuis 1.9.3

abi, 30/05/2026 (#170308055). Statut : corrigé en 1.9.5 (eae9755).

### BUG-016 — Sorts manquants des grimoires de clerc et de shaman

notfree25 et Sanger1918, du 15 au 28/05/2026 (#169644746). Statut : corrigé dès 1.8.6 d'après l'auteur.

### BUG-017 — Save illisible avec une baguette de soins fabriquée

notfree25, 09/05/2026 (#169383059). Statut : corrigé en 1.8.5 (dd17044).

### BUG-018 — Sceptres fabriqués nommés « Greater None Rod », description `<null>`

Korvenb, 09/05/2026 (#169390580). Statut : corrigé en 1.8.5 (d3d9dd1).

### BUG-019 — Enchantement de boucliers inefficace

Boots51magee, 07/05/2026 (#169301888). Statut : corrigé en 1.8.2.

### BUG-020 — « Gnome Hooked Hammer » absent de l'atelier d'armes

marcellodpp, 07/05/2026 (#169308332). Statut : corrigé en 1.8.2 (8eb4dfd).

### BUG-021 — Touche du menu d'enchantement (IMGUI) impossible à définir

marcellodpp, 06/05/2026 (#169282826). Statut : corrigé en 1.8.0 d'après l'auteur ; vérifié en jeu le 05/12/2026 (A1).

### BUG-022 — Aucune option d'enchantement proposée

toast50 et Gamestreamer, 16/04/2026 (#168331472, #168335732). Statut : corrigé en 1.1 (738b26c).

Sans identifiant, faute de contenu : trois rapports du traqueur Nexus marqués corrigés (« Magic Deceiver Issue », « Exiting game breaks crafting system on linux », « Crafting doesn't work ») ; hors registre, faute d'ordre : issues GitHub #1, #5 et #6, constatées le 08/12/2026.
