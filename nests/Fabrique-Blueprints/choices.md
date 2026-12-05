## Open decisions

### D2 — Faut-il corriger puis journaliser la pose de la description auto-générée ?

- Fait : dans `CustomEnchantmentsBuilder`, quand un modèle n'a pas de description statique, le texte généré est posé par `bp.GetType().GetField("m_Description")`, puis un test `!= null` passe en silence. Pour un objet, ne pas trouver est normal (il porte `m_DescriptionText`). Pour un buff, un don ou une capacité, le champ est privé dans leur classe de base `BlueprintUnitFact`, que cette recherche n'atteint pas : la description générée ne serait jamais posée pour eux.
- Ce point n'est pas vérifié en jeu ; il se déduit de la lecture du code et du fait que les lignes voisines passent par `typeof(BlueprintUnitFact)` pour le même champ.
- Option a — chercher le champ sur `BlueprintUnitFact` comme les lignes voisines, puis journaliser. Les descriptions générées apparaîtraient là où elles n'apparaissaient pas : changement de texte affiché, à voir avec `Equilibrage` et `Redaction`.
- Option b — journaliser sans corriger. Le défaut, s'il existe, sort dans le journal, peut-être en grand nombre.
- Option c — laisser tel quel.
- Suggestion : vérifier d'abord en jeu si des buffs, dons ou capacités de la fabrication affichent une description ; puis option a s'il en manque.

### D3 — Étendre la journalisation des champs introuvables aux autres fichiers ?

- Fait : la journalisation `[CUSTOM_ENCHANTS]` couvre `src/CustomEnchantmentsBuilder.cs` seul, comme demandé. Le même passage en silence existe dans `src/Helpers.cs` (`CreateString` : `m_Key`, `Shared`) et `src/CustomItemBuilder.cs` (`m_Icon`).
- Option a — appliquer la même aide à ces deux fichiers. Couverture complète du périmètre ; deux fichiers de plus modifiés.
- Option b — en rester au builder. Rien de plus à tester ; une évolution du jeu sur ces champs resterait muette.
- Suggestion : option a.

## Projects on hold
