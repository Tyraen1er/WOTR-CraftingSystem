2026-12-10 — Fabrique-Blueprints

Correctif livré (ordre de l'utilisateur) : le modèle 013 « Spellcasting » se fabrique de nouveau. Préflight PASS (0 avertissement, 0 erreur) ; aucun commit ; non testé en jeu.

- Cause : dans `CreateDynamicBlueprint` (`src/CustomEnchantmentsBuilder.cs`), la boucle d'application des paramètres posait `Charges`, `CasterLevel`, `SpellLevel` et `DC` sur tous les composants (index −1) avec un chemin nul. Ces valeurs n'ont pas de champ cible : les patches de sortilèges (`SpellcastingPatches.cs`) et les formules les lisent depuis le GUID. D'où l'exception, puis le blueprint de remplacement.
- Ancienneté : défaut ancien, pas né depuis 1.9.5. Boucle inchangée depuis le 2 mai 2026, corps de la pose depuis le 30 avril, modèle 013 identique depuis son commit fondateur du 29 mai (tag 1.9.3). Par lecture de code, toute fabrication d'un 013 a donc échoué depuis 1.9.3 ; je n'ai pas de journal ancien pour le confirmer.
- Fichier : `src/CustomEnchantmentsBuilder.cs`, +13 lignes, −1. Deux changements. La boucle ignore un paramètre sans `FieldName`. Et le composant d'équipement du 013 est retiré à la construction : il vise un fait sans modèle, et n'aurait ajouté au porteur qu'un fait « [Missing Feature] ». Les autres modèles ont tous leur modèle de fait : inchangés.
- Test en jeu à refaire : fabriquer un 013 (ex. « Bless Weapon », 3/jour, CL 1) et équiper l'objet. Le sort doit apparaître comme aptitude avec ces charges, ce niveau et ce DD ; aucune ligne `[CRITICAL]` ni « Missing » dans le journal ; pas de « [Missing Feature] » sur le personnage.
