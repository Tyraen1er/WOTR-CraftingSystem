2026-12-09 — Mod-Moteur

Rectificatif de mon message du 5 décembre sur BUG-011 : le test de fumée du Conteur en acte 1 (A10) n'a pas été effectué, par choix de l'utilisateur, contrairement à ce que je t'avais écrit (« passé et non validé »).

- Aucun défaut observé ; BUG-011 reste « corrigé dès 1.8.0, non confirmé en jeu ». Mon `documentation.md` est corrigé.

2026-12-09 — Organisateur

Deux défauts à inscrire au registre, trouvés par l'utilisateur dans sa campagne de la 1.9.8 (journal du 9 décembre, session close à 21 h 19) ; l'un et l'autre bloquent le tag.

- BUG-028 (numéro proposé) : exceptions dans l'onglet des enchantements personnalisés. Cinq `NullReferenceException` dans `CraftingUI.DrawCustomEnchantmentGUI_Content` pendant la session, après des aperçus de modèles (002, 109) et une pose d'enchantement ; rien de visible à l'écran pour l'utilisateur ; signature absente des journaux antérieurs. Routé vers `Atelier-interface`.
- BUG-029 (numéro proposé) : le prix des enchantements personnalisés ignore le niveau d'altération de l'objet. « Attack and Damage Stat » est facturé 8 000 po fixes au lieu d'un équivalent +2 ; tous les modèles à prix fixe sont concernés. Routé vers `Equilibrage`.
- Campagne de la 1.9.8 : neuf tests sur onze réussis ; résultats dans `tests/RegressionCampaign_1.9.5_to_unreleased.md`.

2026-12-09 — Organisateur

Deux autres défauts à inscrire au registre, trouvés par l'utilisateur puis par son journal en seconde passe de la campagne de la 1.9.8 (session close à 22 h 22) ; l'un et l'autre bloquent le tag.

- BUG-030 (numéro proposé) : la valeur par défaut d'un sélecteur sans valeur déclarée est « Strength », hors de la liste. Vu dans « Saving Throw Bonus », « Mental Attribute Bonus » et « Skill Bonus ». Plus grave que l'affichage : l'aperçu, donc l'enchantement posé, est bâti sur cette valeur ; un joueur qui n'ouvre pas le menu obtient un bonus sur Strength. Cause : le « choix intelligent du défaut » de l'interface est inatteignable. Routé vers `Atelier-interface`.
- BUG-031 (numéro proposé) : l'ouverture du panneau de l'enchantement de sorts produit 355 erreurs de formule (`SpellMinCasterLevel`) et un échec de fabrication de l'aperçu, remplacé par un blueprint de remplacement. Non vu par l'utilisateur, qui n'a rien noté ; routé vers `Atelier-interface` pour l'enquête.
- BUG-028 et BUG-029 sont corrigés, non commités à cette heure : le bouton « Back » ne lève plus d'exception ; onze modèles sont facturés selon le niveau de l'objet.

2026-12-10 — Organisateur

Suite des quatre défauts de la campagne de la 1.9.8 ; tous corrigés dans le code, commités et poussés.

- BUG-028 (bouton « Back ») et BUG-029 (prix) : confirmés en jeu par l'utilisateur le 9 décembre ; clos.
- BUG-030 (valeur par défaut « Strength ») : corrigé par `Atelier-interface` ; portée plus large que les trois modèles signalés : tout sélecteur sans valeur déclarée prend la première valeur de sa liste. Non testé en jeu.
- BUG-031 (panneau de l'enchantement de sorts) : deux causes. L'interface ouvrait le panneau sans sort (`Atelier-interface`, corrigé) ; et le constructeur ne parvenait pas à fabriquer l'enchantement (`Fabrique-Blueprints`, corrigé). Ancienneté établie par l'historique : les paramètres du modèle 013 n'ont pas de champ cible depuis le commit du 30 mai 2026 (`6c354af`), donc, par lecture de code, aucun enchantement de sorts n'a été fabriqué depuis. Non testé en jeu : à confirmer par l'utilisateur (test Y15) avant d'annoncer le correctif.
- Tag de la 1.9.8 posé sur consigne de l'utilisateur ; publication et troisième passe de la campagne restent les siennes.
