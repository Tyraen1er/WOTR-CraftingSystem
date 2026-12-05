# Plan — Distribution

1. Attendre la fin du commit + push demandé à `Organisateur` (5 décembre 2026).
2. Trancher avec l'utilisateur le sort de B3 (échec de campagne) et d'A10 (non testé) avant de poser le tag : voir `choices.md`.
3. Passer `ModConfig/Info.json` à 1.9.6 et faire committer cette modification par `Organisateur`.
4. Lancer `tests/RunPreflightChecks.ps1` ; en cas d'échec, bloquer et notifier le nid responsable.
5. Poser le tag léger `1.9.6` sur `main` à jour et le pousser, à la demande explicite de l'utilisateur.
6. Préparer avec `Retours-Utilisateurs` le changelog de la 1.9.6 (correctifs BUG-001, BUG-003, BUG-004, BUG-023, tour par tour, accès acte 4, zhCN).
