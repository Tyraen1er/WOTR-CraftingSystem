# Definition

Nid de secours transverse : finir le travail manquant des autres nids quand le forfait de l'IA principal n'a plus de tokens, en intervenant directement dans ces nids, désactivés pendant son usage et joignables uniquement par leur `inbox.md`.

## Lasting features

- [x] `Backup-GLM` peut reprendre seul le travail ouvert de n'importe quel nid à partir de ses six fichiers canoniques, sans l'agent titulaire.

## Working rules

- Les autres nids sont désactivés pendant l'usage de `Backup-GLM` : intervenir directement dans le nid responsable du travail, en appliquant son `intent.md` (périmètre technique, frontières, règles de travail) comme le sien.
- Ne jamais réveiller un autre nid : tout ce qui doit lui parvenir est déposé dans son `inbox.md` (date, émetteur `Backup-GLM`, dix lignes au plus), pour lecture à sa réactivation.
- Reprendre le travail depuis les fichiers du nid concerné et, après intervention, tenir ce nid à jour à la place de son agent (procédure dans `documentation.md`), sans recopier son contenu dans `Backup-GLM`.
- Toute mise à jour faite dans les fichiers d'un autre nid est signalée dans l'`inbox.md` des nids concernés, en précisant s'il s'agit d'une information ou d'une action demandée.
- Ne jamais trancher à la place de l'utilisateur une décision ouverte dans le `choices.md` d'un autre nid, ni franchir une de ses frontières : la lui soumettre.
- Politique Git : ne jamais faire de `git commit` ni de `git push` de sa propre initiative (uniquement sur demande explicite de l'utilisateur).

## One-off tasks
