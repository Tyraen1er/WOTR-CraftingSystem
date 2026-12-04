# Documentation du nid Atelier-interface

Le réseau des nids et la carte des périmètres sont décrits dans `../Organisateur/documentation.md` : ne pas les recopier ici.

## Interface

- `CraftingUI.cs` (~200 Ko) : fenêtre IMGUI principale de l'atelier — listes paginées, filtres de recherche avancés, configurations de mise en page, mise à l'échelle personnalisée (la résolution GUI est paramétrée par `CraftingSettings.cs`, détenu par `Mod-Moteur`).
- Boutique d'accessoires vierges intégrée (50 po l'unité ; le clonage des blueprints est fait par `CustomItemBuilder.cs` chez `Fabrique-Blueprints`).
- Panneau « Applied Enchantments » : retrait gratuit des enchantements personnalisés ; les enchantements natifs du blueprint de base ne sont pas retirables.
- `NamingItem.cs` : nom, description et icône personnalisés ; générateur automatique de noms fondé sur les enchantements actifs ; navigateur d'icônes et éditeur de description en jeu, gratuits.
- `TooltipPatches.cs` : interception des tooltips pour afficher les paramètres dynamiques et les détails des sorts sur les objets personnalisés.

## Pièges

- `CraftingUI.cs` est un monolithe : visée serrée obligatoire, pas de réécriture large sans accord de l'utilisateur.
- Toute chaîne affichée au joueur passe par `Redaction` (localisation trois langues).
- Les widgets partagés de `Helpers.cs` appartiennent à `Mod-Moteur` : retouches via son `inbox.md`.
