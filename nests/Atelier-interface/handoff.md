# Handoff — session du 09/12/2026

- Session du 09/12 sur ordre d'`Organisateur` (filtre de source de l'onglet des personnalisés) ; aucun commit. Aucune décision ouverte dans `choices.md`.
- Écrit dans `src/CraftingUI.cs` : règle unique `IsSourceAllowed` (lignes 2567-2577), servie par la liste classique (2556) et par les modèles personnalisés (2992) ; `IsEnumValueMasked` (3592-3602) et son usage dans `DrawEnumSelector` (3620, 3640, 3705-3711). Préflight PASS, mod déployé.
- Compte rendu déposé dans l'`inbox.md` d'`Organisateur` : l'ajout hors arbitrage (bascule de la valeur courante) et le point non traité (modèle sélectionné avant changement de filtre) y sont signalés.
- À faire : confirmer en jeu (modèles 111 et 113 sous chaque filtre), puis cocher la fonctionnalité dans `intent.md` ; le masquage des valeurs d'énumération reste inessayable tant qu'`Equilibrage` ne fournit pas de données.
- État antérieur : BUG-005 traité par la documentation seule (FAQ à vérifier une fois rédigée) ; BUG-023 (infobulle « Unarmed Agile ») validé en jeu le 05/12/2026.
- Rien ne bloque. `inbox.md` est vide.
