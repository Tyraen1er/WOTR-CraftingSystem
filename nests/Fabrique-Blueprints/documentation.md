# Documentation du nid Fabrique-Blueprints

Le réseau des nids et la carte des périmètres sont décrits dans `../Organisateur/documentation.md` : ne pas les recopier ici.

## Moteur de blueprints dynamiques

- Pour éviter de livrer des milliers d'assets statiques, les enchantements personnalisés sont compilés à la volée : `BlueprintConverter.ReadJson` est patché pour intercepter les GUID commençant par la signature `c2af`, décoder leurs propriétés et construire le blueprint au runtime (`CustomEnchantmentsBuilder.cs`).
- Format du GUID (32 caractères hexadécimaux) : `[C2AF (4)] [EnchantId (3)] [ParamCount (1)] [Params (2 par paramètre)] [bourrage zéro] [ComponentBitmask (3)]`.
  - Le premier paramètre est toujours le drapeau `isFeature` (`01`/`00`) ; les paramètres personnalisés commencent à l'index 1.
  - `ComponentBitmask` : masque de 12 bits activant les composants définis dans le modèle.
  - Exemples d'EnchantId : `109` dégâts élémentaires, `013` sortilèges.
- `DynamicGuidHelper.cs` : encodage et décodage des paramètres et masques de composants dans le GUID déterministe.
- Accessoires vierges (« (Blank) », menu « Create Accessory ») : `ItemScanner.cs` crée au démarrage, en deux endroits jumeaux (scan et préchargement), un clone de chaque original de `ModConfig/buyable_accessories.json` (données chez `Equilibrage`) : `CopyFields` de l'original, vidange des enchantements, puis `StripBlankPowers` ; GUID `c009…` dérivé de l'original par MD5, donc stable d'une version à l'autre. `CustomItemBuilder.cs` ne crée que trois accessoires simples neufs (`c001…`).
  - Sur un accessoire simple du jeu, quatre choses confèrent un pouvoir : ses composants (`ComponentsArray`, propriété adossée au champ privé `Components`), `m_Enchantments` (privé, sur `BlueprintItemEquipmentSimple`), `m_Ability` et `m_ActivatableAbility` (privés, sur la classe de base `BlueprintItemEquipment`). Un clone vierge doit vider les quatre.
  - `StripBlankPowers` vide composants et capacités. Des restrictions d'équipement de l'original, seules celles de contenu téléchargeable sont gardées ; classe, alignement, personnage principal et caractéristique sont retirées (décisions de l'utilisateur du 7 décembre 2026).
  - Bilan au 7 décembre 2026 : 379 originaux, dont 65 confèrent un pouvoir, 30 n'ont que des restrictions, 253 n'ont que des enchantements et 31 ne confèrent rien. Listes à régénérer par `extract_blueprints.py --scan-accessories` dans `WOTR-code/blueprints-vanilla/`.
- Objets utilisables fabriqués (`901` baguette, `902` potion, `903` rouleau, sceptres `007`) : bâtis en mémoire par `Activator.CreateInstance` ou `Helpers.CreateBlueprint`, ils n'ont par défaut aucun visuel. `ApplyUsableVisuals` recopie `m_BeltItemPrefab` et `m_EquipmentEntity` d'un modèle du jeu fixe par `UsableItemType` (`UsableVisualTemplates`, jeu de base) ; sans modèle, un `PrefabLink` vide.
- Sceptres métamagiques (`EnchantId` `007`, `BuildComplexMetamagicRod`) : item créé neuf, buff (`103`) et capacité (`106`) clonés par JSON de modèles vanilla — item `6f5d788e…` (`MetamagicRodLesserIntensified`), capacité `fc7bd8b0…` et buff `41a7f08a…` (Percevant mineur). Le clonage impose de poser soi-même nom, description et icône du buff et de la capacité (voir Pièges) ; ils portent ceux du sceptre.

## Scanners et cache

- `UnifiedScanner.cs` : scan binaire multithread des packs de blueprints du jeu — objets, sorts et enchantements vanilla (y compris DLC et autres mods, via l'index).
- `SpellScanner.cs` : listes de sorts et métadonnées de grimoires ; `EnchantmentScanner.cs` et `ItemScanner.cs` : enchantements, armes, armures, boucliers et accessoires vanilla.
- `EnchantmentScanner.ResolveDynamicEnchantment` fournit aux formules de coût et d'or leurs variables (`MetamagicCount`, `Has<Paramètre>`, `PriceTable.*`…) ; `validate_enchantment_formulas.py` (`Equilibrage`) les reproduit : toute variable nouvelle s'y ajoute en même temps.
- `ModConfig/SpellCache.json` : cache pré-scané pour accélérer le démarrage, lu et écrit dans le dossier du mod installé.

## Bibliothèque de composants et modèles

- `ModConfig/CustomEnchants_Components.json` : entrées `Comp_*` avec le type du jeu en `$type` (nom complet) et des valeurs par défaut ; les références s'écrivent `!bp_<guid>`. Le builder clone l'entrée par JSON pour chaque blueprint.
- Un modèle (`CustomEnchants_Enchantments.json` ; `CustomEnchants_Blueprints.json` pour les faits et ressources) liste ses composants par identifiant ; chaque paramètre porte `ComponentIndex` (index dans cette liste, `-1` pour tous) et `FieldName` (chemin accepté, ex. `Value.Value`).
- Fait imbriqué : un enchantement muni de `Comp_EquipmentFeature` (`AddUnitFeatureEquipment`) et de `FeatureModelId` reçoit un fait dynamique bâti avec les mêmes paramètres à partir du modèle de fait ; les paramètres de celui-ci mappent les mêmes positions vers d'autres champs (exemple : 004 → 101).
- Ajouter un composant du jeu sans contenu calculé se fait donc en données seules ; un composant qui a besoin d'un contenu calculé (la liste de tous les types d'arme, par exemple) demande une règle dans le builder.
- Règle en place : un `AttackStatReplacement` (fait) muni de `CheckWeaponTypes` et d'une liste de types d'arme vide reçoit tous les types d'arme chargés (`BlueprintsCache.ForEachLoaded`), le jeu n'offrant pas d'option « toutes les armes ». Ces composants prennent le meilleur des deux caractéristiques (attaque : supérieure ou égale ; dégâts : strictement supérieure).
- Modèle 111 (fait 112) : caractéristique de toucher et de dégâts au choix, validé en jeu le 9 décembre 2026 ; coût et textes provisoires.
- Composant maison `WeaponForceDamageDice` (`src/WeaponForceDamageDice.cs`) : dés de dégâts de type Force sur l'arme enchantée, sans sous-type d'énergie. La bibliothèque le désigne par `CraftingSystem.WeaponForceDamageDice, CraftingSystem` ; le lieur de types résout un type du mod dans l'assembly du mod. Modèle 113 « Additional Force Damage » (source Owlcat+), à écrire par `Equilibrage`.
- `Source` d'un modèle (`TTRPG`, `Owlcat`, `Owlcat+`, `Mod`) : valeur que teste le filtre de source de l'interface. Obligatoire : sans valeur, le modèle est masqué au chargement avec une erreur `[CUSTOM_ENCHANTS]`. Une valeur d'énumération peut la surcharger : `"EnumOverrides": { "<Valeur>": { "Source": "Owlcat+" } }`, lue par `EnchantmentScanner.ResolveDynamicEnchantment`. L'onglet des personnalisés (`CraftingUI.cs`) ne filtre que `Hidden` : le filtre de source y est du ressort d'`Atelier-interface`.

## Référence C# du jeu

- `WOTR-code/` à la racine du dépôt : le code C# décompilé des 16 assemblys du jeu que le mod référence, un fichier par type, rangés par espace de noms. À consulter avant tout patch ou appel à l'API du jeu : c'est la vérité de la version installée, pas un souvenir.
- Hors Git et hors build ; code d'Owlcat, à lire sans le recopier. Les recherches à la racine du dépôt l'ignorent : le viser explicitement.
- Génération, régénération et modes d'emploi : `documentation/decompiler-le-jeu.md`.
- `WOTR-code/blueprints-vanilla/` : blueprints vanilla extraits (sceptres métamagiques mineurs Percevant et Intensifié, `CrushingPresenceItem` et sa capacité), le script `extract_blueprints.py` et le bilan `accessories_report.md` ; à lire comme exemples du format `.jbp`, qui ne garde ni les textes (shared strings) ni les noms affichés.

## Après une mise à jour du jeu

Procédure à suivre entière, dans cet ordre :

- Régénérer `WOTR-code/` avec `tests/Decompile-GameReference.ps1` (`documentation/decompiler-le-jeu.md`).
- Relancer un scan complet, puis régénérer `ModConfig/SpellCache.json` (suppression puis relance) ; vérifier les formats binaires lus par les scanners.
- Builder et lancer les contrôles (`tests/RunPreflightChecks.ps1`).
- Notifier les nids concernés via leur `inbox.md`.

## Sortilèges

- `SpellcastingPatches.cs` : patches Harmony d'équipement, de charges, de niveaux de lanceur et de DD.
- Référence complète : `documentation/spellcasting_implementation_notes.md` (spécification et mécanique vanilla des objets témoins).

## Dumpers

- `BlueprintDumper`, `EnchantmentDumper`, `StorytellerDumper`, `WeaponDump`, `EnchantmentDebug` : outils d'inspection ; sorties à ranger dans `WOTR-code/`, hors Git (ex. `blueprint_dumps.txt`), jamais dans `content/`, qui est suivi par Git.

## Outillage

- Build et contrôles : `tests/RunPreflightChecks.ps1` (suite de `Mod-Moteur`) — build Release, régénération de `ModConfig/Enchantments.json`, validation des JSON de `ModConfig/` et des formules, réinstallation automatique du mod dans le jeu.
- Journal du jeu : `tests/ExtractCraftingLogSignals.ps1` en extrait les signaux, dont l'étiquette `[CUSTOM_ENCHANTS]` des champs introuvables ; sinon, recherches ciblées uniquement, jamais de lecture en entier.

## Pièges

- Invariant : changer le format de GUID `c2af` casse les sauvegardes existantes.
- `CustomEnchantmentsBuilder.cs` (~85 Ko) : monolithe, interventions en visée serrée.
- Clonage JSON de blueprints (`OwlcatContractResolver`, en tête du builder) : tous les champs sont sérialisés, mais les références Unity du modèle (shared strings, Sprite, prefabs) reviennent en objets « faux null ». Sur un clone, réaffecter toujours explicitement `m_DisplayName`, `m_Description` et `m_Icon` (champs privés de `BlueprintUnitFact`), avec `Helpers.CreateString` et une icône prise sur le modèle vivant. C'est la cause de BUG-003 (effet de sceptre anonyme `Rod_c2af…`) ; le lien avec les animations d'inventaire cassées n'a pas été observé, le correctif a été validé en jeu.
- Ces poses passent par la réflexion : dans ce builder, un champ attendu introuvable est journalisé en erreur par `SetFieldOrLog` et `GetFieldOrLog` (`[CUSTOM_ENCHANTS]`, champ et blueprint nommés), jamais passé en silence. Hors de ce dispositif : la pose de la description auto-générée et le poseur de chemins issus des modèles (`choices.md`).
- Dans les blueprints vanilla, `m_DisplayName` et `m_Description` sont souvent des *shared strings* (`LocalizedString.Shared` → `SharedStringAsset`, `m_Key` vide) : leur texte ne se lit pas dans le `.jbp` et ne survit pas à un clonage.
- Une vidange par réflexion peut être morte sans bruit : champ cherché sur le type dérivé alors qu'il est privé dans la classe de base, ou propriété du jeu prise pour un champ. `GetField` rend null, `?.` ou un `if` saute l'opération. La vidange de composants des accessoires vierges a ainsi été morte depuis la 1.9.2 (BUG-026). Chercher sur le type qui déclare le champ (`typeof(BlueprintItemEquipment)` pour `m_Ability`) et journaliser l'échec. Les poses de `ItemScanner.cs` et `CustomItemBuilder.cs` passent par `SetFieldOrLog` et `CopyFieldOrLog`, qui journalisent de même ; `Helpers.cs` relève de `Mod-Moteur`.
- Un objet bâti en mémoire a `m_BeltItemPrefab` nul, alors qu'un blueprint chargé du jeu a toujours un `PrefabLink`, fût-il vide : le jeu lit `BeltItemPrefab` pour chaque objet en emplacement rapide (`UnitViewHandsEquipment.UpdateBeltPrefabs`) et lève une exception (BUG-025). Ne jamais énumérer `ResourcesLibrary.BlueprintsCache.m_LoadedBlueprints` : c'est une collection vivante, qui change pendant le balayage (`Collection was modified`).
- Dégâts de type Force : le jeu les typent `DamageType.Force` (Projectile magique, pouvoir d'Évocation « Force Missile »). `DamageEnergyType` n'a pas de membre Force et `WeaponEnergyDamageDice` (modèle 109) pose toujours `DamageType.Energy` ; aucun composant d'enchantement d'arme du jeu n'ajoute de dés Force : `WeaponForceDamageDice`, composant du mod, le fait.
- Valeur virtuelle d'énumération (ex. `SaveAll`, posée par `EnumOverrides` avec `Value`) : `Enum.GetName` ne la connaît pas. Toute lecture de surcharge par nom doit, sinon, retomber sur `EnumOverrides` ; c'est fait dans le nommage et dans le bloc de prix de `EnchantmentScanner.cs`.
- Paramètre sans `FieldName` (013 : `Charges`, `CasterLevel`, `SpellLevel`, `DC`) : consommé par les formules et par les patches de sortilèges (`SpellcastingPatches.cs`), qui le lisent depuis le GUID. La boucle d'injection de `CreateDynamicBlueprint` doit l'ignorer ; elle levait une exception sur son chemin nul et le 013 sortait en blueprint de remplacement (BUG du 10 décembre 2026, défaut présent depuis le 29 mai).
- Composant d'équipement sans modèle de fait pour sa cible : retiré de l'enchantement à la construction, sinon il n'ajoute au porteur qu'un fait de remplacement « [Missing Feature] » (cas du 013).
