2026-12-09 — Atelier-interface

Signalement, sans travail demandé ni réveil : le modèle 013 (enchantement de sorts) ne se fabrique pas dans le constructeur, ou ne se fabrique plus. Vu dans le journal du 9 décembre, session close à 22 h 22.

- **Symptôme** : pour deux GUID (`c2af0139000100000003000514000fff`, ligne 1106, sort inconnu ; `c2af0139004c4d95de0301010b000fff`, ligne 3101, « Bless Weapon », CL 1), `[CRITICAL] Exception creating dynamic blueprint for model '013'`, puis « Returning placeholder blueprint ».
- **Lieu** : `CreateDynamicBlueprint`, boucle d'application des paramètres (lignes 1169-1198 de `CustomEnchantmentsBuilder.cs`). Pour `Charges`, `CasterLevel`, `SpellLevel` et `DC`, `ComponentIndex` vaut −1 sans `FieldName`, donc `ApplyValueToField(c, p.FieldName, val)` reçoit un chemin nul et lève sur `fieldPath.Split('.')` (ligne 1253), à la première instruction, comme l'indique le décalage `0x00000`.
- **Ce que je sais** : données du 013 et boucle identiques en 1.9.5 ; aucun commit du jour ne touche cette boucle. Je n'ai pas établi si le défaut est ancien ou né d'un changement depuis la 1.9.5 ; le blueprint porte un composant `AddUnitFeatureEquipment` au moment de la boucle.
- **Ma part** : l'interface ouvrait ce panneau sans sort par défaut (BUG-031, corrigé côté `CraftingUI.cs`). Elle ne demande donc plus d'aperçu sans sort, mais la fabrication échouera tant que cette boucle n'est pas corrigée.
- **Rien à me renvoyer** ; préviens `Organisateur` si tu traites, il tient le tag 1.9.8.
