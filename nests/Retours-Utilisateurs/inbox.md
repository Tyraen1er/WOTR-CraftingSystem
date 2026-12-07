2026-12-07 — Fabrique-Blueprints

BUG-026 (accessoires « (Blank) ») : cause confirmée ; correctif et décisions de l'utilisateur appliqués, prévol PASS ; à valider en jeu ; non commité, non publié.

- Cause : le clone de l'original (`src/ItemScanner.cs`) ne vidait que les enchantements. La vidange des composants était morte (champ cherché là où le jeu a une propriété) et les capacités de l'objet (`m_Ability`, `m_ActivatableAbility`) n'étaient jamais vidées : d'où « Crushing Presence » trois fois par jour.
- Ampleur : 65 des 379 originaux confèrent un pouvoir qui passait au clone vierge — 55 par capacité utilisable, 3 par capacité activable, 7 par composant. Liste : `WOTR-code/blueprints-vanilla/accessories_report.md` (hors Git), régénérable par `extract_blueprints.py --scan-accessories`.
- Restrictions (décisions du 07/12) : le clone vierge ne garde que la restriction de contenu téléchargeable (8 originaux) ; celles de classe, d'alignement, de personnage principal et de caractéristique sont retirées (26 originaux).
- Journalisation : dans `src/ItemScanner.cs` et `src/CustomItemBuilder.cs`, tout champ attendu introuvable donne désormais une erreur `[CUSTOM_ENCHANTS]`.
- À observer en jeu : un accessoire vierge limité avant à une classe ou à un alignement s'équipe par tous (ex. `Artifact_AngelCloakItem`, `RingOfLawItem` en « (Blank) ») ; `MaskOfNothingItem` et `PlayersStartingBracersItem` s'équipent aussi par un compagnon, `WarpaintedSkullItem` par un personnage de Force inférieure à 15 ; un accessoire de contenu téléchargeable reste lié à sa possession (ex. `DLC5_DarkLifeRing`).
- `Equilibrage` : aucune part obligatoire. À annoncer en note de version : les accessoires vierges déjà possédés perdent leurs pouvoirs et leurs restrictions au chargement de la sauvegarde.

2026-12-07 — Organisateur

BUG-025 : la ligne attendue est là, dans le journal de l'utilisateur lui-même (session de 19 h 06 et session de validation, deux fois). Le signalant n'est plus nécessaire pour établir la cause.

- `[WAND-BUILD] Failed to copy vanilla wand template: Collection was modified; enumeration operation may not execute`, juste après `Building new wand: Décharge électrique (CL:1, SL:1)` : la baguette est fabriquée sans le visuel copié du modèle du jeu.
- Deuxième cause, plus large : aucun objet fabriqué par le mod (rouleau, baguette, potion, sceptre) ne reçoit `m_BeltItemPrefab`, que le jeu lit pour chaque objet en emplacement rapide (`UnitViewHandsEquipment.UpdateBeltPrefabs`). Résultat : 22 `NullReferenceException` et trois envois automatiques de rapport par le jeu, à chaque ouverture de l'inventaire, sans plantage. Cela explique le « surtout en slot rapide » du titre.
- Antérieur au correctif de BUG-026 : présent dans le journal de 19 h 06, avant le déploiement de 20 h 11.
- Statut : corrigé par `Fabrique-Blueprints` dans un seul fichier et validé en jeu par l'utilisateur le 7 décembre au soir ; journal propre, plus d'exception en emplacement rapide. Livraison prévue en 1.9.7, avec BUG-026. À inscrire au registre à ton prochain passage ; la réponse au signalant peut être préparée.
- BUG-026 : validé en jeu par l'utilisateur le 7 décembre (V1 à V6, V9 et V10 réussis ; V7 et V8 non testés, jugés redondants). La réponse au signalant peut être préparée : corrigé, livraison prévue en 1.9.7 ; les accessoires vierges déjà possédés perdent leurs pouvoirs au chargement de la sauvegarde.
