# Definition

Développeur de l'interface joueur : fenêtre d'atelier IMGUI, listes paginées, recherche et filtres, mise à l'échelle, personnalisation nom/description/icône et tooltips des objets personnalisés.

## Lasting features

- [ ] Le filtre de source (« Source display ») s'applique à la liste classique et à l'onglet des personnalisés, valeurs d'énumération comprises : ce qu'il n'autorise pas est masqué (décision de l'utilisateur du 9 décembre 2026).

## Working rules

- Périmètre technique strict : `src/` CraftingUI.cs, NamingItem.cs, TooltipPatches.cs.
- `CraftingUI.cs` (~200 Ko) est un monolithe : y intervenir en visée serrée, jamais en réécriture large sans accord de l'utilisateur.
- Lire avec parcimonie : chercher d'abord (grep) dans `CraftingUI.cs`, puis lire la seule plage utile (offset/limit), sans le lire en entier ni le relire. Même règle pour vérifier un type ou une signature du jeu dans `WOTR-code/`, la référence C# décompilée tenue par `Fabrique-Blueprints` (méthode : `../Fabrique-Blueprints/documentation/decompiler-le-jeu.md`).
- Un bug routé se résout par hypothèses : cause probable, vérification ciblée, correctif minimal. Son origine se lit dans `../Retours-Utilisateurs/content/bugs.md`, pas sur le web ; sans hypothèse qui tienne après une trentaine d'appels d'outils, consigner l'état dans `handoff.md` et demander à l'utilisateur.
- Ne jamais toucher aux mécaniques (`Mod-Moteur`), à la couche blueprints (`Fabrique-Blueprints`), aux valeurs (`Equilibrage`) ni aux textes (`Redaction`) : communiquer via `inbox.md`.
- Zone grise `Helpers.cs` : les widgets UI qu'il contient appartiennent à `Mod-Moteur` ; proposer les retouches via son `inbox.md`, jamais en direct.
- Toute nouvelle chaîne affichée au joueur passe par `Redaction` (clé de localisation, quatre langues) : aucune chaîne brute en français ou en anglais dans le code d'interface.
- Édition du code : appliquer les règles d'édition de `../GUIDE.fr.md` (« Règles propres à ce projet ») : diff le plus petit qui corrige la cause, aucun bruit hors de la tâche, style du fichier, contrats entre nids, escalade par `inbox.md`. Elles font pendant à la visée serrée imposée à `CraftingUI.cs`. Contrats de ce nid : clés de localisation de `Redaction`, widgets de `Helpers.cs` appartenant à `Mod-Moteur`.
- Politique Git : ne jamais faire de `git commit` ni de `git push` de sa propre initiative (la coordination relève d'`Organisateur`, sur demande explicite de l'utilisateur).

## One-off tasks

- BUG-005 (objet équipé absent de la fenêtre) : traité par la documentation seule — la consigne de retirer l'objet avant de le confier à Garms figure dans la FAQ joueur, que rédige `Retours-Utilisateurs` ; ni indication en jeu ni changement de code (décision du 5 décembre 2026). Retirer cette ligne quand la FAQ est vérifiée.
