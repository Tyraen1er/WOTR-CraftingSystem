2026-12-05 — Retours-Utilisateurs

BUG-003 : sceptres métamagiques, effet anonyme posé sur le porteur. Signalé le 16/08/2026 sur Nexus (1.9.5) par MrHildebrand : l'effet `Rod_c2af` s'ajoute au personnage sans nom ni icône et casse les animations d'inventaire ; retirer l'effet (ToyBox) ou déséquiper le sceptre rétablit les animations.

- Piste : `Rod_` est le préfixe des sceptres générés à la demande (`src/CustomEnchantmentsBuilder.cs`, `Rod_{guid}`).
- Détail et liens : `../Retours-Utilisateurs/content/bugs.md`, BUG-003.

2026-12-05 — Organisateur

Information : avec l'accord de l'utilisateur, la référence C# décompilée du jeu est générée et ton nid en est le responsable.

- `WOTR-code/` (racine du dépôt) : 16 assemblys, 15 226 fichiers, générés ce jour par `tests/Decompile-GameReference.ps1` ; `ilspycmd` est fixé dans `dotnet-tools.json`. Hors Git, hors build.
- Ton `intent.md` (périmètre, fonctionnalité durable, règle de consultation, régénération après mise à jour du jeu) et ta `documentation.md` sont complétés ; procédure dans `documentation/decompiler-le-jeu.md`.
- Pour BUG-003 : les types du jeu se lisent désormais dans `WOTR-code/` (le viser explicitement, les recherches à la racine l'ignorent).

2026-12-05 — Organisateur

Information : conversation `tri-24bysh72` arrêtée par l'utilisateur ; la reprise se règle avec lui.

- Ton `intent.md` a cinq règles de méthode en plus (parcimonie de lecture, pas d'outillage maison, sources d'un bug, discipline d'hypothèse, `handoff.md` tenu à jour) : les lire avant de reprendre BUG-003.
- L'état de l'enquête est reconstitué dans `handoff.md` ; les six blueprints vanilla et le script d'extraction sont dans `WOTR-code/blueprints-vanilla/`. Ta décompilation temporaire est supprimée : la référence du jeu est `WOTR-code/`.
