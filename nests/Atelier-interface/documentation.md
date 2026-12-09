# Documentation du nid Atelier-interface

Le réseau des nids et la carte des périmètres sont décrits dans `../Organisateur/documentation.md` : ne pas les recopier ici.

## Interface

- `CraftingUI.cs` (~200 Ko) : fenêtre IMGUI principale de l'atelier — listes paginées, filtres de recherche avancés, configurations de mise en page, mise à l'échelle personnalisée (la résolution GUI est paramétrée par `CraftingSettings.cs`, détenu par `Mod-Moteur`).
- `CraftingUI.GetEvaluationVariables` fournit aux bornes `Min`, `Max`, `DefaultValue` le contexte de sort (`SpellLevel`, `SpellMinCasterLevel`) quand le modèle a un paramètre de sort ; `validate_enchantment_formulas.py` (`Equilibrage`) le reproduit : toute évolution se fait avec le validateur.
- Mise à l'échelle : deux échelles se combinent. Le curseur UMM « Scale Modifier » (`ScaleModifier`) règle la taille des textes et des commandes des pages ; `DrawWindowContent` le transmet à toutes. L'échelle automatique, non réglable (`ScalePercent`, recalculée à chaque affichage d'après la résolution et le DPI, bornée à 0,75–3,00), fixe la géométrie de la fenêtre à partir de sa taille réglable (`WindowWidth`, `WindowHeight`), sa hauteur étant plafonnée à 90 % de l'écran ; `OnGUI` convertit cette géométrie en coordonnées écran. Valeurs par défaut et plages des réglages : `../Mod-Moteur/documentation.md`, « Réglages du joueur ».
- Réglages du joueur : référence unique dans `../Mod-Moteur/documentation.md`, « Réglages du joueur ».
- Achats (`DrawItemBrowser`, `BuyItem`) : trois pages du menu — Create Weapon, Create Armor (armures et boucliers), Create Accessory —, livrables dans l'atelier ou l'inventaire, payés au prix affiché, sans délai ni multiplicateur de coût. Armes et armures s'achètent de +0 à +5 quand la variante existe (prix de la variante, sinon prix de base + bonus² × 2 000 po pour une arme, 1 000 po sinon). Les accessoires sont des copies vierges des accessoires de `ModConfig/buyable_accessories.json` (donnée d'`Equilibrage`), nommés d'après l'original suivi de « (Blank) », à 50 po.
- Boutique d'accessoires vierges intégrée (50 po l'unité ; le clonage des blueprints est fait par `CustomItemBuilder.cs` chez `Fabrique-Blueprints`).
- Panneau « Applied Enchantments » : retrait gratuit des enchantements personnalisés ; les enchantements natifs du blueprint de base ne sont pas retirables.
- `NamingItem.cs` : nom, description et icône personnalisés ; générateur automatique de noms fondé sur les enchantements actifs ; navigateur d'icônes et éditeur de description en jeu, gratuits. Le nom, la description et l'icône sont appliqués par des postfix Harmony sur `ItemEntity` (`NamePostfix`, etc.) : un autre mod qui patche les mêmes accesseurs peut écraser le résultat, piste du conflit avec le « dynamic item naming » de Tabletop Tweaks Base (BUG-002, routé à `Mod-Moteur`).
- `TooltipPatches.cs` : interception des tooltips pour afficher les paramètres dynamiques et les détails des sorts sur les objets personnalisés. Le bloc « Magical Powers: » ne reprend que les enchantements ajoutés à l'objet (les natifs restent décrits par le jeu) : ses descriptions générées, et, quand le jeu n'a aucun texte propre pour l'enchantement, les autres — règle `GameHasNoText`, identique à celle de `DescriptionManager` — mais jamais la note de développement du jeu (`Comment`), que beaucoup portent faute de description officielle (décision de l'utilisateur du 05/12/2026). Correctif du même jour pour les descriptions manuelles (cas d'« Unarmed Agile »).

- Filtre de source (« Source display ») : une seule règle, `IsSourceAllowed` — TTRPG ; Owlcat = TTRPG + Owlcat ; Owlcat+ = ces deux + Owlcat+ ; Mod = tout sauf ces trois ; Tout. Elle sert à la liste classique et aux modèles personnalisés ; dans `DrawEnumSelector`, une valeur dont `EnumOverrides[<valeur>].Source` n'est pas autorisée est masquée (même lecture de la surcharge que le scanner), et la valeur courante masquée bascule sur la première autorisée. Tout modèle porte une `Source` depuis le 09/12/2026 ; ceux qui n'en ont pas sont masqués au chargement.

## De l'inventaire à la sélection

L'atelier ne propose que des objets qui lui ont été déposés, en deux fenêtres :

1. Dépôt : fenêtre de butin native, où le patch `LootVM_Crafting_Patch` (`InventoryHandler.cs`, `Mod-Moteur`) place un coffre « Atelier » en face de l'inventaire partagé du joueur. À la fermeture, les objets déposés reviennent dans l'inventaire, masqués et sans poids (`StashedItemIds`) ; le coffre les reprend quand on ouvre la page de sélection.
2. Sélection : page « Workshop Inventory » de l'IMGUI (`DrawInventoryGUI`), qui ne liste que le contenu du coffre. Aucun filtre n'y écarte les objets uniques ni les accessoires ; seuls les objets utilisables (potions, rouleaux, baguettes) en sont retirés.

Un objet équipé n'apparaît dans aucune de ces deux fenêtres : il est dans un slot du personnage, pas dans l'inventaire partagé que montre la fenêtre de dépôt — vérifié dans le code du jeu : `InventoryStashVM` et `LootVM` ne lisent que `Player.Inventory`. C'est le comportement natif de cette fenêtre, pas un filtre du mod, et aucune chaîne du jeu n'indique qu'il faut le retirer d'abord. BUG-005 est traité par la documentation seule (décision de l'utilisateur du 05/12/2026) : pas d'indication en jeu, pas de code dédié ; ne pas le reproposer.

## Pièges

- `CraftingUI.cs` est un monolithe : visée serrée obligatoire, pas de réécriture large sans accord de l'utilisateur.
- Toute chaîne affichée au joueur passe par `Redaction` (quatre langues : anglais, français, russe, chinois simplifié).
- Les widgets partagés de `Helpers.cs` appartiennent à `Mod-Moteur` : retouches via son `inbox.md`.
- Dans `CraftingUI.cs`, un gestionnaire de clic qui met un objet d'état à null doit quitter la fonction avant le code qui le lit dans le même événement IMGUI, en refermant les groupes ouverts (motif `EndVertical(); return;`). Le bouton « Back » du panneau de modèle y a laissé passer une `NullReferenceException` de mai à décembre 2026, invisible à l'écran.
- Relier un décalage IL du journal à une ligne : désassembler la DLL de la session, `dotnet ilspycmd -il -t CraftingSystem.CraftingUI bin/Release/CraftingSystem.dll`, et chercher `IL_<décalage>` ; s'assurer d'abord que la DLL est bien celle de la session (horodatage identique dans `bin\Release` et dans le dossier `Mods` du jeu).
- Initialisation par défaut des paramètres d'un panneau (« Configure » d'un modèle) : `DynamicParam.GetDefaultValue` rend le minimum du curseur quand aucun défaut n'est déclaré, donc l'interface teste `DefaultValue` elle-même pour laisser agir les branches « Spell » (premier sort de classe, de niveau 1 à 9) et « Enum » (première valeur autorisée de la liste). L'atelier de sceptres suit le même motif, sans branche de repli.
