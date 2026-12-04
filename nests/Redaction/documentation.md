# Documentation du nid Redaction

Le réseau des nids et la carte des périmètres sont décrits dans `../Organisateur/documentation.md` : ne pas les recopier ici.

## Langues

- Jeu (Enhanced Edition 2.7.0x) : huit langues — `enGB`, `frFR`, `ruRU`, `deDE`, `esES`, `itIT`, `ptBR`, `zhCN` (fichiers de `Wrath_Data\StreamingAssets\Localization`).
- Mod : quatre traduites — anglais (langue de repli), français, russe (Tyrtyt21), chinois simplifié (NoFires, PR #9 fusionnée le 4 décembre 2026). Les autres langues du jeu affichent l'anglais.
- Forme commune : une clé, une entrée par langue ; les gabarits portent en plus `COMP_TYPE`. Les placeholders `<Type>`, `<Value>`… doivent être identiques d'une langue à l'autre.

## Fichiers et mécanismes

- `ModConfig/Localization.json` (328 clés) : interface UMM et logs. Fusionné avec `ModConfig/EnchantmentDescriptionGlossary.json` (218 clés) par `Helpers.LoadLocalization` au démarrage du mod, puis réappliqué dans le postfix de `BlueprintsCache.Init` (`Main.cs`). Le journal du jeu annonce « Applied localization for <langue> : 546 strings » quand tout est chargé.
- `Helpers.GetString(key, fallback)` lit la clé dans la langue courante (`token[locale] ?? token["enGB"] ?? "Translation Error"`).
- `ModConfig/EnchantmentTemplates.json` (252 gabarits) : lus en UTF-8 par `EnchantmentScanner.Load` dans des `DescriptionTemplate : LocalizedText` ; `EnchantmentDescriptionGenerator.GetLocalizedTemplate` appelle `GetText(locale)`.
- `LocalizedText` (dans `Helpers.cs`, chez `Mod-Moteur`) : un champ par langue du jeu et `GetText(locale)`, repli sur `enGB`. Toute classe de données traduisible en hérite (`DescriptionTemplate`, `EnumOverrideData`) : ajouter une langue dans les JSON ne demande aucun changement de code.
- `DescriptionManager.cs` : noms et descriptions localisés, texte dynamique des sortilèges via les clés `ui_spellcasting_name` et `ui_spellcasting_desc`. Ce sont des chaînes de format : les placeholders `{0}` à `{3}` doivent rester intacts dans chaque langue, sous peine d'exception à l'affichage.
- Les textes des accessoires vierges (`ui_blank_suffix`, `ui_blank_desc`) vivent ici mais sont affichés par `ItemScanner.cs` (`Fabrique-Blueprints`).
- Le générateur automatique de noms d'objets (fondé sur les enchantements actifs) vit dans `NamingItem.cs`, côté `Atelier-interface`.

## Pièges

- Clés en double : en cas de doublon, seul le **dernier** exemplaire est lu (vérifié avec la Newtonsoft.Json 8.0 du jeu). Les doublons hérités ont été supprimés le 5 décembre 2026 (37 blocs dans `Localization.json`, 2 dans le glossaire) sans changer aucun texte affiché ; ne pas réintroduire de clé en double — une clé, un seul emplacement.
- `RunPreflightChecks.ps1` lit `Localization.json` avec `-Encoding UTF8` ; sans cela, PowerShell 5.1 décode mal le cyrillique et le chinois.
