# Rapport de faisabilité — poids des armures enchantées mithral

Demande de l'utilisateur du 9 décembre 2026 : quand l'enchantement mithral est posé sur une armure, diviser le poids de l'objet par deux ; le poids revient à la normale quand l'enchantement est retiré.

Établi par lecture du code du jeu (`WOTR-code/`), des blueprints et du mod. Rien n'a été testé en jeu.

## Verdict

Faisable, et la souplesse demandée est naturelle : le poids se calcule à chaque lecture, rien ne s'écrit en sauvegarde. Cela relève d'un petit patch C# chez `Mod-Moteur`, qui étend un postfix existant sur `ItemEntity.TotalWeight`. Un complément d'affichage relève d'`Atelier-interface`. La donnée seule ne peut pas le faire.

## D'où vient le poids

- **L'enchantement** : `MithralArmorEnchant` (ligne 1100 d'`Enchantments.csv`, 4 000 po, emplacement Armor) ne touche pas au poids. Il porte une marque vide (`MithralEnchantment`) et un décalage des caractéristiques d'armure : Dextérité maximale, malus d'armure, échec des sorts. Sa description promet pourtant déjà « weighs half as much ».
- **Les armures mithral du jeu** : leur poids est déjà divisé par deux dans leur blueprint. Sur 68 comparables, 65 pèsent exactement la moitié du poids de leur type d'armure, 3 s'en écartent, et 2 autres ont un poids nul.
- **Le poids d'une armure** : celui de son blueprint, ou celui de son type d'armure si le blueprint n'en fixe pas. Un blueprint est partagé par tous les exemplaires : on ne peut pas le modifier pour un seul objet.
- **Conséquence** : posé par le mod sur une armure ordinaire, le mithral laisse aujourd'hui le poids inchangé.

## Où le jeu lit le poids

- **Par `ItemEntity.TotalWeight`** (nombre d'exemplaires × poids du blueprint) :
  - le total de la collection d'inventaire (`ItemsCollection`), tenu par écart à l'ajout et au retrait ;
  - le poids de l'équipement porté (`ItemSlot.ItemWeight`, recalculé par `UnitBody` quand il est marqué sale) ;
  - l'encombrement, qui vaut total de l'inventaire moins poids de l'équipement porté (`EncumbranceHelper`) ;
  - les totaux des fenêtres de butin (`LootCollector`, `LootCollectorVM`) ;
  - le tri de l'inventaire pour les piles.
- **Directement sur le blueprint**, pour l'affichage : le poids dans l'infobulle (`UIUtilityTexts`), le poids d'une case d'inventaire (`ItemSlotVM`), la case du marchand (`ItemTypicalSlotMedium`) et le tri de l'inventaire pour les objets seuls.

`Mod-Moteur` patche déjà `ItemEntity.TotalWeight` dans `InventoryHandler.cs` : les objets déposés à l'atelier pèsent zéro.

## Options

- **A. Règle dynamique (`Mod-Moteur`)** : dans le postfix existant, une armure qui porte le mithral pèse moitié. Les deux totaux tenus par écart doivent être prévenus à la pose et au retrait de l'enchantement : `ItemsCollection.DeltaWeight` et `UnitBody.MarkEquipmentWeightDirty`, tous deux publics. Le plus sûr est de patcher `ItemEntity.AddEnchantment` et `RemoveEnchantment`, pour couvrir tous les appelants, dont le panneau de retrait. Quelques dizaines de lignes.
- **A′. Affichage (`Atelier-interface`)** : corriger les quatre lectures directes du blueprint pour qu'elles montrent le poids effectif, fourni par un helper de `Mod-Moteur`. Sans cela, l'encombrement et les totaux sont justes, mais l'infobulle, l'inventaire et le marchand montrent encore le poids plein.
- **B. Donnée seule** : impossible. Aucun composant du jeu ne change le poids, et le poids d'un blueprint vaut pour tous ses exemplaires.
- **C. Remplacer l'objet par une copie allégée** : écarté. L'objet change d'identité, le retrait ne restaure rien, et la copie exigerait le mod pour se charger.
- **D. Fixer le poids à la création de l'objet (`Fabrique-Blueprints`)** : écarté pour cette demande. Le poids ne reviendrait pas au retrait.

## Souplesse au retrait

Totale avec A. Le critère serait « l'enchantement est sur l'objet mais pas dans la liste de son blueprint », c'est-à-dire ajouté en cours de partie. C'est déjà celui du panneau « Applied Enchantments » pour distinguer « Remove » de « Can't remove ». Le poids suit l'enchantement à chaque lecture, sans rien écrire en sauvegarde.

## Risques

- **Armures mithral du jeu** : leur poids est déjà réduit et ne doit pas l'être deux fois. Le critère ci-dessus les exclut, puisque leur enchantement est dans le blueprint.
- **Totaux périmés** : le jeu tient ses totaux par écart. Un oubli des deux appels à la pose ou au retrait laisse l'encombrement faux jusqu'à un rééquipement ou un chargement. Après un chargement, les totaux sont recalculés et justes.
- **Objets créés par le mod avec le mithral dans leur blueprint** : traités comme natifs, donc non divisés. Cas à examiner à l'implémentation.
- **Armure portée** : son poids compte dans le total de l'inventaire et en est retiré comme équipement ; tant qu'elle est portée, la division ne change pas l'encombrement.
- **Autres mods** sur `ItemEntity.TotalWeight` : les postfixes se composent, l'ordre n'est pas garanti.
- **Demi-livres** : des poids comme 12,5 ou 17,5 s'affichent avec une décimale, comme pour les armures mithral du jeu.

## Ce qui reste à décider par l'utilisateur

1. **Périmètre** : armures seules, ou aussi les boucliers, qui ont une partie armure et peuvent recevoir l'enchantement ?
2. **Armes** : `MithralWeaponEnchantment` (ligne 1101) promet la même chose dans sa description et ne change rien non plus. L'inclure ?
3. **Singing Steel** (ligne 1487) : alliage d'or et de mithral, sans promesse de poids dans sa description. Diviser ou non ?
4. **Affichage** : faire A′ en même temps que A, ou d'abord les seuls totaux ?
5. **Communication** : une ligne à la FAQ une fois fait (`Retours-Utilisateurs`).
