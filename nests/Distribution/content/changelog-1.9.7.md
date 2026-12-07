# Changelog 1.9.7 — brouillons

Base : commits `1.9.6..83efb07` (4bc0be1, ea4c9b1, 5739f37). Deux correctifs joueurs, BUG-026 et BUG-025 (ce dernier couvre aussi le symptôme de l'issue GitHub #8), validés en jeu par l'utilisateur. La cape d'héroïsme sans modèle visible n'y figure pas : l'original du jeu se comporte pareil. Publication en ligne : l'utilisateur seul.

## English (Nexus, prêt à copier-coller)

Crafting System 1.9.7

Fixes

- Blank accessories ("Create Accessory", named "<original> (Blank)") no longer grant the powers of the item they were copied from, such as "Crushing Presence (Blank)" giving Crushing Presence three times a day. They now keep only the original's DLC restriction: class, alignment, main-character-only and ability score restrictions are removed.
- Important: blank accessories already in your inventory lose these powers when the save is loaded. This is intended.
- Crafted scrolls, wands, potions and rods no longer cause errors when they sit in a quick slot or are carried by a character on load. This fixes the broken inventory paper doll and the frozen character pose a crafted wand could cause.

Note

- No new campaign is needed: the fixes apply to existing saves.

Reminder

- Once used in a save, the mod cannot be cleanly removed from it.

Known issues

- Renaming an item has no effect with Tabletop Tweaks Base's "Dynamic Item Naming" enabled; disable that setting.
- Scrolls crafted by the mod cannot be copied into a spellbook.

## Français

Crafting System 1.9.7

Correctifs

- Les accessoires vierges (« Create Accessory », nommés « <original> (Blank) ») n'accordent plus les pouvoirs de l'objet dont ils sont la copie, comme « Crushing Presence (Blank) » qui donnait Crushing Presence trois fois par jour. Ils ne conservent de l'original que la restriction de contenu téléchargeable ; les restrictions de classe, d'alignement, de personnage principal et de valeur de caractéristique sont retirées.
- À savoir : les accessoires vierges déjà possédés perdent ces pouvoirs au chargement de la sauvegarde. C'est voulu.
- Les rouleaux, baguettes, potions et sceptres fabriqués par le mod ne provoquent plus d'erreurs lorsqu'ils sont en emplacement rapide ou portés par un personnage au chargement. Fini le papier-poupée cassé et la pose figée qu'une baguette fabriquée pouvait provoquer.

Note

- Pas besoin de nouvelle campagne : les correctifs s'appliquent aux sauvegardes existantes.

Rappel

- Une fois utilisé dans une sauvegarde, le mod ne peut pas en être retiré proprement.

Problèmes connus

- Le renommage d'un objet est sans effet si « Dynamic Item Naming » de Tabletop Tweaks Base est activé ; désactiver ce réglage.
- Les rouleaux fabriqués par le mod ne peuvent pas être copiés dans un grimoire.

## Points laissés à l'appréciation de l'utilisateur

- L'« icône de vêtement » signalée sur Nexus à propos des baguettes (BUG-025) n'est pas établie comme ayant la même cause que le correctif : le texte ne promet donc pas sa disparition.
- « No new campaign is needed » : vérifié en jeu pour les objets fabriqués (rechargement du 8 décembre) ; déduit du mécanisme pour les accessoires vierges.
- Aucun remerciement nommé, l'utilisateur n'en a pas demandé.
