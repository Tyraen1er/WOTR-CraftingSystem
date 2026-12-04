# Registre des bugs

Un bug par entrée, identifiant `BUG-NNN` incrémenté ; statut parmi ouvert, routé, corrigé, fermé ; consigner la version du correctif déployé.

Lien vers un message : `https://www.nexusmods.com/pathfinderwrathoftherighteous/mods/1002?tab=posts&comment_id=<id>`. Sources : commentaires Nexus et traqueur de bugs, lus les 04 et 05/12/2026, puis confrontation à l'historique Git (dernier commit lu : c8139ca, 04/12/2026 ; dernier tag : 1.9.5, 30/05/2026). Un bug « routé » a été envoyé, à la demande de l'utilisateur, à l'`inbox.md` du nid indiqué ; sa réponse revient dans l'`inbox.md` de ce nid. Les autres attendent sa validation (`choices.md`).

## Bugs ouverts

Aucun commit du dépôt ne les corrige.

### BUG-001 — Baguette fabriquée : pas de Spellstrike

- Signalé le 04/12/2026 par tommas666 (#181104327).
- Contexte : 1.9.5, Eldritch Scion, don Wand Wielder, baguette de Frigid Touch fabriquée par le mod.
- Symptôme : la baguette lance le sort sans le transmettre à l'arme ; le même sort lancé par emplacement déclenche Spellstrike.
- Piste : correctif Harmony proposé par le signalant (#181110486), postfix sur le getter `AbilityData.Spellbook` renvoyant le grimoire du magus quand l'abilité vient d'une baguette dont le sort figure dans sa liste. Absent de `src/`. Intégration annoncée sur Nexus pour « mid-next week » (#181114314).
- Statut : routé le 05/12/2026 vers `Mod-Moteur`.

### BUG-002 — Renommer un objet ne fonctionne pas

- Signalé le 16/08/2026 dans le traqueur de bugs Nexus (« Renaming doesn't work : Just that. Renaming an item does not work. »), sur 1.9.5, sans détail ni réponse.
- Antécédents dans les commentaires : Gamestreamer, 16/04/2026 (#168336776), sans suite ; IEatYourBurgers, 08/05/2026 (#169333586) : la cause était le réglage « dynamic item naming » de Tabletop Tweaks Base, le renommage fonctionne une fois le réglage désactivé (confirmé par stewartce, #169472651).
- Variante : dkim0001, 30/05/2026 (#170284766), préfixe et suffixe `<null>` dans le nom ; cause externe trouvée par le joueur, Random Reinforcements per Encounter (#170321060).
- Hypothèse pour le rapport d'août : même conflit avec un autre mod renommant les objets ; aucun commit ne traite de ce conflit.
- Statut : routé le 05/12/2026 vers `Mod-Moteur`.

### BUG-003 — Sceptres métamagiques : effet anonyme posé sur le porteur

- Signalé le 16/08/2026 par MrHildebrand (#173944464), sur 1.9.5.
- Symptôme : l'effet `Rod_c2af` s'ajoute au personnage comme effet sans nom ni icône et casse les animations d'inventaire ; le retirer avec ToyBox ou déséquiper le sceptre rétablit les animations.
- Piste : `Rod_` est le préfixe des sceptres générés à la demande (`src/CustomEnchantmentsBuilder.cs`, `Rod_{guid}`). Tous les commits sur les sceptres précèdent le tag 1.9.5 ; le BUG-018, défaut proche, avait été corrigé en 1.8.5, d'où le « still » du signalant.
- Statut : routé le 05/12/2026 vers `Fabrique-Blueprints`.

### BUG-004 — Fer froid absent des enchantements proposés à la création

- Signalé le 27/09/2026 par nexusno2000 (#176320077), sur 1.9.5 : pour obtenir une arme en fer froid, il faut partir d'une arme existante et la confier à Garms.
- Piste : `Enchantments.csv`, ligne `ColdIronWeaponEnchantment` : `internType` à `Weapon` mais `Slots` à `Armor`, alors que `AdamantineWeaponEnchantment` porte `Weapon` dans les deux colonnes. Le fichier n'a pas changé depuis le 24/05/2026 (1fee3b9).
- Statut : routé le 05/12/2026 vers `Equilibrage` (donnée) ; à rerouter vers `Fabrique-Blueprints` si la cause est dans le code de filtrage.

### BUG-005 — Objet équipé absent de la fenêtre de fabrication

- Signalé le 05/07/2026 par Yelso (#171850034), sur 1.9.5 : un anneau unique équipé n'apparaît pas dans la fenêtre.
- Réponse d'un joueur (Boots51magee, #171871160) : déséquiper l'objet avant de le confier à Garms. Aucune réponse de l'auteur, aucune indication en jeu, aucun commit sur le sujet.
- Statut : routé le 05/12/2026 vers `Atelier-interface`.

### BUG-006 — Rouleaux fabriqués : copie impossible dans le grimoire

- Signalé le 21/06/2026 par Kimoshi (#171252875), sur 1.9.5, sans réponse.
- Symptôme : un rouleau créé par le mod ne peut pas être copié dans un grimoire. Aucun commit sur les rouleaux depuis le 09/05/2026 (dd17044).
- Statut : routé le 05/12/2026 vers `Mod-Moteur`.

## Bugs routés, à confirmer

Des commits postérieurs au signalement touchent le même code sans que l'on puisse conclure. Routés le 05/12/2026 avec la consigne de reproduire sur 1.9.5 avant tout travail.

### BUG-009 — Enchantement personnalisé refusé (« Invalid Formula (cost -1) »)

- Signalé le 19/05/2026 par Vonbek777 (#169840340), sans réponse.
- Symptôme : dans l'onglet des enchantements personnalisés, la sélection affiche « +-1 Service Cost 3000 GP / ~3d Invalid Formula (cost -1) » et le bouton de validation reste grisé.
- Vérification Git : le message reste le comportement prévu pour une formule de coût invalide (`src/CraftingUI.cs`, clé `ui_err_invalid_formula`). Depuis le 30/05/2026 (b1b7b70, sortie en 1.9.4), les formules livrées sont vérifiées avant compilation. Le défaut visait-il une formule livrée ou une formule personnelle ? Inconnu.
- Statut : routé le 05/12/2026 vers `Equilibrage`, à confirmer sur 1.9.5.

### BUG-010 — Objet refusé sans explication, payé sans effet

- Signalé les 16 et 17/05/2026 par abi (#169713941, #169740407).
- Symptôme : avec des « Engraved Lucky Bracers », l'enchantement existant n'est pas détecté, le poids vaut 0, Garms encaisse et l'objet ne change pas ; d'autres brassards s'enchantent normalement.
- Autre point signalé : « Unarmed Agile » est proposé avec l'emplacement « Weapon » sur des brassards.
- Vérification Git : 4ddc112 (28/05/2026, sortie en 1.9.2) reprend le préchargement et la persistance des enchantements des accessoires. Le signalant ne s'en est plus plaint, sans confirmer non plus.
- Statut : routé le 05/12/2026 vers `Atelier-interface`, à confirmer sur 1.9.5.

## Corrigés dans le dépôt, non publiés

Correctifs postérieurs au tag 1.9.5 : les joueurs ne les ont pas reçus. Sans destinataire : ils se ferment par une publication ou par un test en jeu.

### BUG-007 — Blocages en tour par tour avec une arme modifiée

- Signalé les 28 et 31/05/2026 par FinaluFlash (#170212439, #170328035), sur 1.8.5 puis 1.9.x ; confirmé le 02/06/2026 par jack1337 (#170422700), sur 1.9.5.
- Symptôme : au début du tour du porteur d'une arme portant plusieurs modificateurs, le jeu rame fortement et les capacités ne s'affichent plus ; rien en temps réel. Contexte commun : personnages cumulant plusieurs classes et très gros grimoires.
- Correctif : 4cd67ad puis 5b7fd20 (31/05/2026), cache des paramètres de lancer de sort par objet dans `src/SpellcastingPatches.cs`. Non testé en jeu par un joueur à ce jour.
- Statut : corrigé, non publié.

### BUG-011 — Pas d'accès au service en acte 4

- Signalé le 04/05/2026 par Agarity (#169154318) : le PNJ de la tour des mages n'offre pas l'option. Réponse de l'auteur (#169184996) : accès par PNJ prévu pour une version suivante. Contournement : touche rapide.
- Correctif vraisemblable : dff3624 (01/06/2026), affichage conditionnel des options du Conteur dans `src/DialogActions.cs`, hub de l'acte 4 compris. Non confirmé en jeu.
- Statut : corrigé, non publié, à confirmer.

## Bugs fermés

### BUG-008 — Vorpal tue aussi le porteur de l'arme

FinaluFlash, 26/05/2026 (#170156882), sur 1.8.5. Statut : corrigé en 1.9.1 (de032ae, 27/05/2026 : blocage de la mise à mort du porteur par Vorpal).

### BUG-012 — Fenêtre plus grande que l'écran sous Windows à 250 %

nerv1111, 18/04/2026 (#168442673) : bouton des réglages hors écran. Statut : fermé. La refonte de la mise à l'échelle de l'interface sortie en 1.9.0 (07ab953, 631c042, 1fee3b9, du 23 au 24/05/2026) vise ce défaut ; un réglage d'échelle existe dans UMM (Boots51magee, #169788263). Sans retour joueur.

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

marcellodpp, 06/05/2026 (#169282826). Statut : corrigé en 1.8.0 d'après l'auteur (#169288160), sans commit identifiable.

### BUG-022 — Aucune option d'enchantement proposée

toast50 et Gamestreamer, 16/04/2026 (#168331472, #168335732). Statut : corrigé en 1.1 (738b26c).

Sans identifiant, faute de contenu : trois rapports du traqueur Nexus marqués corrigés — « Magic Deceiver Issue » (1.8.5, 24/05/2026), « Exiting game breaks crafting system on linux » (1.8.5, 12/05/2026), « Crafting doesn't work » (1.7, 10/05/2026).
