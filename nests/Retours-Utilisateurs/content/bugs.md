# Registre des bugs

Un bug par entrée, identifiant `BUG-NNN` incrémenté ; statut parmi ouvert, routé, corrigé, fermé ; consigner la version du correctif déployé.

Lien vers un message : `https://www.nexusmods.com/pathfinderwrathoftherighteous/mods/1002?tab=posts&comment_id=<id>`. Sources : commentaires Nexus et traqueur de bugs, lus les 04 et 05/12/2026 ; historique Git (dernier tag : 1.9.6, 05/12/2026) ; comptes rendus des nids ; campagne de tests en jeu du 05/12/2026 (`tests/RegressionCampaign_1.9.5_to_unreleased.md`, tableau « Résultats »). Sauf mention contraire, les analyses citées sont des lectures de code, sans reproduction en jeu.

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

### BUG-025 — Baguette fabriquée : icône de vêtement, surtout en slot rapide

- Signalé le 07/12/2026 sur Nexus par un joueur (commentaire collé par l'utilisateur ; identifiant à relever à la prochaine relecture).
- Contexte : 1.9.6 installée sur une partie où les baguettes avaient été fabriquées en 1.9.5 puis le mod réinstallé ; Wand of Mirror Image, niveau de lanceur 8. Le joueur se demande si une nouvelle campagne est nécessaire.
- Symptôme : image de vêtement sur la baguette — le joueur l'a vue en la fabriquant et en la mettant à l'inventaire, et précise que le défaut apparaît surtout en slot d'utilisation rapide, selon lui « pour tout le monde ».
- Analyses du 07/12/2026 (lectures de code, rien vu en jeu) :
  - `Fabrique-Blueprints` : l'icône est posée sur le blueprint généré (`GetOrBuildWand`, `src/CustomEnchantmentsBuilder.cs`) ; aucun lien avec BUG-024. Le jeu remplace par `UIIcons.DefaultItemIcon` toute icône lue nulle en inventaire — si « l'image de vêtement » est cette icône par défaut, l'icône lue est nulle. Le slot rapide lit `MechanicSlot.GetIcon()` sans repli : non établi.
  - `Mod-Moteur` : la sauvegarde ne garde de la baguette que l'objet et la référence au blueprint ; celui-ci est reconstruit à chaque chargement par le même code qu'à la fabrication, l'icône venant du sort. Exception : une icône personnalisée choisie par le joueur est stockée sur l'objet et prime. Le code de l'icône n'a pas changé entre 1.9.5 et 1.9.6 : si l'image est fausse, elle l'était déjà avant.
  - Conséquences communes : une nouvelle campagne n'y changerait rien ; baguette ancienne et neuve ont le même aspect. Le test d'une fabrication neuve en 1.9.6 tranche : icône correcte → la cause est ailleurs (icône personnalisée, ou collision de sorts sur les quatre premiers octets du GUID — contrôler le nom de la baguette) ; icône fausse aussi → défaut de fabrication, pour `Fabrique-Blueprints`.
- Test de l'utilisateur du 07/12/2026 : une Wand of Mirror Image CL 8 neuve, fabriquée en 1.9.6, porte l'icône du sort — conforme ; pas de vieilles baguettes disponibles pour comparer. La fabrication actuelle est donc hors de cause, et les pistes restantes sont côté signalement : icône personnalisée (stockée sur l'objet, elle prime), collision de sorts sur les quatre premiers octets du GUID (le nom de la baguette ne serait plus « Wand of Mirror Image »), ou lecture nulle propre à sa configuration — l'emplacement précis du symptôme en jeu restant à cerner, le signalant le situant surtout en slot d'utilisation rapide.
- Demande envoyée au signalant le 07/12/2026 : l'icône fausse ou sa capture, le nom exact et les charges (50) de la baguette, et les lignes utiles de son journal : celles contenant `[WAND-BUILD]`, `[DYNAMIC_ENCHANT]` ou `[CRITICAL]`. Pas de pièce jointe possible sur Nexus : lignes collées en bloc de code, ou journal déposé sur un site de partage de texte avec le lien. Ligne la plus attendue : `[WAND-BUILD] Failed to copy vanilla wand template` (`src/CustomEnchantmentsBuilder.cs:1421`), dont l'échec priverait la baguette du visuel copié depuis le modèle du jeu et expliquerait l'icône par défaut.
- Statut : ouvert, en attente des précisions du signalant.

### BUG-026 — Accessoires « vierges » : pouvoirs de l'original conservés

- Signalé le 07/12/2026 sur Nexus par un joueur (commentaire collé par l'utilisateur ; identifiant à relever à la prochaine relecture).
- Symptôme : des accessoires achetés comme vierges (menu « Create Accessory », nommés « <original> (Blank) », 50 po) conféreraient certains pouvoirs de l'objet original. Exemple sûr selon le signalant : « Crushing Presence (Blank) » donne « Crushing Presence » trois fois par jour ; aussi remarqué, sans noms conservés, sur des bottes, des capes et des casques d'environ 50 po. Le signalant a revendu les objets touchés.
- Élément fourni : GUID « c00984401a15a3ecf81c7fa1b95ae2fa » pour l'exemple ci-dessus.
- Suggestion du signalant : s'inspirer du golem Prestidigipainter (qui donne aux objets l'apparence d'un autre) et partir d'une base très basique plutôt que de cloner l'original.
- Piste initiale de ce nid, à valider : les accessoires vierges sont des clones à l'exécution des originaux (`ModConfig/buyable_accessories.json`) ; si le clonage conserve les composants actifs (capacités, enchantements) en ne changeant que nom et description, les pouvoirs passent avec.
- Arbitrage d'`Organisateur` du 07/12/2026 : `Fabrique-Blueprints` réveillé pour l'enquête (clonage `CustomItemBuilder.cs`, enregistrement `ItemScanner.cs`), par hypothèses : confirmer que le clone conserve ce qui confère le pouvoir, compter les accessoires touchés, corriger dans ses fichiers si la correction ne change rien d'autre pour le joueur ; sinon, options à trancher. `Equilibrage` en réserve (si `buyable_accessories.json` contient des originaux magiques) ; `Mod-Moteur` écarté (les pouvoirs viennent de l'objet cloné, pas des mécaniques de fabrication).
- Conséquences à noter : le mécanisme de clonage date de la 1.9.2, donc le défaut est dans la version sortie ; le correctif viserait une 1.9.7. Et les joueurs qui possèdent déjà ces objets « vierges » dotés de pouvoirs les perdront au chargement de leur sauvegarde : effet recherché, à annoncer dans la note de version pour éviter des signalements en sens inverse.
- Statut : ouvert ; enquête en cours chez `Fabrique-Blueprints`, qui écrira le résultat dans l'`inbox.md` de ce nid.

## Bugs fermés

### BUG-001 — Baguette fabriquée : pas de Spellstrike

- Signalé le 04/12/2026 par tommas666 (#181104327).
- Contexte : 1.9.5, Eldritch Scion, don Wand Wielder, baguette de Frigid Touch fabriquée par le mod.
- Symptôme : la baguette lance le sort sans le transmettre à l'arme ; le même sort lancé par emplacement déclenche Spellstrike.
- Correction retenue : le retrait du correctif proposé par le signalant (postfix sur le getter `AbilityData.Spellbook`), qui n'agissait pas sur la décision de Spellstrike et consommait des emplacements ; aucun patch du mod ne touche plus ce getter. La baguette fabriquée est construite comme une baguette du jeu, qui ne consomme aucun emplacement.
- Validé en jeu par l'utilisateur le 05/12/2026 sur trois points : Spellstrike déclenché par une attaque à l'arme, aucun emplacement de sort consommé, baguette utilisable sans emplacement libre.
- Remerciement au signalant à formuler avec l'utilisateur pour la note de version : il avait proposé un correctif, c'est son retrait qui corrige. Détail : `../Mod-Moteur/documentation.md`, « Spellstrike et baguettes fabriquées ».
- Statut : corrigé en 1.9.6, validé en jeu.

### BUG-003 — Sceptres métamagiques : effet anonyme posé sur le porteur

- Signalé le 16/08/2026 par MrHildebrand (#173944464), sur 1.9.5.
- Symptôme : l'effet `Rod_c2af` s'ajoute au personnage comme effet sans nom ni icône et casse les animations d'inventaire ; le retirer avec ToyBox ou déséquiper le sceptre rétablit les animations.
- Cause et correctif (`Fabrique-Blueprints`, 05/12/2026) : `BuildComplexMetamagicRod` (`src/CustomEnchantmentsBuilder.cs`) clonait par JSON le buff et la capacité modèles sans réaffecter nom, description ni icône, que le clonage perd ; ces trois champs sont désormais posés explicitement, le format de GUID `c2af` restant inchangé. L'effet porte le nom et la description du sceptre, par décision de l'utilisateur : rien à attendre de `Redaction`.
- Validé en jeu le 05/12/2026 (campagne, test A8 : effet nommé et icôné, inventaire fluide).
- Statut : corrigé en 1.9.6, validé en jeu.

### BUG-004 — Fer froid absent des enchantements proposés à la création

- Signalé le 27/09/2026 par nexusno2000 (#176320077), sur 1.9.5 : pour obtenir une arme en fer froid, il faut partir d'une arme existante et la confier à Garms.
- Cause (`Equilibrage`, 05/12/2026) : la ligne `ColdIronWeaponEnchantment` de `Enchantments.csv` portait `Source = Owlcat+`, masquée par le filtre de source réglé sur `TTRPG` par défaut ; le code de filtrage n'est pas en cause. La piste initiale (`Slots = Armor`) était un second défaut, réel mais sans effet sur l'affichage : pénalité d'emplacement, étiquette jaune.
- Correctif (`Equilibrage`, 05/12/2026) : `Source` → `TTRPG`, `Slots` → `Weapon`, `Categories` → `Material`, comme les autres matériaux d'arme ; prix inchangé (2 000 po). Parade sur 1.9.5 : régler le filtre de source sur « Owlcat+ » ou « Tout ».
- Validé en jeu le 05/12/2026 (campagne, test A4 : ligne présente avec son étiquette, application et infobulle correctes).
- Statut : corrigé en 1.9.6, validé en jeu.

### BUG-007 — Blocages en tour par tour avec une arme modifiée

- Signalé les 28 et 31/05/2026 par FinaluFlash (#170212439, #170328035), sur 1.8.5 puis 1.9.x ; confirmé le 02/06/2026 par jack1337 (#170422700), sur 1.9.5.
- Symptôme : au début du tour du porteur d'une arme portant plusieurs modificateurs, le jeu rame fortement et les capacités ne s'affichent plus ; rien en temps réel. Contexte commun : personnages cumulant plusieurs classes et très gros grimoires.
- Correctif : 4cd67ad puis 5b7fd20 (31/05/2026), cache des paramètres de lancer de sort par objet dans `src/SpellcastingPatches.cs`. Non testé en jeu par un joueur à ce jour.
- Statut : corrigé en 1.9.6, sans retour joueur.

### BUG-023 — « Unarmed Agile » : emplacement, description, infobulle

- Signalé le 05/12/2026 par l'utilisateur, en campagne de tests (A7) : « Unarmed Agile » proposé sur tous les objets merveilleux — brassards comme ceinture — avec une description « TODO ».
- Corrigé : emplacement réservé à l'amulette (`Slots` → `Neck` dans `Enchantments.csv`, décision de l'utilisateur) ; description en quatre langues (`Redaction`, clé `desc_UnarmedAgileEnchantment` dans `Localization.json`, lue par `DescriptionManager.cs`).
- Validé en jeu le 05/12/2026 par l'utilisateur : la description s'affiche sur l'enchantement et dans l'infobulle de l'objet (correctif d'`Atelier-interface` dans `src/TooltipPatches.cs`), l'enchantement ayant été posé sur une amulette pour ce test — son offre sur amulette est validée du même coup.
- Il reste proposé sur les autres objets merveilleux, avec la pénalité d'emplacement de +50 % (`Equilibrage`) : système prévu, pas un défaut.
- Mineur et incertain, à la demande de l'utilisateur.
- Statut : corrigé en 1.9.6, validé en jeu.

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

Agarity, 04/05/2026 (#169154318) : le PNJ de la tour des mages n'offre pas l'option ; réponse de l'auteur (#169184996) : prévu pour une version suivante. Analyse de `Mod-Moteur` (05/12/2026) : l'option de l'atelier est injectée dans trois listes de réponses du Conteur depuis le 28/04/2026, donc présente dès 1.8.0, sortie après le signalement ; `dff3624` (01/06) ne fait que subordonner son affichage aux conditions de la réponse « supplies » du Conteur. Test du Conteur en acte 1 (A10) non fait, par choix de l'utilisateur ; hub de l'acte 4 non testé. Statut : corrigé en 1.8.0, à confirmer en jeu par l'utilisateur.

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
