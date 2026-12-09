## Open decisions

### E3 — Coût définitif du modèle d'essai 111 ?

D5 d'`Equilibrage` (`../Equilibrage/choices.md`), à trancher après le test en jeu du modèle, en mêlée et à distance.

### E5 — Faut-il livrer l'enchantement d'essai 111 « Attack and Damage Stat » dans la 1.9.8 ?

Faits : il est sur `main`, en `Owlcat+`, avec son coût provisoire (2 points et 8 000 po, l'équivalent d'une altération +2) ; son effet a été confirmé en jeu par l'utilisateur auprès de `Fabrique-Blueprints` ; son coût définitif (`E3`) n'est pas tranché ; il ne paraît que sous les filtres « Owlcat+ » et « Tout ».

- Option a : le livrer tel quel, dit « en essai » dans le changelog ; son coût pourra changer dans une version ultérieure. À choisir si le coût provisoire ne gêne pas.
- Option b : le masquer avant le tag (une ligne de donnée, `Equilibrage`), et le dévoiler quand son coût est tranché.

### E6 — Tag et archive de la 1.9.8 : maintenant, ou après les tests en jeu ?

Faits : les nouveautés de la 1.9.8 (filtre de source, « Additional Force Damage ») n'ont pas été essayées en jeu (tests Y1 à Y7 de la campagne). La procédure de release place la campagne avant le tag ; l'étape 2 de la checklist est la seule décision de l'utilisateur.

- Option a : tout préparer maintenant (version, tag, archive, changelog) ; l'utilisateur publie après ses tests ; en cas de défaut, correctif puis remplacement du tag avant publication. À choisir s'il teste bientôt.
- Option b : préparer maintenant le préflight et le changelog seulement ; version, tag et archive après les tests.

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
