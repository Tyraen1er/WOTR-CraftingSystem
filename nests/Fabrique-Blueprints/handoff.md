# Handoff — Fabrique-Blueprints

Session du 5 au 7 décembre 2026. `handoff.md` précédent lu puis vidé à l'arrivée.

- **BUG-025 (objet fabriqué : exception en emplacement rapide)** : corrigé dans `src/CustomEnchantmentsBuilder.cs` (+48/−50), prévol PASS, résultat écrit à `Organisateur` ; attend la validation en jeu de l'utilisateur.
  - Cause : `m_BeltItemPrefab` (PrefabLink) jamais posé sur les objets bâtis en mémoire ; le jeu le lit pour chaque objet en emplacement rapide. Second défaut : `GetOrBuildWand` balayait le cache vivant du jeu.
  - Correctif : `ApplyUsableVisuals` recopie `m_BeltItemPrefab` et `m_EquipmentEntity` d'un modèle du jeu fixe par type (`UsableVisualTemplates`) ; repli sur un `PrefabLink` vide ; balayage du cache supprimé ; ligne `m_Charges` morte retirée.
- **BUG-026 (accessoires « (Blank) »)** : corrigé, validé en jeu le 7/12, fonctionnalité cochée. Ne plus y retoucher ; l'observation « cape d'héroïsme vierge sans modèle visible » n'est à traiter que sur demande de l'utilisateur.
- **Fait** : BUG-003 corrigé et publié (1.9.6).
- **En attente de l'utilisateur** : `[D2]` (soupçon BUG-024) dans `choices.md`.
- **Nid** : `plan.md` ne garde que la validation en jeu de BUG-025 ; `inbox.md` vide.
