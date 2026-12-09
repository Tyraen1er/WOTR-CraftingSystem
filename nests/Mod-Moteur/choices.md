## Open decisions

## Projects on hold

### Localiser les chaînes brutes du panneau UMM

Signalement d'`Atelier-interface` (05/12/2026), sans travail demandé : des chaînes brutes de `OnGUI` (`src/Main.cs`) s'affichent hors localisation — « Positionnement & Dimensions IMGUI : », en français quelle que soit la langue, et « Reset », trois fois, en anglais. Les unités « px », « % » et « x » sont neutres. Les faire passer par des clés exige de nouvelles chaînes chez `Redaction` (quatre langues).

### Enchantements « caractéristique pour l'attaque et les dégâts »

Idée de l'utilisateur des 7 et 8 décembre 2026, à l'image de Death's Consonant ; aucun travail autorisé à ce stade.

- Faisable, sans patch : dégâts sur toute arme par la donnée seule ; attaque par un fait imbriqué, avec une dizaine de lignes chez `Fabrique-Blueprints` pour toutes les armes. Puis le coût et les textes. Rapport : `content/rapport-faisabilite-caracteristique-attaque-degats.md`.
- L'enchantement vanilla de Death's Consonant est déjà au catalogue (`MapPlaningBardicheEnchantment`, source « Owlcat+ »), avec son attaque limitée à la bardiche et à la pioche lourde.
