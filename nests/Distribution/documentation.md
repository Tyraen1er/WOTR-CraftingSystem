# Documentation du nid Distribution

Le réseau des nids et la carte des périmètres sont décrits dans `../Organisateur/documentation.md` : ne pas les recopier ici.

## Procédure de release (checklist, dans l'ordre)

Chaque étape est faite à la demande de l'utilisateur pour la version concernée. L'utilisateur décide seul des étapes 1, 2, 8 et 9.

1. **Commit et push du travail en cours** : relève d'`Organisateur`. Vérifier avant de continuer que `main` = `origin/main` (vérifié par `git ls-remote origin main`) et que l'arbre de travail est propre hors `nests/`.
2. **Campagne de régression en jeu** : exécutée par l'utilisateur selon le protocole « Gate de release » ci-dessous ; un échec bloque la release, sauf décision explicite de l'utilisateur de le traiter comme non d'actualité ou comme défaut connu.
3. **Préflight** : `powershell -NoProfile -ExecutionPolicy Bypass -File tests/RunPreflightChecks.ps1` ; il doit afficher « Preflight checks: PASS » en code de sortie 0.
4. **Version** : passer `"Version"` de `ModConfig/Info.json` à la nouvelle version.
5. **Commit de version et tag** : ne stageant que `ModConfig/Info.json` (jamais `-a` ni `-A`, les fichiers de nids non commités restent hors du commit) :
   - `git add ModConfig/Info.json`
   - `git commit -m "chore(release): bump version to X.Y.Z"`
   - `git push origin main`
   - `git tag X.Y.Z` puis `git push origin X.Y.Z`
   - vérifier : `git ls-remote origin main refs/tags/X.Y.Z` donne deux fois le même commit.
   - Relancer le préflight après le commit si le build date d'avant : c'est lui qui compile la DLL de l'archive.
6. **Archive** : `C:\Users\emman\Downloads\CraftingSystem-X.Y.Z.zip`, contenant un dossier `CraftingSystem/` et les onze fichiers de `@(ModFiles)` du csproj — `bin\Release\CraftingSystem.dll` et dix fichiers de `ModConfig/` (`Info.json`, `Localization.json`, `Enchantments.json`, `EnchantmentTemplates.json`, `EnchantmentDescriptionGlossary.json`, `CustomEnchants_Components.json`, `CustomEnchants_Enchantments.json`, `CustomEnchants_Blueprints.json`, `SpellCache.json`, `buyable_accessories.json`). Ni `.pdb`, ni `settings.json`, ni `CustomEnchants.json` (non lu par le mod), ni sous-dossier `ModConfig/`. Copier dans `C:\Users\emman\AppData\Local\Temp\opencode\CraftingSystem-X.Y.Z\CraftingSystem`, `Compress-Archive`, puis vérifier la liste des entrées, `"Version"` dans `Info.json` et calculer le SHA-256.
7. **Changelog** : brouillons FR (pour l'utilisateur) et EN (pour Nexus) dans `content/changelog-X.Y.Z.md`, à partir de `git log <tag précédent>..HEAD` et de `../Retours-Utilisateurs/content/bugs.md`. Rappeler dans les notes que le mod ne se retire pas proprement d'une sauvegarde. Faire relire par l'utilisateur avant publication.
8. **Release GitHub** (utilisateur) : créer la release depuis le tag, y joindre le zip et le changelog EN.
9. **Publication Nexus** (utilisateur) : upload du zip, texte de la page et annonces préparés avec `Retours-Utilisateurs`.

## Conventions

- Tags légers nommés « 1.9.x » (sans « v »), posés sur `main` au commit qui porte la version dans `Info.json`.
- `<Version>` de `CraftingSystem.csproj` est resté à 0.1.0 sur toutes les releases (la DLL s'annonce 0.0.0.0) : la version visible est celle d'`Info.json`. Ne pas l'aligner sans décision de `Mod-Moteur`.
- `Enchantments.json` est généré par le build à partir d'`Enchantments.csv` et n'est pas versionné : toujours repartir d'un build récent.
- `Repository.json` n'est pas versionné ; `Info.json` désigne pourtant celui de `main` pour les mises à jour UMM. La sortie manuelle n'en dépend pas.
- Installation joueur : Unity Mod Manager (UMM).

## Gate de release

1. `tests/RunPreflightChecks.ps1` (suite de `Mod-Moteur`) : compilation, syntaxe JSON, validation des formules, test du validateur ; il s'arrête en code de sortie non nul si l'une d'elles échoue.
2. Campagne de régression en jeu, propre à chaque version : celle de la 1.9.6 est `tests/RegressionCampaign_1.9.5_to_unreleased.md` (partie neuve, tests justifiés un par un, résultats renseignés dans le même fichier). La liste complète `tests/RegressionCampaign_HEAD_362a28d_to_HEAD.md` reste pour une mise à jour majeure. Toute nouvelle campagne s'écrit pour une exécution humaine : réalisable en acte 1, chaque test justifié, tout ce qui est prouvable hors du jeu prouvé hors du jeu.
3. En cas d'échec : bloquer la release et notifier le nid responsable via son `inbox.md`.

- Sortie avec tests non joués : la 1.9.7 est sortie alors que V7 et V8 de la campagne n'ont pas été testés, jugés redondants, sur ordre explicite de l'utilisateur. Les noter comme tels dans le tableau de résultats, sans les marquer réussis.
- L'« identifiant du signalant » d'un bug (commentaire Nexus) est souvent absent du registre au moment de la release : ne pas inventer de nom dans le changelog, signaler le manque à l'utilisateur.
