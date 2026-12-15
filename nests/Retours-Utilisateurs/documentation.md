# Documentation du nid Retours-Utilisateurs

Le réseau des nids et la carte des périmètres sont décrits dans `../Organisateur/documentation.md` : ne pas les recopier ici.

## Registre

- `content/bugs.md` : un bug par entrée — identifiant `BUG-NNN`, date, signalant, contexte (version du mod, version du jeu, autres mods), statut (ouvert / routé / corrigé / fermé), nid responsable, version du correctif déployé.
- Avant de router ou d'inscrire un bug, le confronter au dépôt : `git tag` donne les commits de sortie (1.1 à 1.9.6) et `git log --date=short` l'historique ; un commit postérieur au dernier tag n'est pas publié. La 1.9.7 est prête (correctifs de BUG-025, 026 et 027, validés en jeu) ; publication par l'utilisateur, à qui le tag revient.
- Campagne de tests en jeu : `../../tests/RegressionCampaign_1.9.5_to_unreleased.md` (consignes, tableau « Résultats » du 05/12/2026, journal du jeu via `tests/ExtractCraftingLogSignals.ps1`).

## Sources de retours

- Page Nexus du mod : <https://www.nexusmods.com/pathfinderwrathoftherighteous/mods/1002> — onglet Posts et traqueur de bugs. Tags Git : 1.9.6 le 05/12/2026, 1.9.7 le 08/12, 1.9.8 le 10/12 ; la publication Nexus de chaque version revient à l'utilisateur. La 1.9.8 ajoute des fonctionnalités ( enchantement « Additional Force Damage », filtre de source dans l'onglet des enchantements personnalisés) et corrige BUG-028 à BUG-031.
- Derniers commentaires traités : lus dans leur ensemble les 04 et 05/12/2026, jusqu'au message #181114314 (2026-12-04 18:06 UTC). Pour la prochaine relecture, `SINCE` vaut `2026-12-04T18:07:00Z`. La récolte intégrale verbatim des 114 messages (`content/nexus-posts-2026-12-04.md`) a été supprimée le 8 décembre 2026 sur l'ordre de l'utilisateur, sans avoir jamais été commitée : pour une preuve, revenir au fil Nexus avec l'identifiant du message.
- GitHub : pull requests bienvenues (code) et contributions directes aux CSV ou JSON (voir la section Contributions du README). Les issues GitHub ne sont pas une source de ce nid sauf demande de l'utilisateur (constat du 08/12/2026 : #1, #5 et #6 non triées ; #8 traitée en BUG-027).
- Contributeurs : Tyrtyt21 (rapports de bugs, traduction russe, suggestions) ; NoFires (traduction chinoise simplifiée et correctif de localisation, commits 7f69429 et 3ec7a12) ; Boots51magee (aide bénévole aux joueurs : installation, déséquipement, échelle de l'interface) ; tommas666 (rapport de bug précis et correctif proposé pour BUG-001, retiré depuis).
- Questions de joueurs revenant dans les commentaires : installation (UMM, ModFinder, prérequis), installation en cours de partie — possible, mais retirer le mod après usage casse la sauvegarde —, objets équipés à déséquiper avant de les confier à Garms, échelle de l'interface dans les réglages UMM, renommage en conflit avec le réglage « Dynamic Item Naming » de Tabletop Tweaks Base.

### Lire les commentaires Nexus

Suivre `documentation/lire-commentaires-nexus.md` : procédure prête à l'emploi, script compris. En bref : `webfetch` ne rend au plus que la première page, les autres passent par `execute`, tout script local est bloqué par Cloudflare, et l'accès automatique peut lui-même être refusé pour un temps, quel que soit l'outil — le collage par l'utilisateur reste le repli.

## Documentation joueur

Depuis l'arbitrage d'`Organisateur` du 05/12/2026, ce nid rédige la documentation joueur (règles dans `intent.md`) : la section « Installation and Usage » du `README.md`, `FAQ.md` et `CHANGELOG.md` à la racine du dépôt. `CHANGELOG.md` n'existait pas au 05/12/2026.

- Langue : celle du README, l'anglais.
- Style des textes destinés à l'utilisateur ou aux joueurs : jamais de tiret cadratin « — » ; l'utilisateur ne l'emploie pas et n'en veut pas. Ponctuation simple.
- Faits établis par lecture de code, à citer plutôt qu'à recopier : installation et sauvegardes dans `../Mod-Moteur/documentation.md` (« Sauvegardes et installation ») ; fenêtre d'atelier, réglages, échelle, achats et renommage dans `../Atelier-interface/documentation.md` ; familles d'enchantements personnalisés, pénalité épique et sceptres dans `../Equilibrage/documentation.md` (« Modèles d'enchantements personnalisés »).
- Faits confirmés en jeu le 05/12/2026 (campagne A1 à A9, compléments) : touche rapide réglée dans UMM ; affichage de la fenêtre et de ses libellés, sans texte brut ; objet équipé absent de la fenêtre de dépôt ; deux familles d'enchantements personnalisés (les sept autres s'en déduisent) ; fer froid proposé et appliqué ; effet de sceptre nommé et icôné ; persistance des enchantements au rechargement ; Spellstrike avec une baguette fabriquée, sans consommation d'emplacement (BUG-001, après retrait du correctif proposé par le signalant). Restent à constater, le cas échéant : le réglage « Dynamic Item Naming » de Tabletop Tweaks Base (si le mod est installé) et l'interface en chinois (si l'occasion se présente).
- À dire dans la FAQ si les sceptres y sont décrits : les métamagies au-delà de la troisième ne sont pas facturées.
- Navigateur d'icônes : le mod ne lit aucune image ; les icônes proposées sont celles des objets du jeu du même type que l'objet personnalisé, le choix mémorisé étant un identifiant de blueprint (détail dans `../Atelier-interface/documentation.md`). Un joueur ne peut pas ajouter les siennes.
- Piège : le filtre de source des enchantements vaut « TTRPG » par défaut ; une ligne de `Enchantments.csv` d'une autre source (ex. `Owlcat+`) n'est pas proposée — cause du BUG-004.
- Changelog : à bâtir sur les tags et l'historique Git, pas sur la mémoire des versions.
- Publication en ligne et commit restent à la demande de l'utilisateur.
- Page Nexus : en ligne ; la copie de référence est `content/nexus-description-en.md`, base des retouches. Crédits du 05/12/2026 : NoFires (chinois simplifié, correctif de localisation) et tommas666 (rapport Spellstrike et correctif proposé), ligne des langues augmentée du chinois simplifié.

## Procédure

1. Relire les commentaires : `documentation/lire-commentaires-nexus.md`.
2. Débattre de la pertinence du retour avec l'utilisateur ; rejeter ou transformer en action.
3. Décomposer les retours composites en actions atomiques.
4. Router chaque action vers le nid responsable via son `inbox.md` (table de routage dans `intent.md`) ; exception : la documentation joueur, rédigée par ce nid.
5. Mettre à jour le registre ; après correctif, y consigner la version déployée.
6. Préparer les réponses et textes de vitrine (jamais de publication directe).
