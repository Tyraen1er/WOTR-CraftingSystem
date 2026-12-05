# Documentation du nid Retours-Utilisateurs

Le réseau des nids et la carte des périmètres sont décrits dans `../Organisateur/documentation.md` : ne pas les recopier ici.

## Registre

- `content/bugs.md` : un bug par entrée — identifiant `BUG-NNN`, date, signalant, contexte (version du mod, version du jeu, autres mods), statut (ouvert / routé / corrigé / fermé), nid responsable, version du correctif déployé.
- Avant de router ou d'inscrire un bug, le confronter au dépôt : `git tag` donne les commits de sortie (1.1 à 1.9.5) et `git log --date=short` l'historique ; un commit postérieur au dernier tag n'est pas publié. Les correctifs du 05/12/2026 ne sont ni commités ni publiés. Version à venir : 1.9.6, tag posé par `Distribution` après commit et push d'`Organisateur`, à la demande de l'utilisateur ; à sa sortie, consigner 1.9.6 comme version de correctif des bugs « non publiés ».
- Campagne de tests en jeu : `../../tests/RegressionCampaign_1.9.5_to_unreleased.md` (consignes, tableau « Résultats » du 05/12/2026, journal du jeu via `tests/ExtractCraftingLogSignals.ps1`).

## Sources de retours

- Page Nexus du mod : <https://www.nexusmods.com/pathfinderwrathoftherighteous/mods/1002> — onglet Posts et traqueur de bugs. Dernière version publiée : 1.9.5 (30/05/2026).
- Derniers commentaires traités : lus dans leur ensemble les 04 et 05/12/2026, jusqu'au message #181114314 (2026-12-04 18:06 UTC). Pour la prochaine relecture, `SINCE` vaut `2026-12-04T18:07:00Z`.
- GitHub : pull requests bienvenues (code) et contributions directes aux CSV ou JSON (voir la section Contributions du README).
- Contributeurs : Tyrtyt21 (rapports de bugs, traduction russe, suggestions) ; Boots51magee (aide bénévole aux joueurs : installation, déséquipement, échelle de l'interface) ; tommas666 (rapport de bug précis et correctif proposé pour BUG-001, retiré depuis).
- Questions de joueurs revenant dans les commentaires : installation (UMM, ModFinder, prérequis), installation en cours de partie — possible, mais retirer le mod après usage casse la sauvegarde —, objets équipés à déséquiper avant de les confier à Garms, échelle de l'interface dans les réglages UMM, renommage en conflit avec le réglage « Dynamic Item Naming » de Tabletop Tweaks Base.

### Lire les commentaires Nexus

Suivre `documentation/lire-commentaires-nexus.md` : procédure prête à l'emploi, script compris. En bref : `webfetch` ne rend au plus que la première page, les autres passent par `execute`, tout script local est bloqué par Cloudflare, et l'accès automatique peut lui-même être refusé pour un temps, quel que soit l'outil — le collage par l'utilisateur reste le repli.

## Documentation joueur

Depuis l'arbitrage d'`Organisateur` du 05/12/2026, ce nid rédige la documentation joueur (règles dans `intent.md`) : la section « Installation and Usage » du `README.md`, `FAQ.md` et `CHANGELOG.md` à la racine du dépôt. Les deux derniers fichiers n'existaient pas au 05/12/2026.

- Langue : celle du README, l'anglais.
- Faits établis par lecture de code, à citer plutôt qu'à recopier : installation et sauvegardes dans `../Mod-Moteur/documentation.md` (« Sauvegardes et installation ») ; fenêtre d'atelier, réglages, échelle, achats et renommage dans `../Atelier-interface/documentation.md` ; familles d'enchantements personnalisés, pénalité épique et sceptres dans `../Equilibrage/documentation.md` (« Modèles d'enchantements personnalisés »).
- Faits confirmés en jeu le 05/12/2026 (campagne A1 à A9, compléments) : touche rapide réglée dans UMM ; affichage de la fenêtre et de ses libellés, sans texte brut ; objet équipé absent de la fenêtre de dépôt ; deux familles d'enchantements personnalisés (les sept autres s'en déduisent) ; fer froid proposé et appliqué ; effet de sceptre nommé et icôné ; persistance des enchantements au rechargement ; Spellstrike avec une baguette fabriquée, sans consommation d'emplacement (BUG-001, après retrait du correctif proposé par le signalant). Restent à constater, le cas échéant : le réglage « Dynamic Item Naming » de Tabletop Tweaks Base (si le mod est installé) et l'interface en chinois (si la traduction est annoncée).
- À dire dans la FAQ si les sceptres y sont décrits : les métamagies au-delà de la troisième ne sont pas facturées.
- Piège : le filtre de source des enchantements vaut « TTRPG » par défaut ; une ligne de `Enchantments.csv` d'une autre source (ex. `Owlcat+`) n'est pas proposée — cause du BUG-004.
- Changelog : à bâtir sur les tags et l'historique Git, pas sur la mémoire des versions.
- Publication en ligne et commit restent à la demande de l'utilisateur.
- Page Nexus : proposition en anglais dans `content/nexus-description-en.md`, alignée sur ces faits le 05/12/2026 et reprise dans le fichier de travail de l'utilisateur ; la publication reste la sienne.

## Procédure

1. Relire les commentaires : `documentation/lire-commentaires-nexus.md`.
2. Débattre de la pertinence du retour avec l'utilisateur ; rejeter ou transformer en action.
3. Décomposer les retours composites en actions atomiques.
4. Router chaque action vers le nid responsable via son `inbox.md` (table de routage dans `intent.md`) ; exception : la documentation joueur, rédigée par ce nid.
5. Mettre à jour le registre ; après correctif, y consigner la version déployée.
6. Préparer les réponses et textes de vitrine (jamais de publication directe).
