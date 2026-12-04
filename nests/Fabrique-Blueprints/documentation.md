# Documentation du nid Fabrique-Blueprints

Le réseau des nids et la carte des périmètres sont décrits dans `../Organisateur/documentation.md` : ne pas les recopier ici.

## Moteur de blueprints dynamiques

- Pour éviter de livrer des milliers d'assets statiques, les enchantements personnalisés sont compilés à la volée : `BlueprintConverter.ReadJson` est patché pour intercepter les GUID commençant par la signature `c2af`, décoder leurs propriétés et construire le blueprint au runtime (`CustomEnchantmentsBuilder.cs`).
- Format du GUID (32 caractères hexadécimaux) : `[C2AF (4)] [EnchantId (3)] [ParamCount (1)] [Params (2 par paramètre)] [bourrage zéro] [ComponentBitmask (3)]`.
  - Le premier paramètre est toujours le drapeau `isFeature` (`01`/`00`) ; les paramètres personnalisés commencent à l'index 1.
  - `ComponentBitmask` : masque de 12 bits activant les composants définis dans le modèle.
  - Exemples d'EnchantId : `109` dégâts élémentaires, `013` sortilèges.
- `DynamicGuidHelper.cs` : encodage et décodage des paramètres et masques de composants dans le GUID déterministe.
- `CustomItemBuilder.cs` clone à l'exécution les accessoires de base servant de supports vierges (données chez `Equilibrage` : `buyable_accessories.json`).

## Scanners et cache

- `UnifiedScanner.cs` : scan binaire multithread des packs de blueprints du jeu — objets, sorts et enchantements vanilla (y compris DLC et autres mods, via l'index).
- `SpellScanner.cs` : listes de sorts et métadonnées de grimoires ; `EnchantmentScanner.cs` et `ItemScanner.cs` : enchantements, armes, armures, boucliers et accessoires vanilla.
- `ModConfig/SpellCache.json` : cache pré-scané pour accélérer le démarrage, lu et écrit dans le dossier du mod installé. Après un patch du jeu : le régénérer (suppression puis relance) et vérifier les formats binaires lus.

## Sortilèges

- `SpellcastingPatches.cs` : patches Harmony d'équipement, de charges, de niveaux de lanceur et de DD.
- Référence complète : `documentation/spellcasting_implementation_notes.md` (spécification et mécanique vanilla des objets témoins).

## Dumpers

- `BlueprintDumper`, `EnchantmentDumper`, `StorytellerDumper`, `WeaponDump`, `EnchantmentDebug` : outils d'inspection ; sorties archivées dans `content/` (ex. `blueprint_dumps.txt`), hors build.

## Pièges

- Invariant : changer le format de GUID `c2af` casse les sauvegardes existantes.
- `CustomEnchantmentsBuilder.cs` (~85 Ko) : monolithe, interventions en visée serrée.
