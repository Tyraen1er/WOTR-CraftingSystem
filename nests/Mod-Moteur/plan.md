# Plan

BUG-002 et BUG-006 ne sont pas entamés. Les bugs se résolvent par hypothèses (règles d'`intent.md`) ; après toute modification de code, passer par `tests/RunPreflightChecks.ps1`, puis faire vérifier en jeu par l'utilisateur.

1. BUG-002 : investiguer le renommage d'objet ; vérifier l'hypothèse d'un conflit avec « dynamic item naming » de Tabletop Tweaks Base.
2. BUG-006 : investiguer la copie d'un rouleau fabriqué dans un grimoire.

À chaque changement d'état d'un bug : corriger `../Retours-Utilisateurs/content/bugs.md` ou passer par son `inbox.md`, puis supprimer ici le message traité.
