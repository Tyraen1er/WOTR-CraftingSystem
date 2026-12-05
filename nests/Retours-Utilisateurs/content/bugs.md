# Registre des bugs

Un bug par entrée, identifiant `BUG-NNN` incrémenté ; statut parmi ouvert, routé, corrigé, fermé ; consigner la version du correctif déployé.

Lien vers un message : `https://www.nexusmods.com/pathfinderwrathoftherighteous/mods/1002?tab=posts&comment_id=<id>`. Sources : commentaires Nexus et traqueur de bugs, lus les 04 et 05/12/2026 ; historique Git (dernier tag : 1.9.5, 30/05/2026) ; comptes rendus des nids ; campagne de tests en jeu du 05/12/2026 (`tests/RegressionCampaign_1.9.5_to_unreleased.md`, tableau « Résultats »). Sauf mention contraire, les analyses citées sont des lectures de code, sans reproduction en jeu.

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

## Corrigés dans le dépôt, non publiés

Correctifs du build en préparation : les joueurs ne les ont pas reçus. Validés en jeu ou non : indiqué par entrée.

### BUG-001 — Baguette fabriquée : pas de Spellstrike

- Signalé le 04/12/2026 par tommas666 (#181104327).
- Contexte : 1.9.5, Eldritch Scion, don Wand Wielder, baguette de Frigid Touch fabriquée par le mod.
- Symptôme : la baguette lance le sort sans le transmettre à l'arme ; le même sort lancé par emplacement déclenche Spellstrike.
- Correction retenue : le retrait du correctif proposé par le signalant (postfix sur le getter `AbilityData.Spellbook`), qui n'agissait pas sur la décision de Spellstrike et consommait des emplacements ; aucun patch du mod ne touche plus ce getter. La baguette fabriquée est construite comme une baguette du jeu, qui ne consomme aucun emplacement.
- Validé en jeu par l'utilisateur le 05/12/2026 sur trois points : Spellstrike déclenché par une attaque à l'arme, aucun emplacement de sort consommé, baguette utilisable sans emplacement libre.
- Annonce Nexus à préparer avec l'utilisateur — le signalant avait proposé ce correctif, c'est son retrait qui corrige — ; publication : la sienne. Détail : `../Mod-Moteur/documentation.md`, « Spellstrike et baguettes fabriquées ».
- Statut : corrigé, validé en jeu, non publié.

### BUG-003 — Sceptres métamagiques : effet anonyme posé sur le porteur

- Signalé le 16/08/2026 par MrHildebrand (#173944464), sur 1.9.5.
- Symptôme : l'effet `Rod_c2af` s'ajoute au personnage comme effet sans nom ni icône et casse les animations d'inventaire ; le retirer avec ToyBox ou déséquiper le sceptre rétablit les animations.
- Cause et correctif (`Fabrique-Blueprints`, 05/12/2026) : `BuildComplexMetamagicRod` (`src/CustomEnchantmentsBuilder.cs`) clonait par JSON le buff et la capacité modèles sans réaffecter nom, description ni icône, que le clonage perd ; ces trois champs sont désormais posés explicitement, le format de GUID `c2af` restant inchangé. L'effet porte le nom et la description du sceptre, par décision de l'utilisateur : rien à attendre de `Redaction`.
- Validé en jeu le 05/12/2026 (campagne, test A8 : effet nommé et icôné, inventaire fluide). Non commité, non publié.
- Statut : corrigé, validé en jeu, non publié.

### BUG-004 — Fer froid absent des enchantements proposés à la création

- Signalé le 27/09/2026 par nexusno2000 (#176320077), sur 1.9.5 : pour obtenir une arme en fer froid, il faut partir d'une arme existante et la confier à Garms.
- Cause (`Equilibrage`, 05/12/2026) : la ligne `ColdIronWeaponEnchantment` de `Enchantments.csv` portait `Source = Owlcat+`, masquée par le filtre de source réglé sur `TTRPG` par défaut ; le code de filtrage n'est pas en cause. La piste initiale (`Slots = Armor`) était un second défaut, réel mais sans effet sur l'affichage : pénalité d'emplacement, étiquette jaune.
- Correctif (`Equilibrage`, 05/12/2026) : `Source` → `TTRPG`, `Slots` → `Weapon`, `Categories` → `Material`, comme les autres matériaux d'arme ; prix inchangé (2 000 po). Parade sur 1.9.5 : régler le filtre de source sur « Owlcat+ » ou « Tout ».
- Validé en jeu le 05/12/2026 (campagne, test A4 : ligne présente avec son étiquette, application et infobulle correctes). Non publié.
- Statut : corrigé, validé en jeu, non publié.

### BUG-007 — Blocages en tour par tour avec une arme modifiée

- Signalé les 28 et 31/05/2026 par FinaluFlash (#170212439, #170328035), sur 1.8.5 puis 1.9.x ; confirmé le 02/06/2026 par jack1337 (#170422700), sur 1.9.5.
- Symptôme : au début du tour du porteur d'une arme portant plusieurs modificateurs, le jeu rame fortement et les capacités ne s'affichent plus ; rien en temps réel. Contexte commun : personnages cumulant plusieurs classes et très gros grimoires.
- Correctif : 4cd67ad puis 5b7fd20 (31/05/2026), cache des paramètres de lancer de sort par objet dans `src/SpellcastingPatches.cs`. Non testé en jeu par un joueur à ce jour.
- Statut : corrigé, non publié.

### BUG-023 — « Unarmed Agile » : emplacement, description, infobulle

- Signalé le 05/12/2026 par l'utilisateur, en campagne de tests (A7) : « Unarmed Agile » proposé sur tous les objets merveilleux — brassards comme ceinture — avec une description « TODO ».
- Corrigé et validé en jeu : emplacement réservé à l'amulette (`Slots` → `Neck` dans `Enchantments.csv`, décision de l'utilisateur) ; description en quatre langues (`Redaction`, clé `desc_UnarmedAgileEnchantment` dans `Localization.json`, lue par `DescriptionManager.cs`), qui s'affiche sur l'enchantement.
- Validé en jeu le 05/12/2026 par l'utilisateur : l'infobulle de l'objet affiche la description (correctif d'`Atelier-interface` dans `src/TooltipPatches.cs`), l'enchantement ayant été posé sur une amulette pour ce test — son offre sur amulette est validée du même coup.
- Il reste proposé sur les autres objets merveilleux, avec la pénalité d'emplacement de +50 % (`Equilibrage`) : système prévu, pas un défaut.
- Mineur et incertain, à la demande de l'utilisateur. Non publié.
- Statut : corrigé, validé en jeu, non publié.

## Bugs fermés

### BUG-005 — Objet équipé absent de la fenêtre de fabrication

Yelso, 05/07/2026 (#171850034), sur 1.9.5. Décision de l'utilisateur du 05/12/2026 : documentation seule. Cause (`Atelier-interface`, lecture du code du mod et du jeu) : l'objet doit être déposé par la fenêtre de butin du jeu, qui ne liste que l'inventaire partagé ; un objet équipé est dans un slot de personnage, donc absent. Aucun filtre du mod n'écarte les objets équipés. Constaté en jeu le 05/12/2026 (campagne, test A3). Parade documentée dans la page Nexus et à reprendre dans la FAQ — déséquiper, déposer, puis enchanter. Détail : `../Atelier-interface/documentation.md`, « De l'inventaire à la sélection ». Statut : fermé.

### BUG-008 — Vorpal tue aussi le porteur de l'arme

FinaluFlash, 26/05/2026 (#170156882), sur 1.8.5. Statut : corrigé en 1.9.1 (de032ae, 27/05/2026 : blocage de la mise à mort du porteur par Vorpal).

### BUG-009 — Enchantement personnalisé refusé (« Invalid Formula (cost -1) »)

- Signalé le 19/05/2026 par Vonbek777 (#169840340), sans réponse.
- Symptôme : sélection affichée « +-1 Service Cost 3000 GP / ~3d Invalid Formula (cost -1) », validation grisée.
- Analyse (`Equilibrage`, 05/12/2026) : aucune formule livrée ne peut produire ce défaut — à 1.8.5, 1.9.5 et HEAD, aucune ne référence de variable inconnue, et la seule formule de coût de 1.8.5 (`Grade * 3 + 3`) ne peut pas donner -1. Le `-1` vient d'une formule qui échoue à l'exécution : une formule personnelle du signalant est l'explication la plus probable, invérifiable sans son modèle. Prévention : `validate_enchantment_formulas.py` contrôle désormais aussi les formules de coût et d'or et la syntaxe acceptée par le jeu (test `tests/test_validate_enchantment_formulas.py`).
- Statut : fermé — rien à corriger dans les fichiers livrés.

### BUG-010 — Objet refusé sans explication, payé sans effet

- Signalé les 16 et 17/05/2026 par abi (#169713941, #169740407).
- Symptôme : avec des « Engraved Lucky Bracers », l'enchantement existant n'est pas détecté, le poids vaut 0, Garms encaisse et l'objet ne change pas.
- Campagne du 05/12/2026 (test A7) : non reproduit sur le build actuel — l'enchantement natif des brassards est reconnu et l'objet change correctement. Le second point du signalement (« Unarmed Agile » proposé avec l'emplacement « Weapon ») est devenu le BUG-023.
- Mineur et incertain, à la demande de l'utilisateur : un seul signalant, une seule tentative de reproduction.
- Statut : fermé, non reproduit.

### BUG-011 — Pas d'accès au service en acte 4

Agarity, 04/05/2026 (#169154318) : le PNJ de la tour des mages n'offre pas l'option ; réponse de l'auteur (#169184996) : prévu pour une version suivante. Analyse de `Mod-Moteur` (05/12/2026) : l'option de l'atelier est injectée dans trois listes de réponses du Conteur depuis le 28/04/2026, donc présente dès 1.8.0, sortie après le signalement ; `dff3624` (01/06, non publié) ne fait que subordonner son affichage aux conditions de la réponse « supplies » du Conteur. Test du Conteur en acte 1 (A10) non fait, par choix de l'utilisateur ; hub de l'acte 4 non testé. Statut : corrigé en 1.8.0, à confirmer en jeu par l'utilisateur.

### BUG-012 — Fenêtre plus grande que l'écran sous Windows à 250 %

nerv1111, 18/04/2026 (#168442673) : bouton des réglages hors écran. La refonte de la mise à l'échelle sortie en 1.9.0 (07ab953, 631c042, 1fee3b9, du 23 au 24/05/2026) vise ce défaut. D'après `Atelier-interface` (05/12/2026) : curseur « Scale Modifier » (défaut 1,00x) et dimensions de la fenêtre, dans le panneau UMM du mod ; le cas à 250 % n'a pas été reproduit. Statut : fermé, sans retour joueur.

### BUG-013 — Save de 1.8.5 illisible après mise à jour

FinaluFlash, 26 et 28/05/2026 (#170156882, #170212439) : chargement bloqué à 49 %. Statut : corrigé en 1.9.1 puis 1.9.2 (de032ae le 27/05, a96dbde et e98e02f le 28/05/2026 : chargement du cache de sorts au démarrage). Le joueur n'a pas donné de nouvelle après le 28/05.

### BUG-014 — ModFinder affiche une version obsolète

Kimoshi, 27/04/2026 (#168836354) : 1.5 détecté au lieu de 1.6.1. Statut : corrigé en 1.7 (362a28d, 27/04/2026, `ModConfig/Info.json`). Sans retour joueur.

### BUG-015 — Boutiques de PNJ impossibles à ouvrir depuis 1.9.3

abi, 30/05/2026 (#170308055). Référence nulle dans `ItemEntityShield.UpdateCachedEnchantments`, appelée par `SpellcastingPatches.TryGetSpellcastingParams`. Statut : corrigé en 1.9.5 (eae9755).

### BUG-016 — Sorts manquants des grimoires de clerc et de shaman

notfree25 et Sanger1918, du 15 au 28/05/2026 (#169644746). Statut : corrigé dès 1.8.6 d'après l'auteur, plus de souci signalé (#170200664).

### BUG-017 — Save illisible avec une baguette de soins fabriquée

notfree25, 09/05/2026 (#169383059). Statut : corrigé en 1.8.5 (dd17044 : GUID des baguettes, rouleaux et potions).

### BUG-018 — Sceptres fabriqués nommés « Greater None Rod », description `<null>`

Korvenb, 09/05/2026 (#169390580). Statut : corrigé en 1.8.5 (d3d9dd1 : nom et description des sceptres créés). À rapprocher de BUG-003.

### BUG-019 — Enchantement de boucliers inefficace

Boots51magee, 07/05/2026 (#169301888) : seuls +1, +3 et +6 proposés, enchantements existants effacés. Statut : corrigé en 1.8.2 (8fd5276, 8eb4dfd).

### BUG-020 — « Gnome Hooked Hammer » absent de l'atelier d'armes

marcellodpp, 07/05/2026 (#169308332). Statut : corrigé en 1.8.2 (8eb4dfd : exception sur le type `GnomeHookedHammerHead` dans `src/ItemScanner.cs`).

### BUG-021 — Touche du menu d'enchantement (IMGUI) impossible à définir

marcellodpp, 06/05/2026 (#169282826). Statut : corrigé en 1.8.0 d'après l'auteur (#169288160), sans commit identifiable ; vérifié en jeu le 05/12/2026 (campagne, test A1).

### BUG-022 — Aucune option d'enchantement proposée

toast50 et Gamestreamer, 16/04/2026 (#168331472, #168335732). Statut : corrigé en 1.1 (738b26c).

Sans identifiant, faute de contenu : trois rapports du traqueur Nexus marqués corrigés — « Magic Deceiver Issue » (1.8.5, 24/05/2026), « Exiting game breaks crafting system on linux » (1.8.5, 12/05/2026), « Crafting doesn't work » (1.7, 10/05/2026).
