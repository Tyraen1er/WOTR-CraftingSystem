# Documentation du nid Redaction

Le réseau des nids et la carte des périmètres sont décrits dans `../Organisateur/documentation.md` : ne pas les recopier ici.

## Langues

- Jeu (Enhanced Edition 2.7.0x) : huit langues — `enGB`, `frFR`, `ruRU`, `deDE`, `esES`, `itIT`, `ptBR`, `zhCN` (fichiers de `Wrath_Data\StreamingAssets\Localization`).
- Termes officiels : ces fichiers sont des correspondances clé → texte, identiques ligne à ligne ; chercher la chaîne enGB dans `enGB.json`, puis sa clé dans chaque `<locale>.json`, donne la traduction officielle (ex. Weapon Finesse = Attaque en finesse / Искусное владение оружием / 武器娴熟 ; Unarmed Strike = Attaque à mains nues / Безоружный удар / 徒手击打).
- Mod : quatre traduites — anglais (langue de repli), français, russe (Tyrtyt21), chinois simplifié (NoFires, PR #9 fusionnée le 4 décembre 2026). Les autres langues du jeu affichent l'anglais.
- Forme commune : une clé, une entrée par langue ; les gabarits portent en plus `COMP_TYPE`. Les placeholders `<Type>`, `<Value>`… doivent être identiques d'une langue à l'autre.

## Fichiers et mécanismes

- `ModConfig/Localization.json` (332 clés) : interface UMM et logs. Fusionné avec `ModConfig/EnchantmentDescriptionGlossary.json` (218 clés) par `Helpers.LoadLocalization` au démarrage du mod, puis réappliqué dans le postfix de `BlueprintsCache.Init` (`Main.cs`). Le journal du jeu annonce « Applied localization for <langue> : 550 strings » quand tout est chargé.
- `Helpers.GetString(key, fallback)` lit la clé dans la langue courante (`token[locale] ?? token["enGB"] ?? "Translation Error"`).
- `ModConfig/EnchantmentTemplates.json` (252 gabarits) : lus en UTF-8 par `EnchantmentScanner.Load` dans des `DescriptionTemplate : LocalizedText` ; `EnchantmentDescriptionGenerator.GetLocalizedTemplate` appelle `GetText(locale)`. Le générateur emploie le **premier** gabarit dont `COMP_TYPE` correspond au composant (`FirstOrDefault`) : un `COMP_TYPE` répété laisse les suivants morts.
- `LocalizedText` (dans `Helpers.cs`, chez `Mod-Moteur`) : un champ par langue du jeu et `GetText(locale)`, repli sur `enGB`. Toute classe de données traduisible en hérite (`DescriptionTemplate`, `EnumOverrideData`) : ajouter une langue dans les JSON ne demande aucun changement de code.
- `DescriptionManager.cs` : noms et descriptions localisés, texte dynamique des sortilèges via les clés `ui_spellcasting_name` et `ui_spellcasting_desc`. Ce sont des chaînes de format : les placeholders `{0}` à `{3}` doivent rester intacts dans chaque langue, sous peine d'exception à l'affichage.
- Descriptions manuelles : clé `desc_<nom du blueprint>` dans `Localization.json`, lue par `DescriptionManager` après le texte officiel du jeu et avant la génération ; restituée comme `DescriptionSource.Official`, car l'interface ne gère que `Official` et `Generated`. Première clé : `desc_UnarmedAgileEnchantment` (anglais repris tel quel de la colonne Description d'`Enchantments.csv`, l. 1661, chez `Equilibrage` — garder les deux en accord).
- Infobulles d'objets : le bloc « Magical Powers » des enchantements appliqués vient de `TooltipPatches.cs` (Atelier-interface), qui affiche toute description (manuelle ou générée) quand le blueprint n'a pas de `m_Description` côté jeu. Sur décision de l'utilisateur, la note de développement des créateurs du jeu (`Comment`, quatrième recours de `DescriptionManager`) en est exclue : elle n'est servie que sur les autres écrans.
- Modèles d'enchantements personnalisés : nom par `BaseName`/`NameCompleted` (objets par langue, variables `{Param}` remplacées par le libellé résolu), description statique par `EnchantDescKey` → clé `desc_custom_<EnchantId>` (première : 111, test « caractéristique de toucher et de dégâts » ; pas de substitution de variable dans les descriptions). Les blocs JSON des modèles vivent chez `Equilibrage`, les textes d'ici.
- Libellés d'énumérations des paramètres : clés `ui_enum_<NomPascal>`, demandées par le code avec le nom C# exact (`CustomStrings`, chez `Mod-Moteur`, est sensible à la casse). Les six caractéristiques ont été renommées depuis des minuscules mortes le 9 décembre 2026 et Constitution corrigé en « Телосложение » (terme du jeu). Alternative par modèle : `EnumOverrides` — double emploi à éviter. Écart signalé à `Fabrique-Blueprints` : sans `EnumOverrides`, `EnchantmentScanner.cs` résout via `energy_` au lieu d'`ui_enum_`, contrairement au builder.
- Étiquettes de paramètres dans le sélecteur : clés `ui_param_<nom en minuscules, espaces en soulignés>` (modèle 113 : `ui_param_dicecount`, `ui_param_dicetype`) ; un libellé absent affiche le nom brut du paramètre.
- Les textes des accessoires vierges (`ui_blank_suffix`, `ui_blank_desc`) vivent ici mais sont affichés par `ItemScanner.cs` (`Fabrique-Blueprints`).
- Le générateur automatique de noms d'objets (fondé sur les enchantements actifs) vit dans `NamingItem.cs`, côté `Atelier-interface`.

## Pièges

- Clés en double : en cas de doublon, seul le **dernier** exemplaire est lu (vérifié avec la Newtonsoft.Json 8.0 du jeu). Les doublons hérités ont été supprimés le 5 décembre 2026 (37 blocs dans `Localization.json`, 2 dans le glossaire) sans changer aucun texte affiché ; ne pas réintroduire de clé en double — une clé, un seul emplacement.
- `RunPreflightChecks.ps1` lit `Localization.json` avec `-Encoding UTF8` ; sans cela, PowerShell 5.1 décode mal le cyrillique et le chinois.
