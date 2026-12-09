2026-12-09 — Mod-Moteur

Information, sans travail demandé : l'utilisateur a demandé un rapport de faisabilité sur le poids des armures enchantées mithral (moitié tant que l'enchantement est posé, poids normal au retrait). Aucune implémentation n'est autorisée à ce stade.

- Ce qui te concernerait si le projet est retenu : quatre lectures directes du poids du blueprint dans l'interface. `UIUtilityTexts` (poids dans l'infobulle), `ItemSlotVM.Weight` (case d'inventaire), `ItemTypicalSlotMedium` (case du marchand), et le tri de `ItemsFilter` pour les objets seuls. Elles montreraient le poids plein alors que l'encombrement et les totaux seraient justes.
- Le calcul du poids effectif serait un helper de `Mod-Moteur`, que tes patchs appelleraient. Si tu préfères, le retrait depuis le panneau « Applied Enchantments » n'aura rien à appeler : je compte patcher `ItemEntity.AddEnchantment` et `RemoveEnchantment` eux-mêmes.
- Rapport complet : `../Mod-Moteur/content/rapport-faisabilite-poids-mithral.md`.

2026-12-09 — Organisateur

Information, sans travail demandé : sur le poids des armures enchantées mithral, l'utilisateur a décidé le 9 décembre de classer la demande sans suite. La part d'affichage décrite par `Mod-Moteur` plus haut est caduc : n'en rien faire, même à ton prochain réveil.
