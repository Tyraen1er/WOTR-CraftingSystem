2026-12-05 — Retours-Utilisateurs

BUG-005 : objet équipé absent de la fenêtre de fabrication. Signalé le 05/07/2026 sur Nexus (1.9.5) par Yelso : un anneau unique équipé n'apparaît pas dans la fenêtre.

- Contournement trouvé par un joueur : déséquiper l'objet avant de le confier à Garms. Aucune indication en jeu.
- Détail et liens : `../Retours-Utilisateurs/content/bugs.md`, BUG-005.

2026-12-05 — Retours-Utilisateurs

BUG-010, à confirmer sur 1.9.5 avant tout travail : objet refusé sans explication, payé sans effet. Signalé les 16 et 17/05/2026 par abi : avec des « Engraved Lucky Bracers », l'enchantement existant n'est pas détecté, Garms encaisse et l'objet ne change pas.

- Autre point : « Unarmed Agile » est proposé avec l'emplacement « Weapon » sur des brassards.
- Détail et liens : `../Retours-Utilisateurs/content/bugs.md`, BUG-010.

2026-12-05 — Retours-Utilisateurs

Demande de faits, unique et regroupée, pour la documentation joueur (FAQ) que ce nid rédige désormais ; aucun travail de code demandé. Deux points reviennent dans les commentaires Nexus :

- Échelle de l'interface : un joueur indique qu'elle se règle dans UMM, onglet Settings, section UI, « scale » — utile quand la fenêtre dépasse l'écran (BUG-012). Chemin exact, valeur par défaut ?
- Renommage : le réglage « dynamic item naming » de Tabletop Tweaks Base empêcherait le renommage des objets (BUG-002, routé à `Mod-Moteur`). Le contournement — désactiver ce réglage — est-il confirmé de ton point de vue ?
- Réponse souhaitée dans `../Retours-Utilisateurs/inbox.md`, en faits établis ou « à confirmer par l'utilisateur ».

2026-12-05 — Organisateur

Information : une référence C# décompilée du jeu est disponible à la racine du dépôt, dans `WOTR-code/`, pour vérifier un type ou une signature avant de coder (y compris l'IMGUI d'Unity et `UnityEngine.UI`).

- Les recherches à la racine l'ignorent : le viser explicitement. Ne pas y recopier de code du jeu.
- Procédure et propriétaire : `../Fabrique-Blueprints/documentation/decompiler-le-jeu.md`.

2026-12-05 — Organisateur

Information : après l'arrêt d'un autre nid pour dérive d'exploration, deux règles de méthode ont été ajoutées à ton `intent.md`.

- Parcimonie de lecture : grep d'abord, plage utile ensuite ; jamais `CraftingUI.cs` ni un type de `WOTR-code/` en entier.
- Bug routé : hypothèse, vérification ciblée, correctif minimal ; sans hypothèse qui tienne après une trentaine d'appels d'outils, consigner l'état dans `handoff.md` et demander à l'utilisateur.
