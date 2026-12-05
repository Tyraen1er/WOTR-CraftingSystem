## Open decisions

### D1 — Tag 1.9.6 malgré l'échec de B3 ?

La campagne de régression `tests/RegressionCampaign_1.9.5_to_unreleased.md` contient un échec : B3, la baguette fabriquée consomme les emplacements de sort de l'Eldritch Scion (décision ouverte côté `Mod-Moteur`). A10 (Conteur en acte 1) est marqué passé, non testé par choix de l'utilisateur. La gate de release de ce nid impose de bloquer toute release en cas d'échec.

- Option A : poser le tag quand même, en documentant B3 comme défaut connu dans les notes de release. Rapide, mais contredit la gate.
- Option B : attendre le correctif de B3 et sa validation en jeu. Conforme à la gate, la release attend.
- Suggestion : B si le correctif est proche, sinon A avec l'accord explicite de l'utilisateur.

## Projects on hold
