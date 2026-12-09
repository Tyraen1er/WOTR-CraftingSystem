# Registre des bugs

Un bug par entrée, identifiant `BUG-NNN` incrémenté ; statut parmi ouvert, routé, corrigé, fermé ; consigner la version du correctif déployé.

Lien vers un message : `https://www.nexusmods.com/pathfinderwrathoftherighteous/mods/1002?tab=posts&comment_id=<id>`. Sources : commentaires Nexus et traqueur de bugs, lus les 04 et 05/12/2026 ; issues GitHub, suivies seulement à la demande de l'utilisateur ; historique Git (dernier tag publié : 1.9.6, 05/12/2026 ; la 1.9.7 est prête, publication par l'utilisateur) ; comptes rendus des nids ; campagne de tests en jeu du 05/12/2026 (`tests/RegressionCampaign_1.9.5_to_unreleased.md`, tableau « Résultats »). Sauf mention contraire, les analyses citées sont des lectures de code, sans reproduction en jeu.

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

## Bugs fermés

### BUG-025 — Baguette fabriquée : icône de vêtement, surtout en slot rapide

- Signalé le 07/12/2026 sur Nexus par un joueur (commentaire collé par l'utilisateur ; identifiant à relever à la prochaine relecture).
- Symptôme : image de vêtement sur une baguette fabriquée, surtout en emplacement rapide ; le joueur, sur 1.9.6, baguettes fabriquées en 1.9.5 ; une fabrication neuve s'était montrée conforme chez l'utilisateur.
- Causes établies le 07/12/2026 dans le journal de l'utilisateur : `[WAND-BUILD] Failed to copy vanilla wand template: Collection was modified; enumeration operation may not execute` après `Building new wand: Décharge électrique (CL:1, SL:1)`, la baguette étant fabriquée sans le visuel copié du modèle ; et, plus large, aucun objet fabriqué (rouleau, baguette, potion, sceptre) ne recevait `m_BeltItemPrefab`, que le jeu lit pour chaque objet en emplacement rapide (`UnitViewHandsEquipment.UpdateBeltPrefabs`) : 22 exceptions de référence nulle et trois envois automatiques de rapport à chaque ouverture d'inventaire, sans plantage. Antérieur au correctif de BUG-026 (journal de 19 h 06, déploiement à 20 h 11).
- Correctif : `Fabrique-Blueprints`, un seul fichier ; les références visuelles manquantes sont recopiées depuis un objet du jeu. Validé en jeu par l'utilisateur le 07/12/2026 au soir : journal propre, plus d'exception en emplacement rapide.
- Statut : corrigé en 1.9.7, validé en jeu.

### BUG-026 — Accessoires « vierges » : pouvoirs de l'original conservés

- Signalé le 07/12/2026 sur Nexus par un joueur (commentaire collé par l'utilisateur ; identifiant à relever à la prochaine relecture). Symptôme : des accessoires achetés comme vierges (« <original> (Blank) », 50 po) conféraient des pouvoirs de l'original ; exemple sûr : « Crushing Presence (Blank) » donnait « Crushing Presence » trois fois par jour. GUID fourni : c00984401a15a3ecf81c7fa1b95ae2fa.
- Cause confirmée (`Fabrique-Blueprints`, 07/12/2026) : le clone (`src/ItemScanner.cs`) ne vidait que les enchantements ; la vidange des composants était inopérante (champ cherché là où le jeu a une propriété) et les capacités de l'objet (`m_Ability`, `m_ActivatableAbility`) n'étaient jamais vidées. Ampleur : 65 des 379 originaux conféraient un pouvoir au clone (55 par capacité utilisable, 3 par capacité activable, 7 par composant) ; liste dans `WOTR-code/blueprints-vanilla/accessories_report.md`, régénérable par `extract_blueprints.py --scan-accessories`.
- Correctif et décisions de l'utilisateur du 07/12 : le clone vierge ne garde que la restriction de contenu téléchargeable (8 originaux) ; celles de classe, d'alignement, de personnage principal et de caractéristique sont retirées (26 originaux) ; tout champ attendu introuvable produit une erreur `[CUSTOM_ENCHANTS]` dans `src/ItemScanner.cs` et `src/CustomItemBuilder.cs`. Prévol PASS.
- Validé en jeu par l'utilisateur le 07/12/2026 (V1 à V6, V9, V10 réussis ; V7 et V8 non testés, jugés redondants).
- À annoncer en note de version : les accessoires vierges déjà possédés perdent leurs pouvoirs et leurs restrictions au chargement de la sauvegarde.
- Réponse préparée le 08/12/2026 et remise à l'utilisateur pour publication.
- Statut : corrigé en 1.9.7, validé en jeu.

### BUG-027 — Issue GitHub #8 : animation du personnage figée, armes désorientées

- Issue GitHub #8 de NakedGranny, « This mod causes character animation freezes and equipment orientation bugs », ouverte le 02/10/2026, restée sans réponse ; transmise par l'utilisateur le 08/12/2026. Entrée liée à BUG-025 : même cause, symptômes plus graves.
- Symptôme du signalant : avec une baguette de Cure Moderate Wounds (niveau de lanceur 3) fabriquée par le mod et placée en emplacement rapide, le papier-poupée de l'inventaire reste cassé tant qu'elle est équipée : armes mal orientées, animation figée, réglages visuels inutilisables (il joue avec Visual Adjustments 2).
- Causes : les deux références nulles de son journal sur la baguette fabriquée, `get_BeltItemPrefab` (celle de BUG-025) et `get_EquipmentEntity`, cette dernière lue par l'icône d'engrenage des réglages visuels et par Visual Adjustments. Dans le journal de l'utilisateur du 07/12 (build d'avant correctif), la même exception `get_EquipmentEntity` au chargement d'une zone (`UnitEntityView.AddItemEquipment`) interrompt l'attachement du personnage à la scène, d'où la pose figée.
- Correctif : celui de BUG-025 recopie aussi ce second champ depuis un objet du jeu ; sur le build de la 1.9.7, même sauvegarde et rechargement compris, plus aucune des deux exceptions. Reproduction exacte du signalant jouée par l'utilisateur le 08/12/2026 (tests X1 à X4 de la campagne) : rien d'anormal, journal propre dans Unity comme dans ToyBox. Son analyse était juste.
- Réponse préparée : `content/github-issue-8-reply-en.md`, à valider par l'utilisateur ; publication restée à sa main.
- Statut : corrigé en 1.9.7, validé en jeu.

### BUG-001 — Baguette fabriquée : pas de Spellstrike

- Signalé le 04/12/2026 par tommas666 (#181104327).
- Symptôme : la baguette lance le sort sans le transmettre à l'arme ; le même sort lancé par emplacement déclenche Spellstrike.
- Correction retenue : le retrait du correctif proposé par le signalant (postfix sur le getter `AbilityData.Spellbook`), qui n'agissait pas sur la décision de Spellstrike et consommait des emplacements ; aucun patch du mod ne touche plus ce getter. La baguette fabriquée est construite comme une baguette du jeu, qui ne consomme aucun emplacement.
- Validé en jeu par l'utilisateur le 05/12/2026 sur trois points : Spellstrike déclenché par une attaque à l'arme, aucun emplacement consommé, baguette utilisable sans emplacement libre.
- Remerciement au signalant à formuler avec l'utilisateur pour la note de version : il avait proposé un correctif, c'est son retrait qui corrige.
- Statut : corrigé en 1.9.6, validé en jeu.

### BUG-003 — Sceptres métamagiques : effet anonyme posé sur le porteur

- Signalé le 16/08/2026 par MrHildebrand (#173944464), sur 1.9.5.
- Cause et correctif (`Fabrique-Blueprints`, 05/12/2026) : `BuildComplexMetamagicRod` (`src/CustomEnchantmentsBuilder.cs`) clonait par JSON le buff et la capacité modèles sans réaffecter nom, description ni icône ; ces trois champs sont posés explicitement, l'effet portant le nom et la description du sceptre. Validé en jeu le 05/12/2026 (campagne, A8).
- Statut : corrigé en 1.9.6, validé en jeu.

### BUG-004 — Fer froid absent des enchantements proposés à la création

- Signalé le 27/09/2026 par nexusno2000 (#176320077), sur 1.9.5.
- Cause (`Equilibrage`, 05/12/2026) : `Source = Owlcat+` masquée par le filtre de source à `TTRPG` par défaut. Correctif : `Source` → `TTRPG`, `Slots` → `Weapon`, `Categories` → `Material`. Validé en jeu le 05/12/2026 (campagne, A4).
- Statut : corrigé en 1.9.6, validé en jeu.

### BUG-007 — Blocages en tour par tour avec une arme modifiée

- Signalé les 28 et 31/05/2026 par FinaluFlash, confirmé le 02/06/2026 par jack1337 (#170422700) : au début du tour du porteur d'une arme modifiée, le jeu rame et les capacités ne s'affichent plus. Correctif : 4cd67ad et 5b7fd20 (31/05/2026), cache des paramètres de lancer de sort par objet. Non testé en jeu par un joueur.
- Statut : corrigé en 1.9.6, sans retour joueur.

### BUG-023 — « Unarmed Agile » : emplacement, description, infobulle

- Signalé le 05/12/2026 par l'utilisateur en campagne (A7) : proposé sur tous les objets merveilleux avec une description « TODO ». Corrigé (emplacement réservé à l'amulette, description en quatre langues, infobulle) et validé en jeu le 05/12/2026. Reste proposé ailleurs avec la pénalité d'emplacement de +50 % : système prévu. Mineur et incertain, à la demande de l'utilisateur.
- Statut : corrigé en 1.9.6, validé en jeu.

### BUG-005 — Objet équipé absent de la fenêtre de fabrication

Yelso, 05/07/2026 (#171850034). Décision de l'utilisateur du 05/12/2026 : documentation seule. Cause : la fenêtre de butin du jeu ne liste que l'inventaire partagé. Constaté en jeu le 05/12/2026 (A3). Parade documentée : déséquiper, déposer, puis enchanter. Statut : fermé.

### BUG-008 — Vorpal tue aussi le porteur de l'arme

FinaluFlash, 26/05/2026 (#170156882). Statut : corrigé en 1.9.1 (de032ae).

### BUG-009 — Enchantement personnalisé refusé (« Invalid Formula (cost -1) »)

Signalé le 19/05/2026 par Vonbek777 (#169840340). Analyse (`Equilibrage`, 05/12/2026) : aucune formule livrée ne peut produire le défaut ; formule personnelle probable, invérifiable sans le modèle du signalant. Prévention : validateur étendu (`tests/test_validate_enchantment_formulas.py`). Statut : fermé.

### BUG-010 — Objet refusé sans explication, payé sans effet

Signalé les 16 et 17/05/2026 par abi (#169713941). Non reproduit (A7, 05/12/2026) ; son second point est devenu BUG-023. Mineur et incertain, à la demande de l'utilisateur. Statut : fermé, non reproduit.

### BUG-011 — Pas d'accès au service en acte 4

Agarity, 04/05/2026 (#169154318). Présent dès 1.8.0 d'après l'analyse de `Mod-Moteur` (05/12/2026) ; test du Conteur (A10) non fait, par choix de l'utilisateur. Statut : corrigé en 1.8.0, à confirmer en jeu.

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

Sans identifiant, faute de contenu : trois rapports du traqueur Nexus marqués corrigés (« Magic Deceiver Issue », « Exiting game breaks crafting system on linux », « Crafting doesn't work ») ; hors registre, faute d'ordre : issues GitHub #1 (filtre de recherche, réouverte), #5 (suggestions) et #6 (sorts d'invocation inopérants en 1.9.3, fermée par son signalant), constatées le 08/12/2026.
