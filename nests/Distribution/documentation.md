# Documentation du nid Distribution

Le réseau des nids et la carte des périmètres sont décrits dans `../Organisateur/documentation.md` : ne pas les recopier ici.

## Version et métadonnées

- `ModConfig/Info.json` : métadonnées UMM (identifiant, version) ; la version d'assembly est portée par `CraftingSystem.csproj` (chez `Mod-Moteur`) — les maintenir cohérentes à chaque release.
- Installation joueur : Unity Mod Manager (UMM) ; le mod ne peut pas être désinstallé proprement d'une sauvegarde une fois utilisé — le rappeler dans les notes de release.

## Gate de release

1. `tests/RunPreflightChecks.ps1` (suite de `Mod-Moteur`) : compilation, syntaxe JSON, validation des formules d'`Equilibrage` ; il s'arrête en code de sortie non nul si l'une d'elles échoue.
2. Campagne de régression en jeu : suivre la checklist `tests/RegressionCampaign_HEAD_362a28d_to_HEAD.md` et consigner les résultats dans `tests/RegressionResults_HEAD_362a28d_to_HEAD.md` ; renouveler la campagne à chaque série de changements (créer un nouveau document de campagne par série et l'ancien reste en historique).
3. En cas d'échec : bloquer la release et notifier le nid responsable via son `inbox.md`.

## Livrables

- Archive publique (UMM) : DLL + `ModConfig/` ; le déploiement local vers `Mods/CraftingSystem` est déjà assuré par le build à chaque compilation.
- Changelog et textes de vitrine préparés avec `Retours-Utilisateurs` ; traductions anglaises via `Redaction`.
- Aucune publication en ligne sans demande explicite de l'utilisateur.
