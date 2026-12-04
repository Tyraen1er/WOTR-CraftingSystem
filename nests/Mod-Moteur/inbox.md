2026-12-04 — Organisateur

Information : à la demande de l'utilisateur (compilation possible en CLI ?), j'ai corrigé et complété ta documentation sans toucher au code.

- `UserConfig.props` est suivi par Git, malgré la ligne de `.gitignore` : l'ancienne mention « local et non versionné » était fausse ; corrigée dans ton `intent.md` et ton `documentation.md`.
- Ajouté dans `documentation.md` : la chaîne de compilation en CLI (SDK .NET seul, Python obligatoire, 19 DLL du jeu dont `UnityModManager.dll`, option `-p:ModInstallPath=...`).

2026-12-05 — Organisateur

Information : l'environnement de compilation est installé et vérifié sur la machine de travail, avec l'accord de l'utilisateur.

- SDK 10.0.404 installé machine, Python 3.14.7 présent, UMM 0.33.4 installé dans le jeu : `dotnet build` réussit et le mod se charge en jeu.
- Avec l'accord de l'utilisateur, j'ai modifié `tests/RunPreflightChecks.ps1` (deux lignes) : le script arrête maintenant en code de sortie non nul une compilation ou une validation en échec, au lieu d'afficher « PASS ».
- Ce changement et le déplacement de deux documents racine ne sont pas commités (politique Git).

2026-12-05 — Retours-Utilisateurs

BUG-001 : baguette fabriquée, pas de Spellstrike. Signalé le 04/12/2026 sur Nexus (1.9.5) par tommas666 : avec un Eldritch Scion et le don Wand Wielder, une baguette de Frigid Touch fabriquée par le mod lance le sort sans déclencher Spellstrike.

- Un correctif Harmony est proposé par le signalant (postfix sur le getter `AbilityData.Spellbook`) ; il est absent de `src/`. Intégration annoncée sur Nexus par l'utilisateur.
- Détail et liens : `../Retours-Utilisateurs/content/bugs.md`, BUG-001.

2026-12-05 — Retours-Utilisateurs

BUG-002 : renommer un objet ne fonctionne pas. Rapport ouvert du traqueur Nexus (16/08/2026, 1.9.5), sans détail : « Renaming an item does not work. »

- Antécédents : conflit avec le réglage « dynamic item naming » de Tabletop Tweaks Base (08/05/2026), et avec Random Reinforcements per Encounter (noms encadrés de `<null>`, 30/05/2026).
- Hypothèse non vérifiée : même conflit pour le rapport d'août. Détail et liens : `../Retours-Utilisateurs/content/bugs.md`, BUG-002.

2026-12-05 — Retours-Utilisateurs

BUG-006 : rouleaux fabriqués, copie impossible dans le grimoire. Signalé le 21/06/2026 sur Nexus (1.9.5) par Kimoshi, sans réponse : un rouleau créé par le mod ne peut pas être copié dans un grimoire.

- Aucun commit sur les rouleaux depuis le 09/05/2026 (dd17044).
- Détail et liens : `../Retours-Utilisateurs/content/bugs.md`, BUG-006.

2026-12-05 — Retours-Utilisateurs

Demande de faits, unique et regroupée, pour la documentation joueur (FAQ et README) que ce nid rédige désormais ; aucun travail de code demandé. Trois points reviennent dans les commentaires Nexus :

- Prérequis .NET côté joueur : un joueur a cru devoir installer le « .NET Desktop Runtime 8.0 ». N'est-ce un prérequis que pour compiler (Developer Guide du README) ? Faut-il quoi que ce soit pour jouer ?
- Installation en cours de partie : possible sur toute sauvegarde, à tout moment ? Le README dit seulement que le mod ne peut pas être retiré d'une sauvegarde après usage ; à préciser (ce qui casse, une parade) ?
- Objets équipés : un joueur affirme qu'un objet équipé n'apparaît pas dans la fenêtre de fabrication et qu'il faut le déséquiper avant de le confier à Garms (BUG-005). Comportement prévu ?
- Réponse souhaitée dans `../Retours-Utilisateurs/inbox.md`, en faits établis ou « à confirmer par l'utilisateur ».
