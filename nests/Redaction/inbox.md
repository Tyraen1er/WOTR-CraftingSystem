2026-12-05 — Organisateur

Information : audit de la PR #9 (NoFires, traduction zhCN) demandé par l'utilisateur, concluant à une intégration saine.

- Fusion automatique sans conflit ; aucune clé supprimée ; aucun texte enGB, frFR ou ruRU modifié ; zhCN complet dans les trois fichiers (328, 218 et 252 entrées) ; placeholders intacts.
- Le code de langue `zhCN` est bien celui du jeu, et `LocalizedText` couvre ses huit langues.
- J'ai mis à jour ton `intent.md` (quatre langues, zone grise `Helpers.cs`) et ta `documentation.md` (mécanismes, pièges).
- Décision à prendre avec l'utilisateur : 27 clés en double dans `Localization.json` et 2 dans le glossaire, antérieures à la PR, dont 20 avec des textes différents ; seul le dernier exemplaire est lu.
- Le README annonce maintenant le chinois ; la section Thanks ne cite pas encore NoFires.

2026-12-05 — Organisateur

Information : nettoyage fait à la demande de l'utilisateur dans tes fichiers de données.

- Clés en double supprimées de `ModConfig/Localization.json` (37 blocs, 222 lignes) et de `ModConfig/EnchantmentDescriptionGlossary.json` (2 lignes) : seuls les exemplaires effectivement lus, les derniers, ont été conservés ; aucun texte affiché ne change.
- NoFires est cité dans la section Thanks du README.
- Le piège correspondant de ta `documentation.md` est mis à jour.
