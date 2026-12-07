# Décompiler le jeu en référence C# (`WOTR-code/`)

Procédure de `Fabrique-Blueprints`, validée le 5 décembre 2026 (SDK .NET 10, `ilspycmd` 11.2).

## À quoi ça sert

`WOTR-code/` est le code C# décompilé des assemblys du jeu que le mod référence : un dossier par assembly (`Assembly-CSharp`, `Assembly-CSharp-firstpass`, `Owlcat.*`, modules Unity d'IMGUI, `UniRx`…), un fichier par type, rangés par espace de noms. C'est la source de vérité sur les types, signatures et mécanismes **de la version installée**, à consulter avant d'écrire un patch Harmony ou un appel à l'API du jeu.

Elle n'est ni compilée (`WOTR-code\**` est exclu par `DefaultItemExcludes` dans `CraftingSystem.csproj`) ni versionnée (ligne `WOTR-code/` du `.gitignore`). C'est le code d'Owlcat : le lire, s'en inspirer, ne jamais le recopier dans `src/` ni le diffuser.

## Lire avec parcimonie

La référence pèse 33 Mo et 15 000 fichiers : une lecture inconsidérée remplit le contexte d'un agent sans rien lui apprendre de plus. Le 5 décembre 2026, une enquête de bug y a consommé plus de 400 000 caractères en un tour, sans correctif.

- Chercher avant de lire : un type par son nom de fichier (glob `**/ItemEntity.cs`) ou par la liste (`dotnet ilspycmd -l c`) ; un membre par grep dans le seul fichier du type.
- Lire la plage utile avec `offset` et `limit`, jamais le fichier entier ; ne pas relire un fichier déjà lu : s'appuyer sur ce qu'on en a retenu ou affiner la recherche.
- Un appel à l'API du jeu demande presque toujours deux ou trois types au plus ; au-delà, c'est l'hypothèse qu'il faut revoir, pas la lecture qu'il faut étendre.
- Ne pas coller d'extrait du jeu dans les fichiers du nid : citer le type et le membre.
- Les mêmes règles valent pour les gros fichiers du mod (`CustomEnchantmentsBuilder.cs`, `CraftingUI.cs`, `EnchantmentDescriptionGenerator.cs`, les JSON de `ModConfig/`) et pour les dumps de `WOTR-code/` : grep d'abord, plage utile ensuite.

## Générer ou régénérer

Prérequis : SDK .NET installé (voir `../Mod-Moteur/documentation.md`) et jeu installé. L'outil et sa version sont fixés par `dotnet-tools.json` à la racine du dépôt ; le script fait le `dotnet tool restore` lui-même.

```powershell
.\tests\Decompile-GameReference.ps1                                   # chemin du jeu lu dans UserConfig.props
.\tests\Decompile-GameReference.ps1 -ManagedPath "<jeu>\Wrath_Data\Managed"
```

- Durée constatée : 16 assemblys, 15 226 fichiers, 32,5 Mo, une quinzaine de secondes, zéro erreur ; `Assembly-CSharp` seul fait 10 150 fichiers en 8 à 12 s.
- Le script refuse de démarrer si le dossier de sortie n'est pas ignoré par Git ou s'il est dans `src/`. Il ne touche pas aux autres sous-dossiers de `WOTR-code/`.
- À relancer après chaque mise à jour du jeu : premier temps de la procédure « Après une mise à jour du jeu » de `../documentation.md`.

## S'en servir

- **Lire un type** : `WOTR-code/Assembly-CSharp/Kingmaker/Items/ItemEntity.cs` — le chemin reflète l'espace de noms ; les types imbriqués sont dans le fichier de leur type englobant.
- **Trouver un nom complet** : chercher un nom de fichier dans `WOTR-code/` (glob `**/ItemEntity.cs`), ou lister : `dotnet ilspycmd -l c "<Managed>\Assembly-CSharp.dll" | Select-String <Nom>`. Les espaces de noms réels diffèrent souvent de ce qu'on croit se rappeler : `BlueprintItemEquipment` est dans `Kingmaker.Blueprints.Items.Equipment`.
- **Décompiler un seul type** sans la référence complète : `dotnet ilspycmd -r "<Managed>" -t <Nom.Complet> "<Managed>\Assembly-CSharp.dll"`.
- **Recherches** : une recherche lancée à la racine du dépôt ignore `WOTR-code/` (c'est voulu, elle ne renvoie que le mod) ; pour chercher dans le jeu, viser explicitement `WOTR-code/`. Ne jamais ajouter de `.gitignore` dans ce dossier : il le rendrait invisible aux outils de recherche.

## Blueprints vanilla

Les blueprints du jeu sont dans `<jeu>\blueprints.zip`, lisible directement par le `zipfile` de Python (la bibliothèque .NET échoue sur cette archive). `WOTR-code/blueprints-vanilla/extract_blueprints.py` y travaille de trois façons, et écrit toujours à côté de lui : `[motif]` extrait les `.jbp` dont le nom correspond au motif ; `--asset-id <guid>` cherche par `AssetId` dans le contenu et affiche composants, enchantements et capacités ; `--scan-accessories <buyable_accessories.json>` bâtit le bilan de ce que confère chaque original d'une liste (rapport JSON). Six blueprints de sceptres métamagiques y sont extraits pour BUG-003 : Piercing et Intensified mineurs (objet, buff, capacité).

## Ce que la référence ne couvre pas

- Les autres mods (ToyBox, Tabletop Tweaks…) : sources publiques à cloner hors dépôt si besoin, jamais dans `WOTR-code/`.
- Les assemblys non listés dans le script (`-Assemblies` pour en ajouter) : `0Harmony`, `Newtonsoft.Json` (version 8.0 du jeu), `UnityModManager`.
