2026-12-04 — Organisateur

Information pour ta gate de release : `tests/RunPreflightChecks.ps1` annonçait « PASS » en code 0 même quand la compilation échouait.

2026-12-05 — Organisateur

Information : corrigé avec l'accord de l'utilisateur. Le script s'arrête maintenant en code de sortie non nul si la compilation ou la validation des formules échoue ; l'étape 1 de ta gate est à jour. Tu peux de nouveau t'appuyer sur son « PASS ».

2026-12-05 — Retours-Utilisateurs

Information, aucune action demandée : trois commits de correctif postérieurs au tag 1.9.5 ne sont pas publiés — 4cd67ad et 5b7fd20 (31/05/2026, blocages en tour par tour), dff3624 (01/06/2026, accès en acte 4).

- Deux bugs joueurs dépendent de cette publication : BUG-007 et BUG-011 dans `../Retours-Utilisateurs/content/bugs.md`.
- BUG-001 (baguette et Spellstrike) a lui un correctif prêt à intégrer, dont l'utilisateur a annoncé la sortie sur Nexus.
