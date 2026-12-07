# Changelog 1.9.6 — brouillons

Deux versions : français pour l'utilisateur, anglais pour la page Nexus. À relire par l'utilisateur avant publication ; la publication reste la sienne. Base : commits `1.9.5..HEAD` et registre `../../Retours-Utilisateurs/content/bugs.md`.

## English (Nexus)

**Crafting System 1.9.6**

Fixes

- Crafted wands now work with Spellstrike (for example a crafted Frigid Touch wand on an Eldritch Scion with Wand Wielder). Thanks to tommas666 for the report.
- Cold Iron is offered again when creating an item, alongside the other weapon materials.
- Metamagic rods crafted by the mod no longer apply an unnamed, icon-less effect to the wearer that broke inventory animations. The effect now carries the rod's name, description and icon.
- Unarmed Agile has a proper description in every supported language and is shown in the item's tooltip. It is meant for amulets: on other wondrous items it still incurs the usual off-slot cost penalty (+50 %).
- Turn-based combat: the heavy slowdown at the start of a character's turn, with abilities no longer showing, is gone when they carry a weapon with several modifiers. Character ability re-applications no longer loop.
- Storyteller dialogue: the crafting option now follows the Storyteller's own dialogue conditions.
- Only one spellcasting enchantment can be applied to a single item; the UI and the backend both enforce it.

Localization

- New: Simplified Chinese (zhCN) translations, courtesy of NoFires.
- Localized text now resolves for every game locale, not only enGB, frFR and ruRU.

Reminder

- Once used in a save, the mod cannot be cleanly removed from it.

Known issues

- Renaming an item has no effect with Tabletop Tweaks Base's "Dynamic Item Naming" enabled; disable that setting.
- Scrolls crafted by the mod cannot be copied into a spellbook.

## Français

**Crafting System 1.9.6**

Correctifs

- Les baguettes fabriquées fonctionnent désormais avec Spellstrike (par exemple une baguette de Frigid Touch sur un Eldritch Scion avec le don Manieur de baguette). Merci à tommas666 pour le signalement.
- Le fer froid est de nouveau proposé à la création d'objet, avec les autres matériaux d'arme.
- Les sceptres métamagiques fabriqués par le mod n'appliquent plus d'effet sans nom ni icône qui cassait les animations d'inventaire ; l'effet porte le nom, la description et l'icône du sceptre.
- « Unarmed Agile » dispose d'une description dans toutes les langues prises en charge et s'affiche dans l'infobulle de l'objet. Il est prévu pour les amulettes : sur les autres objets merveilleux, il garde la pénalité d'emplacement habituelle (+50 %).
- Tour par tour : fini le gros ralentissement en début de tour d'un personnage, avec ses capacités qui ne s'affichaient plus, quand il porte une arme à plusieurs modificateurs. Les ré-applications des capacités du personnage ne bouclent plus.
- Dialogue du Conteur : l'option de fabrication suit désormais les conditions de dialogue propres au Conteur.
- Un seul enchantement de type lancer de sorts par objet : vérifié par l'interface et par le moteur.

Traductions

- Nouveau : traductions en chinois simplifié (zhCN), grâce à NoFires.
- Les textes localisés se résolvent pour toutes les langues du jeu, et plus seulement enGB, frFR et ruRU.

Rappel

- Une fois utilisé dans une sauvegarde, le mod ne peut pas en être retiré proprement.

Problèmes connus

- Le renommage d'un objet est sans effet si « Dynamic Item Naming » de Tabletop Tweaks Base est activé ; désactiver ce réglage.
- Les rouleaux fabriqués par le mod ne peuvent pas être copiés dans un grimoire.
