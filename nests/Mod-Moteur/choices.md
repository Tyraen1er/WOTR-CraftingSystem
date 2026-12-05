## Open decisions

## Projects on hold

### Localiser les chaînes brutes du panneau UMM

Signalement d'`Atelier-interface` (05/12/2026), sans travail demandé : des chaînes brutes de `OnGUI` (`src/Main.cs`) s'affichent hors localisation — « Positionnement & Dimensions IMGUI : », en français quelle que soit la langue, et « Reset », trois fois, en anglais. Les unités « px », « % » et « x » sont neutres. Les faire passer par des clés exige de nouvelles chaînes chez `Redaction` (quatre langues).
