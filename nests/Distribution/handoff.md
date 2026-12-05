# Handoff — Distribution (5 décembre 2026)

- Initialisé ; `handoff.md` était déjà vide à l'arrivée.
- Test utilisateur : l'infobulle de l'enchantement agile (BUG-023) fonctionne bien.
- Demande de l'utilisateur : commit + push de tout le travail (délégués à `Organisateur` via `send_message`, 5/12), puis tag Git de release 1.9.6 par `Distribution`.
- À faire pour la 1.9.6 : passer `ModConfig/Info.json` de 1.9.5 à 1.9.6 (`Version` du csproj = 0.1.0, jamais alignée, à signaler), lancer le préflight, poser un tag léger `1.9.6` sur `main` poussé (convention : tags légers 1.9.x).
- Bloque/à trancher par l'utilisateur : B3 de la campagne `tests/RegressionCampaign_1.9.5_to_unreleased.md` est en échec (baguette consommant les emplacements de sort), A10 passé sans test ; la gate de release impose un blocage en cas d'échec.
- `inbox.md` : messages d'`Organisateur` à purger une fois la release posée.
