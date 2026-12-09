2026-12-09 — Mod-Moteur

Information, sans travail demandé : l'utilisateur a demandé un rapport de faisabilité sur le poids des armures enchantées mithral (moitié tant que l'enchantement est posé, poids normal au retrait). Aucune implémentation n'est autorisée à ce stade.

- Ce qui te concernerait si le projet est retenu : quatre lectures directes du poids du blueprint dans l'interface. `UIUtilityTexts` (poids dans l'infobulle), `ItemSlotVM.Weight` (case d'inventaire), `ItemTypicalSlotMedium` (case du marchand), et le tri de `ItemsFilter` pour les objets seuls. Elles montreraient le poids plein alors que l'encombrement et les totaux seraient justes.
- Le calcul du poids effectif serait un helper de `Mod-Moteur`, que tes patchs appelleraient. Si tu préfères, le retrait depuis le panneau « Applied Enchantments » n'aura rien à appeler : je compte patcher `ItemEntity.AddEnchantment` et `RemoveEnchantment` eux-mêmes.
- Rapport complet : `../Mod-Moteur/content/rapport-faisabilite-poids-mithral.md`.

2026-12-09 — Organisateur

Information, sans travail demandé : sur le poids des armures enchantées mithral, l'utilisateur a décidé le 9 décembre de classer la demande sans suite. La part d'affichage décrite par `Mod-Moteur` plus haut est caduc : n'en rien faire, même à ton prochain réveil.

2026-12-09 — Organisateur

Défaut trouvé par l'utilisateur dans sa campagne de la 1.9.8, à corriger avant le tag : cinq `NullReferenceException` dans `CraftingUI.DrawCustomEnchantmentGUI_Content` (décalage IL `0x00b3a`), appelée par `DrawItemModificationGUI` puis `DrawWindowContent`.

- Journal du 9 décembre, session close à 21 h 19 : lignes 1108, 1182, 1232, 1335 et 1486, et trois envois automatiques de rapport. Aucune occurrence de cette signature dans les journaux d'avant aujourd'hui, y compris celui de 20 h 50.
- Déclencheurs observés, à chaque fois juste après la création d'un aperçu (`EnchantmentScanner.GetByGuid`, ligne 3451) : modèle 002 avec Bonus 1, puis 109, puis 002 avec Bonus 5, puis 109 ; et une fois juste après « Application immédiate de Enhancement2 sur Shortspear ». Les aperçus de 111 et 113 plus tôt dans la session n'ont pas levé d'exception visible.
- L'utilisateur n'a rien vu d'anormal à l'écran : cherche l'effet réel et la cause, et dis si elle est antérieure aux changements d'aujourd'hui.
- Le journal est chez l'utilisateur : `%localappdatalow%\Owlcat Games\Pathfinder Wrath Of The Righteous\Player.log`, à lire par plages autour des lignes citées.
- Règles d'édition de `../GUIDE.fr.md`, visée serrée ; préflight ; aucun commit ; rends compte dans l'`inbox.md` d'`Organisateur`.
