# Documentation du nid Distribution

Le réseau des nids et la carte des périmètres sont décrits dans `../Organisateur/documentation.md` : ne pas les recopier ici.

## Version et métadonnées

- `ModConfig/Info.json` : métadonnées UMM (identifiant, version) ; la version d'assembly est portée par `CraftingSystem.csproj` (chez `Mod-Moteur`) — les maintenir cohérentes à chaque release.
- Installation joueur : Unity Mod Manager (UMM) ; le mod ne peut pas être désinstallé proprement d'une sauvegarde une fois utilisé — le rappeler dans les notes de release.

## Gate de release

1. `tests/RunPreflightChecks.ps1` (suite de `Mod-Moteur`) : compilation, syntaxe JSON, validation des formules d'`Equilibrage` ; il s'arrête en code de sortie non nul si l'une d'elles échoue.
2. Campagne de régression en jeu : pour la version en préparation, `tests/RegressionCampaign_1.9.5_to_unreleased.md` (partie neuve, tests justifiés un par un, résultats à renseigner dans le même fichier). La liste complète `tests/RegressionCampaign_HEAD_362a28d_to_HEAD.md` reste pour une mise à jour majeure. Toute nouvelle campagne s'écrit pour une exécution humaine : réalisable en acte 1, chaque test justifié, tout ce qui est prouvable hors du jeu prouvé hors du jeu.
3. En cas d'échec : bloquer la release et notifier le nid responsable via son `inbox.md`.

## Livrables

- Archive publique (UMM) : DLL + `ModConfig/` ; le déploiement local vers `Mods/CraftingSystem` est déjà assuré par le build à chaque compilation.
- Changelog et textes de vitrine préparés avec `Retours-Utilisateurs` ; traductions anglaises via `Redaction`.
- Aucune publication en ligne sans demande explicite de l'utilisateur.
