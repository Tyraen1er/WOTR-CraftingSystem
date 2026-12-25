# Campagne de régression 1.9.9 — carquois D9

## Résultats de préparation

- Préflight Release à `b12fdae` terminé avec `Preflight checks: PASS`, code 0, zéro avertissement et zéro erreur de compilation. Dossier de livraison `C:/Users/emman/AppData/Local/Temp/CraftingSystem-1.9.9-d320f3d25cc9407e82203c9bd290e79b/CraftingSystem`, passé avec `-ModInstallPath`.
- Syntaxe JSON contrôlée. Le validateur a examiné 29 formules dans 41 modèles de quatre fichiers. La suite de régression du validateur a réussi.
- Hors jeu, 25 recettes tarifées ont passé les contrôles de ciblage, de barème, de bornes, de livraison pleine, de plein au repos, de crédit historique, de lots, d'achats combinés ou fractionnés et de commandes anciennes.
- `C:/Users/emman/Downloads/CraftingSystem-1.9.9.zip` contient les douze fichiers de `ModFiles` sous `CraftingSystem/`, dont `QuiverPricing.json` et la DLL du préflight relancé après le commit de version. Les douze entrées correspondent octet par octet à la livraison, le CRC est valide et `Info.json` indique `1.9.9`. L'archive finale pèse 327 497 octets.
- SHA-256 `7CAE8A4528B24A28058FBCCE0E4350380DA9351B598AE891F710DC3B9FBE61F5`.

## Essais en jeu

Le retour utilisateur D9 couvre partiellement l'atelier des carquois. Il porte sur la liste défilante par niveau de sort, la disposition resserrée, la création pleine, le plafond de 50 et « Source display » limité aux effets. Les [vérifications d'Organisateur](../nests/Organisateur/plan.md#carquois) restent ouvertes pour les points sans résultat sur le build final.

| Cas | Résultat restant à relever |
| --- | --- |
| Atelier | En fenêtre étroite, parcourir les niveaux et essayer la recherche. Vérifier la lisibilité et le retour à la ligne de *Disrupt Undead*. Changer « Source display » et ouvrir la fiche d'un carquois déjà acquis. Vérifier les filtres Ennemis, Alliés et Tous. |
| Fabrication et service | Contrôler le devis à 50 places avec et sans recharge, puis la livraison pleine chez Wilcer. Acheter un lot et appliquer une extension sur le bon exemplaire. Vérifier le crédit d'un carquois à ancien quota partiel si une sauvegarde de test le contient. |
| Persistance et repos | Vider deux carquois identiques, dont un seul rechargeable. Rééquiper, changer d'arme, sauvegarder et recharger à zéro. Après repos, seul l'exemplaire rechargeable doit retrouver son plein. |
| Combat | Vérifier le feu, le fer froid et un sort à la touche sous *Manyshot*, avec une puis deux charges. Vérifier le débit sur un raté ordinaire et le stock conservé sur une flèche déviée. |
| Ciblage et sorts | Essayer *Lumière* sur un autre membre du groupe et *Soins légers* sur un mort-vivant. Confirmer le débit d'une charge et l'absence de dégâts d'arme lors du Tir de soutien. Tester un allié mort admissible, une zone centrée sur une unité et les DD et niveau de lanceur effectifs. Les sorts qui déclenchent eux-mêmes une attaque d'arme restent à essayer. |

La validation en jeu reste partielle et la relecture russe et chinois simplifié est encore ouverte chez Organisateur. Les cas Y13 à Y15 de la 1.9.8 restent suivis dans leur [campagne d'origine](RegressionCampaign_1.9.5_to_unreleased.md#campagne-de-la-198--filtre-de-source-et--additional-force-damage--9-décembre-2026).
