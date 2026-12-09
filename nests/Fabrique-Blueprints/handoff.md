# Handoff — Fabrique-Blueprints

Session du 5 au 9 décembre 2026. `handoff.md` précédent lu puis vidé à l'arrivée.

- **Enchantement personnalisé de dégâts de Force (source Owlcat+)** — ordre de l'utilisateur du 9/12 : composant écrit, prévol PASS, déclaration déposée chez `Equilibrage`, libellés demandés à `Redaction`, compte rendu à `Organisateur`.
  - De moi : `src/WeaponForceDamageDice.cs` (dés de type `Force` sur l'arme enchantée, sans sous-type d'énergie) ; le lieur de types de la bibliothèque résout un type du mod lui-même. 109 inchangé.
  - Attendu : `Equilibrage` écrit `Comp_AdditionalForceDamage` et le modèle 113 (aucun fait nécessaire) ; `Redaction` les textes. Puis prévol, test en jeu (dés de Force visibles, journal de combat).
- **Enchantement 111 « Attack and Damage Stat »** : testé concluant ; source « Owlcat+ » sur 111 et 112 ; le filtre de source de l'onglet des personnalisés attend `Atelier-interface`.
- **Règles de source** (décisions du 9/12) : code en place ; modèle sans `Source` masqué et journalisé ; surcharge par valeur. Le validateur d'`Equilibrage` doit suivre (voir sa boîte).
- **BUG-025, BUG-026** : validés en jeu le 7/12, fonctionnalités cochées.
- **En attente de l'utilisateur** : `[D2]` (soupçon BUG-024) dans `choices.md`.
- **Git** : rien de commité ; `Organisateur` committera l'ensemble.
