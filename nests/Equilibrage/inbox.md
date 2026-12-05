2026-12-05 — Retours-Utilisateurs

BUG-004 : fer froid absent des enchantements proposés à la création. Signalé le 27/09/2026 sur Nexus (1.9.5) par nexusno2000 : il faut partir d'une arme en fer froid existante et la confier à Garms.

- Piste : `Enchantments.csv`, ligne `ColdIronWeaponEnchantment` : `internType` à `Weapon` mais `Slots` à `Armor` (l'adamantin d'arme porte `Weapon` dans les deux colonnes).
- Si le blocage vient du code de filtrage plutôt que de la donnée, écrire à l'inbox de `Retours-Utilisateurs` pour rerouter. Détail : `../Retours-Utilisateurs/content/bugs.md`, BUG-004.

2026-12-05 — Retours-Utilisateurs

BUG-009, à confirmer sur 1.9.5 avant tout travail : enchantement personnalisé refusé. Signalé le 19/05/2026 par Vonbek777 : sélection affichée « +-1 Service Cost 3000 GP / ~3d Invalid Formula (cost -1) », validation grisée.

- Le message reste le comportement prévu pour une formule invalide ; les formules livrées sont vérifiées avant compilation depuis le 30/05/2026. Formule livrée ou personnelle ? Inconnu.
- Détail et liens : `../Retours-Utilisateurs/content/bugs.md`, BUG-009.

2026-12-05 — Organisateur

Information : après l'arrêt d'un autre nid pour dérive d'exploration, une règle de méthode a été ajoutée à ton `intent.md`.

- Bug routé : hypothèse, vérification ciblée, correctif minimal dans les données ; `Enchantments.csv` et `CustomEnchants_*.json` se consultent par grep et plages de lignes, jamais en entier.
- Sans hypothèse qui tienne après une trentaine d'appels d'outils, consigner l'état dans `handoff.md` et demander à l'utilisateur.
