# Changelog 1.9.8 — brouillons

Base : commits `1.9.7..fc44566`. Contenu joueur fourni par `Organisateur` (inbox du 10 décembre 2026). Deux points non testés en jeu au moment du tag, marqués « à confirmer en jeu » : l'utilisateur retire ces lignes s'il ne les confirme pas lors de la troisième passe de la campagne (Y13 à Y15). Publication en ligne : l'utilisateur seul.

## English (Nexus, prêt à copier-coller)

Crafting System 1.9.8

New

- Two new enchantments in the "Owlcat+" source: "Additional Force Damage" (extra dice of Force damage on a weapon) and "Attack and Damage Stat" (the weapon uses the best of its own statistic and the chosen one, for attack and for damage).

Changes

- The source filter now also applies to the custom enchantments tab.
- Custom enchantments are priced like the native ones, by the enhancement level of the item: the price is unchanged on a blank item and higher on an enchanted item. "Skill Bonus" now only offers +5, +10, +15 and +20.

Fixes

- The "Back" button of a custom enchantment panel no longer raises an error.
- À confirmer en jeu — The selectors of a custom enchantment no longer default to "Strength": the saving throw bonus, the mental attribute bonus and the skill bonus open on their first valid value.
- À confirmer en jeu — The spellcasting enchantment panel opens with a spell selected, and a spellcasting enchantment can be crafted again.

Reminder

- Once used in a save, the mod cannot be cleanly removed from it.

Known issues

- Renaming an item has no effect with Tabletop Tweaks Base's "Dynamic Item Naming" enabled; disable that setting.
- Scrolls crafted by the mod cannot be copied into a spellbook.

## Français

Crafting System 1.9.8

Nouveautés

- Deux nouveaux enchantements dans la source « Owlcat+ » : « Additional Force Damage » (dés de dégâts de Force supplémentaires sur une arme) et « Attack and Damage Stat » (l'arme utilise la meilleure de sa caractéristique et de celle choisie, à l'attaque comme aux dégâts).

Changements

- Le filtre de source s'applique aussi à l'onglet des enchantements personnalisés.
- Les enchantements personnalisés sont facturés comme les natifs, selon le niveau d'altération de l'objet : prix inchangé sur un objet vierge, plus élevé sur un objet enchanté. « Skill Bonus » ne propose plus que +5, +10, +15 et +20.

Correctifs

- Le bouton « Back » d'un panneau d'enchantement personnalisé ne lève plus d'exception.
- À confirmer en jeu — Les sélecteurs d'un enchantement personnalisé n'ont plus « Strength » comme valeur par défaut : le bonus de sauvegarde, le bonus de caractéristique mentale et le bonus de compétence s'ouvrent sur leur première valeur valide.
- À confirmer en jeu — Le panneau de l'enchantement de sorts s'ouvre avec un sort sélectionné, et un enchantement de sorts peut de nouveau être fabriqué.

Rappel

- Une fois utilisé dans une sauvegarde, le mod ne peut pas en être retiré proprement.

Problèmes connus

- Le renommage d'un objet est sans effet si « Dynamic Item Naming » de Tabletop Tweaks Base est activé ; désactiver ce réglage.
- Les rouleaux fabriqués par le mod ne peuvent pas être copiés dans un grimoire.

## Notes pour l'utilisateur

- Les mentions « À confirmer en jeu » sont à retirer du texte final une fois la troisième passe (Y13 à Y15) jouée, lignes comprises si un point n'est pas confirmé.
- Défaut de l'enchantement de sorts ancien : par lecture de code, aucun enchantement de sorts n'a été fabriqué depuis le 30 mai 2026.
- « Attack and Damage Stat » : son commit l'appelle « enchantement de test » (0de978e) ; il figure ici comme nouveauté, car `Organisateur` l'a listé dans le contenu joueur. À retirer si ce n'est pas l'intention.
- Pour les auteurs de modèles : tout modèle doit porter une clé `Source`, contrôlée par le validateur. Non destiné aux joueurs, donc absent du texte Nexus.
