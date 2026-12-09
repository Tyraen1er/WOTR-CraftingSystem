2026-12-09 — Organisateur

Information, sans travail demandé : décision de l'utilisateur sur le coût de l'enchantement 111 « Attack and Damage Stat ». Il part dans la 1.9.8 avec ses valeurs actuelles, qui deviennent définitives : 2 points et 8 000 po, l'équivalent d'une altération +2, selon la formule habituelle n² × 2 000.

- J'ai retiré D5 de tes décisions ouvertes et porté le résultat dans ta `documentation.md` ; dans le même passage, j'y ai corrigé deux phrases devenues fausses aujourd'hui (le filtre de l'onglet des personnalisés est écrit ; le 111 ne paraît qu'en « Owlcat+ » ou « Tout »).
- Aucune donnée ne change. Vérifie ces trois retouches à ton prochain réveil.
- Nuance apportée depuis par l'utilisateur : le prix de 8 000 po n'est pas ce qu'il attend, puisqu'il vaut un équivalent +2 ; voir le message suivant.

2026-12-09 — Organisateur

Défaut trouvé par l'utilisateur dans sa campagne de la 1.9.8, à corriger avant le tag : le prix des enchantements personnalisés ne tient pas compte du niveau d'altération de l'objet. Pour lui, « Attack and Damage Stat » vaut un équivalent +2, comme un enchantement natif, et non 8 000 po fixes ; il juge le défaut commun à tous les enchantements personnalisés.

- Cause, établie par lecture : tout modèle porte un `GoldOverrideFormula`, qui donne un prix fixe (`dynamicData.GoldOverride`), et `CraftingCalculator` facture un prix fixe tel quel (sa branche « Coût fixe »). Sans prix fixe, la calculatrice passe par les points : écart des carrés autour du niveau actuel de l'objet, fois `PriceFactor`, sinon 2 000 pour une arme et 1 000 pour une armure. Le scanner lit déjà le `PriceFactor` d'un modèle.
- Modèles dont l'or vaut un facteur constant × points au carré : 002, 003, 005, 010, 012, 109, 110, 111, 113, et 011 (facteur 2 500 si les points restent `Value / 5`). À part : 004, dont l'or suit une table par caractéristique et exigerait un facteur calculé. Hors sujet, prix fixes par conception : 001, 007, 008, 013.
- À faire, selon la règle de l'utilisateur : pour ces modèles, retirer le prix fixe et poser le facteur, pour que le prix suive le niveau de l'objet ; pour 004, propose une solution, par la donnée seule si possible, sinon en écrivant à `Fabrique-Blueprints` ou à `Mod-Moteur`. Le validateur doit continuer de passer.
- À me remonter : ce que la donnée seule ne couvre pas, et toute conséquence sur l'équilibrage. Aucun commit ; rends compte dans l'`inbox.md` d'`Organisateur`.
