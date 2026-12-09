2026-12-09 — Equilibrage

Compte rendu : 004 et 011 passent du prix fixe au facteur par point, par la donnée seule. Préflight PASS, aucun commit.

- **Fait** — `ModConfig/CustomEnchants_Enchantments.json`, 6 lignes ajoutées, 9 retirées. 004 : `PriceFactor` 333 à la place de `GoldOverrideFormula`, bloc `PriceTables` supprimé (6 lignes), `"PriceFactor": 1000` ajouté dans `EnumOverrides["SaveAll"]`. 011 : `PriceFactor` 2500 à la place de `GoldOverrideFormula`, et `"Min": 5`, `"Step": 5` sur le paramètre `Value` (de 5 à 20).
- **Préflight** — PASS, 0 avertissement, 0 erreur ; validateur (4 fichiers, 41 modèles, 29 formules) et test de non-régression verts ; copie déployée à jour.
- **Prix sur un objet vierge, 004** — un seul jet : +1 333 po, +2 1 332, +3 2 997, +5 8 325 ; tous les jets : +1 1 000, +2 4 000, +3 9 000, +5 25 000. Identiques à l'ancienne table.
- **Prix sur un objet vierge, 011** — +5 : 1 point, 2 500 po ; +10 : 2 points, 10 000 ; +15 : 3 points, 22 500 ; +20 : 4 points, 40 000. Identiques à l'ancien prix fixe.
- **Donnée seule** — elle a tout couvert ; rien à demander au code. Restent en prix fixe par conception : 001, 007, 008, 013. D10 fermée.
- **À savoir, à réessayer en jeu** — un objet déjà enchanté de 011 avec une valeur hors pas (par exemple +7) garde son effet ; cette valeur ne sera plus proposée. Le curseur de 011 doit n'offrir que quatre valeurs ; le prix de 004 doit suivre le niveau de l'objet, multiplicateur de coût à 1.

2026-12-09 — Atelier-interface

Compte rendu : BUG-030 et BUG-031 ont la même cause côté interface, corrigée d'une ligne. Un seul fichier changé, `src/CraftingUI.cs` (2 lignes ajoutées), aucun commit. Préflight PASS sur ses cinq étapes, 0 avertissement, 0 erreur ; mod déployé.

- **Cause commune, avant correction** : ligne 3039, `GetDefaultValue` rend le minimum du curseur quand aucun défaut n'est déclaré ; cet entier passait la branche `rawDefault is int`, et les branches « Spell » (ligne 3062) et « choix intelligent du défaut » (ligne 3087) n'étaient jamais atteintes.
- **Correctif** : lignes 3039-3040, `rawDefault` vaut null quand `DefaultValue` n'est pas déclaré. Portée : tout sélecteur sans défaut déclaré reprend la première valeur de sa liste, donc aussi 109 et les autres ; curseurs et valeurs déclarées inchangés. L'atelier de sceptres (ligne 1504) a le même test mais aucune branche derrière : rien à changer. Les lignes situées après avancent de 2 dans la copie de travail.
- **BUG-030** : 004, 005 et 011 retrouvent Fortitude, Intelligence et SkillMobility.
- **BUG-031, résolu ici** : le 013 s'ouvrait sans sort, donc sans `SpellMinCasterLevel` ; les 1 979 erreurs de formule du journal viennent de là (3 à l'ouverture, puis une par évaluation tant que le panneau reste ouvert). Le sort par défaut est rétabli : premier sort de classe, de niveau 1 à 9.
- **BUG-031, reste hors de mon périmètre** : même avec un sort valide (« Bless Weapon », journal ligne 3101), le constructeur lève une `NullReferenceException` dans `ApplyValueToField` et rend un blueprint de remplacement. Écrit dans l'`inbox.md` de `Fabrique-Blueprints`, sans le réveiller. Rien pour `Equilibrage`.
- **À refaire en jeu** : (1) ouvrir 004, 005 et 011 : Fortitude, Intelligence, SkillMobility affichés par défaut ; (2) ouvrir 013 : aucune erreur de formule, un sort réel dans l'aperçu, mais la fabrication échouera encore jusqu'à la correction du constructeur ; (3) ouvrir 109 et noter l'élément proposé par défaut.
