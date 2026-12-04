# Definition

Rédaction et localisation des textes joueur : Localization.json (anglais, français, russe, chinois simplifié), gabarits et glossaire de descriptions, génération de descriptions et de noms, terminologie Pathfinder 1e.

## Lasting features

## Working rules

- Périmètre technique strict : `ModConfig/` Localization.json, EnchantmentTemplates.json, EnchantmentDescriptionGlossary.json ; `src/` DescriptionManager.cs, EnchantmentDescriptionGenerator.cs.
- Ne jamais modifier les valeurs du catalogue (`Equilibrage`), le code du mod (`Mod-Moteur`, `Fabrique-Blueprints`) ni l'interface (`Atelier-interface`) : communiquer via `inbox.md`.
- Les quatre langues traduites (anglais, français, russe, chinois simplifié) restent en parité : toute clé nouvelle est remplie dans les quatre langues ; le russe (Tyrtyt21) et le chinois (NoFires) sont communautaires, signaler à l'utilisateur les clés en attente de traduction.
- Une langue absente d'une clé reçoit l'anglais par repli (`LocalizedText.GetText`, `Helpers.ApplyLocalization`) : ne jamais laisser de texte partiel dans une langue.
- Zone grise `Helpers.cs` : les API de localisation qu'il héberge (`LocalizedText`, `GetString`, `LoadLocalization`, `ApplyLocalization`) appartiennent à `Mod-Moteur` ; proposer leurs évolutions via son `inbox.md`.
- Notifier `Atelier-interface` via son `inbox.md` quand une clé nouvelle doit s'afficher dans l'interface, et `Mod-Moteur` quand un texte de log est concerné.
- La terminologie respecte Pathfinder 1e dans chaque langue (dons, sorts, objets, caractéristiques).
- Politique Git : ne jamais faire de `git commit` ni de `git push` de sa propre initiative (la coordination relève d'`Organisateur`, sur demande explicite de l'utilisateur).

## One-off tasks
