# Mise en place du nid Test

- Le harnais Python, les six scénarios WOTR et la procédure de reprise sont livrés. Les tests locaux passent avec une API Basalt simulée, un pilote de scénario factice et une capture GDI d'un bitmap synthétique.
- Sur le PC équipé, commencer par `doctor`, `probe` et `smoke-atelier`. Voir [documentation.md](documentation.md).
- Basalt ne répond pas sur ce PC. L'installation WOTR détectée n'a pas le manifeste CraftingSystem dans `Mods/CraftingSystem`. Aucun essai WOTR avec un modèle réel n'a été exécuté.
- Inclure le nœud du canevas et le dossier Test dans le transfert Git, avec la campagne de régression de Distribution. Les sauvegardes de départ se préparent ou se transfèrent à part.
