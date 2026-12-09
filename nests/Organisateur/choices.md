## Open decisions

### E3 — Coût définitif du modèle d'essai 111 ?

D5 d'`Equilibrage` (`../Equilibrage/choices.md`), à trancher après le test en jeu du modèle, en mêlée et à distance.

## Projects on hold

### Campagne de tests en partie neuve (1.9.5 → version en préparation)

Jouée par l'utilisateur le 5 décembre 2026 ; résultats dans `tests/RegressionCampaign_1.9.5_to_unreleased.md`. Puis résolution menée par `Organisateur`, en réveillant les nids l'un après l'autre sur l'ordre de l'utilisateur, et application de ses décisions. État final :

- Correctifs validés en jeu, non commités, non publiés : BUG-001 (par retrait du correctif du signalant), BUG-003, BUG-004.
- BUG-023 (« Unarmed Agile ») : réservé à l'amulette, décrit dans quatre langues, description ajoutée à l'infobulle de l'objet, note de développement exclue de ce bloc ; validé en jeu par l'utilisateur le 5 décembre 2026.
- `Redaction` : relecture des textes russe et chinois à demander après publication.
- Décisions ouvertes restantes, facultatives, chez `Fabrique-Blueprints` : corriger et journaliser la pose de la description auto-générée (BUG-024) ; étendre la journalisation des champs introuvables aux autres fichiers.
- `Retours-Utilisateurs` : annonce Nexus de BUG-001 et rédaction de la FAQ, du changelog et de la section « Installation and Usage » du README, avec l'utilisateur.
- `Distribution` : release 1.9.6 et tag Git, qu'il prépare à la demande de l'utilisateur ; le travail en cours lui est remis par un commit et une poussée.

### Outils compagnons hors-jeu

Si des outils externes au mod voient le jour (par ex. un éditeur d'enchantements web pour contributeurs non-développeurs), créer un nid `Utilitaire` sur le modèle KotOR 2.

### Volet créatif élargi

Si l'écriture prend de l'ampleur (guides joueur, lore, descriptions rédigées), scinder `Redaction` à la manière de KotOR 2 (rédaction source / traductions).

### Refonte des zones grises

Trois couplages forcent des lectures croisées, acceptés faute de mieux : l'API de localisation de `Helpers.cs` (`Mod-Moteur`) utilisée par `Redaction` ; le validateur d'`Equilibrage` qui reproduit du code de trois nids ; les réglages partagés entre `Main.cs` et `CraftingUI.cs`. À reprendre si les lectures croisées restent coûteuses maintenant que la documentation des réglages a une référence unique.

### État des descriptions d'enchantements

Nettoyage technique mis en réserve le 5 décembre 2026, après le défaut d'infobulle d'« Unarmed Agile ».

- La valeur `Official` de `DescriptionSource` recouvre à la fois le texte du jeu et le texte rédigé à la main ; une valeur `Manual` dédiée, avec ses branches dans `CraftingUI.cs`, donnerait une sémantique exacte (option 2 de `Redaction`).
- Une description générée s'affiche aujourd'hui dans l'infobulle de l'objet même lorsque le jeu a son propre texte pour l'enchantement ; les dédoubonner serait un changement de comportement visible, à décider avec l'utilisateur.
- Décision de l'utilisateur du 5 décembre 2026 : la note de développement inscrite par les créateurs du jeu dans le blueprint ne s'affiche pas dans l'infobulle d'un objet enchanté. Elle concerne 250 enchantements sans description officielle ; la liste de l'atelier continue de la montrer.

### Journalisation de la réflexion

Pistes mises en réserve le 7 décembre 2026, après BUG-026 et l'extension de la journalisation décidée par l'utilisateur.

- Les erreurs de champ introuvable s'écrivent à chaque accès ; si un champ manque, une même ligne peut apparaître des centaines de fois au chargement. N'écrire qu'une fois par membre, chez `Fabrique-Blueprints` comme chez `Mod-Moteur`.
- La journalisation couvre `CustomEnchantmentsBuilder.cs`, `ItemScanner.cs`, `CustomItemBuilder.cs` et `Helpers.cs`. `InventoryHandler.cs`, `CraftingCore.cs` et `DialogActions.cs` contiennent encore des accès par réflexion silencieux.
