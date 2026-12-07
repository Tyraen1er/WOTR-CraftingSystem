# Réponse à l'issue GitHub #8 (NakedGranny) — brouillon du 08/12/2026

À valider par l'utilisateur ; rien n'est publié. Tone : direct, factuel, reconnaissant.

```text
Thank you for this report, and for the detailed analysis: you were right on both counts.

Here is what was happening. Consumables crafted by the mod (wands, scrolls, potions, rods) are built in memory, and two of their visual references were never set:

- m_BeltItemPrefab, which the game reads for every item placed in a quick slot;
- m_EquipmentEntity, which is read by the gear icon of the visual settings, and by Visual Adjustments.

On top of the exceptions you found, the second missing reference also breaks the character's equipment attachment at area load, which explains the frozen poses and the misoriented weapons.

This is fixed in version 1.9.7: both references are now copied from a matching game object when the item is built.

I reproduced your exact setup on the fixed build (a crafted Wand of Cure Moderate Wounds, CL 3, placed in a quick slot): the paper-doll behaves normally, weapons are correctly oriented, and the log stays clean, including after reloading a save. No new campaign is needed: the missing references are rebuilt every time a save loads, so items you already own are repaired on the next load.

Thanks again for the investigation; a report this precise made the fix much easier to pin down.
```

Éléments demandés par l'ordre : cause (objet bâti en mémoire sans ses références visuelles, m_BeltItemPrefab et m_EquipmentEntity), correctif de la 1.9.7, reproduction exacte validée en jeu par l'auteur, objets déjà possédés réparés au chargement donc pas de nouvelle campagne, analyse du signalant confirmée juste.
