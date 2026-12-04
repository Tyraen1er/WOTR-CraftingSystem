# Documentation du nid Retours-Utilisateurs

Le réseau des nids et la carte des périmètres sont décrits dans `../Organisateur/documentation.md` : ne pas les recopier ici.

## Registre

- `content/bugs.md` : un bug par entrée — identifiant `BUG-NNN`, date, signalant, contexte (version du mod, version du jeu, autres mods), statut (ouvert / routé / corrigé / fermé), nid responsable, version du correctif déployé.
- Avant de router ou d'inscrire un bug, le confronter au dépôt : `git tag` donne les commits de sortie (1.1 à 1.9.5) et `git log --date=short` l'historique ; un commit postérieur au dernier tag n'est pas publié. Dernier commit lu : c8139ca (04/12/2026).

## Sources de retours

- Page Nexus du mod : <https://www.nexusmods.com/pathfinderwrathoftherighteous/mods/1002> — onglet Posts et traqueur de bugs. Dernière version publiée : 1.9.5 (30/05/2026).
- Derniers commentaires traités : lus dans leur ensemble les 04 et 05/12/2026, jusqu'au message #181114314 (2026-12-04 18:06 UTC). Pour la prochaine relecture, `SINCE` vaut `2026-12-04T18:07:00Z`.
- GitHub : pull requests bienvenues (code) et contributions directes aux CSV ou JSON (voir la section Contributions du README).
- Contributeurs : Tyrtyt21 (rapports de bugs, traduction russe, suggestions) ; Boots51magee (aide bénévole aux joueurs : installation, déséquipement, échelle de l'interface) ; tommas666 (correctif Spellstrike, `BUG-001`).
- Questions de joueurs revenant dans les commentaires : installation (UMM, ModFinder, prérequis), installation en cours de partie — possible, mais retirer le mod après usage casse la sauvegarde —, objets équipés à déséquiper avant de les confier à Garms, échelle de l'interface dans les réglages UMM, renommage en conflit avec le réglage « dynamic item naming » de Tabletop Tweaks Base.

### Lire les commentaires Nexus

Suivre `documentation/lire-commentaires-nexus.md` : procédure prête à l'emploi, script compris. En bref : `webfetch` ne rend au plus que la première page, les autres passent par `execute`, tout script local est bloqué par Cloudflare, et l'accès automatique peut lui-même être refusé pour un temps, quel que soit l'outil — le collage par l'utilisateur reste le repli.

## Documentation joueur

Depuis l'arbitrage d'`Organisateur` du 05/12/2026, ce nid rédige la documentation joueur (règles dans `intent.md`) : la section « Installation and Usage » du `README.md`, `FAQ.md` et `CHANGELOG.md` à la racine du dépôt. Les deux derniers fichiers n'existaient pas au 05/12/2026.

- Langue : celle du README, l'anglais.
- Faits : ne sont affirmés que ceux du README, de la `documentation.md` du nid responsable ou confirmés par l'utilisateur ; le reste fait l'objet d'une demande groupée au nid compétent. Demandes en attente le 05/12/2026 : `Mod-Moteur` (prérequis .NET, installation en cours de partie, objets à déséquiper), `Atelier-interface` (échelle de l'interface, conflit de renommage).
- Changelog : à bâtir sur les tags et l'historique Git, pas sur la mémoire des versions.
- Publication en ligne et commit restent à la demande de l'utilisateur.

## Procédure

1. Relire les commentaires : `documentation/lire-commentaires-nexus.md`.
2. Débattre de la pertinence du retour avec l'utilisateur ; rejeter ou transformer en action.
3. Décomposer les retours composites en actions atomiques.
4. Router chaque action vers le nid responsable via son `inbox.md` (table de routage dans `intent.md`) ; exception : la documentation joueur, rédigée par ce nid.
5. Mettre à jour le registre ; après correctif, y consigner la version déployée.
6. Préparer les réponses et textes de vitrine (jamais de publication directe).
