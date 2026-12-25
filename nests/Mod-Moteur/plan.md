# Plan

Vérifier en jeu l'achat et le plein au repos, l'agrandissement, le crédit d'un ancien quota, le filtre de source à la fabrication, le réassort d'un carquois filtré, la sauvegarde et le rééquipement à zéro, et Manyshot à la dernière charge. Vérifier le classement de Light parmi les recettes de soutien, son tir sur un autre allié, une recette à double usage et la résurrection sur allié mort. Le contrat et les points d'accroche sont dans `documentation.md`.

BUG-002 et BUG-006 ne sont pas entamés. Les bugs se résolvent par hypothèses (règles d'`intent.md`) ; après toute modification de code, passer par `tests/RunPreflightChecks.ps1`, puis faire vérifier en jeu par l'utilisateur.

1. BUG-002 : investiguer le renommage d'objet ; vérifier l'hypothèse d'un conflit avec « dynamic item naming » de Tabletop Tweaks Base.
2. BUG-006 : investiguer la copie d'un rouleau fabriqué dans un grimoire.

À chaque changement d'état d'un bug, prévenir `Retours-Utilisateurs` par son `inbox.md`, puis supprimer ici le message traité.
