# Handoff — session du 09/12/2026

- Session du 09/12 sur ordre d'`Organisateur` : filtre de source de l'onglet des personnalisés, puis bouton « Back » du panneau de modèle ; aucun commit. Aucune décision ouverte dans `choices.md`.
- `src/CraftingUI.cs`, non commité : règle unique `IsSourceAllowed` (2567-2577), servie par la liste classique (2556) et les modèles (2992) ; sortie anticipée sur « Back » (3156-3157) ; `IsEnumValueMasked` (3594-3604) et son usage (3622, 3642, 3707-3713). Préflight PASS à chaque fois, mod déployé.
- Les cinq `NullReferenceException` venaient de « Back » : défaut de mai 2026, sans lien avec les changements du jour, sans effet visible. Compte rendu rendu dans l'`inbox.md` d'`Organisateur`.
- À faire : confirmer en jeu (modèles 111 et 113 sous chaque filtre ; « Back » depuis un panneau de modèle et depuis l'atelier de sceptres), puis cocher la fonctionnalité dans `intent.md` ; le masquage des valeurs d'énumération reste inessayable sans donnée d'`Equilibrage`.
- État antérieur : BUG-005 traité par la documentation seule (FAQ à vérifier une fois rédigée) ; poids des armures mithral classé sans suite, n'en rien faire.
- Rien ne bloque. `inbox.md` est vide.
