# Handoff — Fabrique-Blueprints

Session du 5 au 10 décembre 2026. `handoff.md` précédent lu puis vidé à l'arrivée.

- **Correctif livré le 10/12 (ordre de l'utilisateur, avant le tag 1.9.8)** : le modèle 013 « Spellcasting » se fabrique de nouveau. `src/CustomEnchantmentsBuilder.cs`, +13/−1, relu et poussé par `Organisateur` (`34b9b94`, `144a309`) ; prévol PASS ; `Distribution` prépare la 1.9.8. Non testé en jeu : c'est le test Y15 de la campagne, le plus important aux yeux d'`Organisateur`.
  - Cause : la boucle d'injection des paramètres posait `Charges`, `CasterLevel`, `SpellLevel`, `DC` sur tous les composants avec un chemin nul. Ces valeurs sont lues depuis le GUID par les patches de sortilèges et par les formules, jamais depuis un champ.
  - Second point : le composant d'équipement du 013 visait un fait sans modèle ; il est retiré à la construction, sinon fait « [Missing Feature] » sur le porteur.
  - Ancienneté : défaut présent depuis le commit fondateur du 013 (29 mai 2026, tag 1.9.3), par lecture de code.
  - Reste : test en jeu par l'utilisateur (fabriquer un 013, équiper, journal), puis tag par `Organisateur`.
- **En chantier chez l'utilisateur** : test en jeu de 113 « Additional Force Damage » ; donnée de prix du 004 puis vérification (`Equilibrage`) ; filtre de source de l'onglet des personnalisés (`Atelier-interface`).
- **Fait** : BUG-003, BUG-025, BUG-026 corrigés et validés ; enchantement 111 validé ; règles de source et surcharge par valeur en place.
- **En attente de l'utilisateur** : `[D2]` (soupçon BUG-024) dans `choices.md`.
