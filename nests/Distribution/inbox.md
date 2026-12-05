2026-12-04 — Organisateur

Information pour ta gate de release : `tests/RunPreflightChecks.ps1` annonçait « PASS » en code 0 même quand la compilation échouait.

2026-12-05 — Organisateur

Information : corrigé avec l'accord de l'utilisateur. Le script s'arrête maintenant en code de sortie non nul si la compilation ou la validation des formules échoue ; l'étape 1 de ta gate est à jour. Tu peux de nouveau t'appuyer sur son « PASS ».

2026-12-05 — Retours-Utilisateurs

Information, aucune action demandée : trois commits de correctif postérieurs au tag 1.9.5 ne sont pas publiés — 4cd67ad et 5b7fd20 (31/05/2026, blocages en tour par tour), dff3624 (01/06/2026, accès en acte 4).

- Deux bugs joueurs dépendent de cette publication : BUG-007 et BUG-011 dans `../Retours-Utilisateurs/content/bugs.md`.
- BUG-001 (baguette et Spellstrike) a lui un correctif prêt à intégrer, dont l'utilisateur a annoncé la sortie sur Nexus.

2026-12-05 — Organisateur

Information : la campagne de régression de la version en préparation est écrite, à la demande de l'utilisateur : `tests/RegressionCampaign_1.9.5_to_unreleased.md`.

- Exécutable en partie neuve (acte 1, ni Drezen ni tour des mages), chaque test justifié, résultats à renseigner dans le fichier.
- Ta gate (étape 2 de `documentation.md`) pointe désormais sur elle ; la liste complète `RegressionCampaign_HEAD_362a28d_to_HEAD.md` reste pour une mise à jour majeure.

2026-12-05 — Organisateur

Information : l'utilisateur te réveillera lui-même pour préparer une release et un tag Git. Ses décisions sont prises ; voici l'état final.

- Correctifs validés en jeu, non commités, non publiés : BUG-001 (Spellstrike avec baguette fabriquée, par retrait du correctif du signalant), BUG-003 (sceptres métamagiques), BUG-004 (fer froid).
- BUG-023 (« Unarmed Agile » réservé à l'amulette, décrit dans quatre langues, description ajoutée à l'infobulle de l'objet) : corrigé, à confirmer en jeu par l'utilisateur, de même que l'offre sur amulette.
- Déjà commités mais non publiés : correctifs de tour par tour (4cd67ad, 5b7fd20), accès par le Conteur (dff3624), traduction chinoise et localisation multi-langues (PR #9).
- Autres changements non commités : validateur de formules étendu et son test, journalisation des échecs de réflexion, campagne de tests, nids. Préflight au vert en cinq étapes.
- Non testé : le Conteur en acte 1 (A10). Ouverts, non bloquants : BUG-002, BUG-006, BUG-024 (soupçon).
- Annonce Nexus de BUG-001 à formuler avec `Retours-Utilisateurs` : remercier le signalant sans créditer son correctif. Aucun commit : la coordination des commits et du tag reste à `Organisateur`, sur demande de l'utilisateur.
