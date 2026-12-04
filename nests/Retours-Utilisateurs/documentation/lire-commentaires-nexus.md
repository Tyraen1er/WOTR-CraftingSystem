# Relire les commentaires Nexus du mod

À suivre tel quel, sans y réfléchir à nouveau, chaque fois qu'il faut reprendre les retours joueurs de la page Nexus.

État de la méthode au 05/12/2026 : elle a servi le 04/12/2026 à lire les cinq pages du fil (114 commentaires). Le lendemain 05/12/2026, Cloudflare refusait toute requête, depuis `execute` comme depuis `webfetch` (403, défi « Just a moment… »), vraisemblablement une limitation temporaire après la trentaine de requêtes de la veille. Le script a donc été validé hors ligne contre un échantillon du balisage réel, pas contre le site, ce jour-là. Revérification hors ligne, depuis la racine du dépôt : `node nests/Retours-Utilisateurs/content/tools/test-nexus-posts.mjs`.

## 1. Comment ça marche

- La page du mod ignore `?page=N` : l'outil `webfetch` ne rend que la première page (dix premiers fils) — ou la page contenant un message d'identifiant connu, avec `…?tab=posts&comment_id=<id>`.
- Les autres pages passent par l'outil `execute` et par le widget que le site interroge quand on clique sur un numéro de page : `/Core/Libs/Common/Widgets/CommentContainer?RH_CommentContainer=<clé:valeur,…>` (préfixe `https://www.nexusmods.com`, valeur encodée), avec un `User-Agent` de navigateur.
- Cloudflare refuse les requêtes en rafale : cinq pages au plus par appel, et peu d'appels. Pour une relecture de routine, le nouveau est toujours en tête : `LAST_PAGE = 1` suffit, `2` si la première page a beaucoup changé.
- Depuis ce poste, Node et Edge en mode headless reçoivent un défi Cloudflare : aucun script local ne remplace `execute`.
- Identifiants du fil, stables : jeu 3662, fil 16773029, mod 1002. S'ils ne marchent plus, les relire dans le code source de la page du mod : `thread_id=` dans le champ caché `reload-tab-url`.

## 2. Traqueur de bugs

`webfetch` sur `https://www.nexusmods.com/<jeu>/mods/<id>?tab=bugs` rend la liste des rapports (titre, statut, réponses, version, date). Seuls les rapports « New issue » sont à inscrire au registre.

## 3. Relire

1. Prendre dans `../documentation.md` (« Sources de retours ») le `SINCE` noté pour la prochaine relecture.
2. Copier le script ci-dessous dans `execute`, tel quel. Régler seulement `LAST_PAGE` et `SINCE`.
3. Lire le résultat. Par page et dans l'ordre d'affichage du site, chaque message donne : auteur (précédé de « auteur du mod » pour l'utilisateur), instant en UTC, identifiant, message auquel il répond, texte intégral — blocs de code entre `[code]` et `[/code]`. L'indentation marque la profondeur de la réponse.
4. Si l'appel échoue ou rend une page vide : « Si ça casse », en bas.

## 4. Traiter

Suivre la « Procédure » de `../documentation.md` : débattre avec l'utilisateur, confronter chaque bug au dépôt, remplir `content/bugs.md` (prochain identifiant : le plus grand numéro du registre, plus un), router après validation, ranger les suggestions dans `choices.md`.

## 5. Clôturer

Dans `../documentation.md` (« Sources de retours »), remplacer la ligne « Derniers commentaires traités » : identifiant et instant UTC du message le plus récent traité, et le `SINCE` suivant — la minute d'après.

## Le script

```js
// Récolte des commentaires Nexus (onglet Posts). À coller tel quel dans l'outil `execute`.
// Réglages : les deux lignes LAST_PAGE et SINCE ; le reste est propre au mod 1002.
const GAME = "pathfinderwrathoftherighteous"; // domaine du jeu, dans l'URL de la page Nexus
const MOD_ID = "1002";
const GAME_ID = "3662"; // identifiants stables du fil de commentaires
const THREAD_ID = "16773029";
const LAST_PAGE = 1; // 1 ou 2 pour une relecture de routine ; 5 au plus par appel, sinon Cloudflare refuse
const SINCE = ""; // instant ISO en UTC, noté dans ../documentation.md : seuls les messages postés après sont affichés ; "" pour tout voir

const BASE = "https://www.nexusmods.com";
const HEADERS = {
  "User-Agent": "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/131.0.0.0 Safari/537.36",
  Accept: "text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8",
  "Accept-Language": "en-US,en;q=0.9",
  Referer: `${BASE}/${GAME}/mods/${MOD_ID}?tab=posts`,
  "X-Requested-With": "XMLHttpRequest",
};

async function get(url) {
  let lastError = new Error(`requête jamais exécutée pour ${url}`);
  for (let attempt = 1; attempt <= 3; attempt++) {
    try {
      const response = await fetch(url, { headers: HEADERS });
      if (response.ok) return response.text();
      lastError = new Error(`HTTP ${response.status} sur ${url}`);
    } catch (error) {
      lastError = error;
    }
    if (!/HTTP (403|429|5\d\d) /.test(lastError.message)) throw lastError;
  }
  throw new Error(`${lastError.message} — refus persistant : réduire LAST_PAGE, ou réessayer plus tard`);
}

const decode = (text) => text
  .replace(/&#x([0-9a-f]+);/gi, (_, hex) => String.fromCodePoint(parseInt(hex, 16)))
  .replace(/&#(\d+);/g, (_, dec) => String.fromCodePoint(Number(dec)))
  .replace(/&nbsp;/g, " ").replace(/&quot;/g, '"').replace(/&#39;/g, "'")
  .replace(/&lt;/g, "<").replace(/&gt;/g, ">").replace(/&amp;/g, "&");
const inline = (html) => decode(html
  .replace(/<br\s*\/?>/gi, "\n")
  .replace(/<li[^>]*>/gi, "\n")
  .replace(/<\/(li|p|div)>/gi, "\n")
  .replace(/<[^>]+>/g, ""));

function bodyToText(html) {
  const parts = [];
  const blocks = /<pre[^>]*>([\s\S]*?)<\/pre>/gi;
  let last = 0;
  let match;
  while ((match = blocks.exec(html))) {
    parts.push(inline(html.slice(last, match.index)));
    const code = match[1].replace(/<br\s*\/?>/gi, "\n").replace(/<span class="wbbtab"><\/span>/g, "    ").replace(/<[^>]+>/g, "");
    parts.push(`[code]\n${decode(code).trim()}\n[/code]`);
    last = match.index + match[0].length;
  }
  parts.push(inline(html.slice(last)));
  return parts.join("").split("\n").map((line) => line.replace(/[ \t]+$/, "")).join("\n").replace(/\n{3,}/g, "\n\n").trim();
}

function parseComments(html) {
  const tokens = [...html.matchAll(/<li class="comment([^"]*)" id="comment-(\d+)"|<ol([^>]*)>|<\/ol>/g)].map((token) => ({
    kind: token[0].startsWith("</ol") ? "close" : token[0].startsWith("<ol") ? "open" : "comment",
    pos: token.index, classes: token[1] || "", id: token[2], attrs: token[3] || "",
  }));
  const comments = [];
  const lists = [];
  const parents = [];
  for (const token of tokens) {
    if (token.kind === "close") { lists.pop(); continue; }
    if (token.kind === "open") { lists.push(token.attrs.includes("comment-kids")); continue; }
    const textStart = html.indexOf('class="comment-content-text"', token.pos);
    const head = html.slice(token.pos, textStart);
    const bodyStart = html.indexOf(">", textStart) + 1;
    const bodyEnd = html.indexOf('<ul class="comment-inline', bodyStart);
    const style = (name) => head.match(new RegExp(`id="${name}-comment-label-\\d+"[^>]*style="([^"]*)"`))?.[1] || "";
    const depth = lists.filter(Boolean).length;
    comments.push({
      id: token.id,
      depth,
      parent: depth > 0 ? parents[depth - 1] : null,
      author: head.match(/<span class="comment-name">\s*<a[^>]*>\s*([^<]+?)\s*<\/a>/)?.[1] || "?",
      modAuthor: token.classes.split(/\s+/).includes("comment-author"),
      epoch: Number(head.match(/<time[^>]*data-date="(\d+)"/)?.[1] || 0),
      locked: !/display:\s*none/.test(style("locked")),
      sticky: !/display:\s*none/.test(style("sticky")),
      body: bodyToText(html.slice(bodyStart, bodyEnd)),
    });
    parents[depth] = token.id;
  }
  return comments;
}

const spec = (page) => [`search_text:`, `game_id:${GAME_ID}`, `object_id:${MOD_ID}`, "object_type:1", `thread_id:${THREAD_ID}`, "tabbed:1", "skip_opening_post:0", "display_title:0", `reload_target:.tabcontent`, `search_text:`, "searchable:true", `page_size:10`, `page:${page}`].join(",");
const fragmentUrl = (page) => `${BASE}/Core/Libs/Common/Widgets/CommentContainer?RH_CommentContainer=${encodeURIComponent(spec(page))}`;

const seen = new Set();
const since = SINCE ? Date.parse(SINCE) / 1000 : Number.NaN;
const lines = [];
let distinct = 0;
let shown = 0;
let pagesRead = 0;
let oldest = Infinity;
let newest = 0;
for (let page = 1; page <= LAST_PAGE; page++) {
  const comments = parseComments(await get(fragmentUrl(page)));
  if (comments.length === 0) { lines.push(`=== Page ${page} : aucun message (fin du fil, ou structure HTML changée) ===`); break; }
  pagesRead++;
  lines.push(`=== Page ${page} ===`);
  for (const comment of comments) {
    if (seen.has(comment.id)) continue;
    seen.add(comment.id);
    distinct++;
    oldest = Math.min(oldest, comment.epoch);
    newest = Math.max(newest, comment.epoch);
    if (since && comment.epoch <= since) continue;
    shown++;
    const indent = "  ".repeat(comment.depth);
    const flags = [comment.modAuthor && "auteur du mod", comment.locked && "verrouillé", comment.sticky && "épinglé"].filter(Boolean);
    const when = new Date(comment.epoch * 1000).toISOString().slice(0, 16).replace("T", " ");
    lines.push(`${indent}[${comment.author}${flags.length ? " | " + flags.join(", ") : ""} | ${when} UTC | #${comment.id}${comment.parent ? " | réponse à #" + comment.parent : ""}]`);
    lines.push(...comment.body.split("\n").map((line) => indent + line));
    lines.push("");
  }
}

if (distinct === 0) return `Mod ${MOD_ID} : aucun message lu sur les pages 1 à ${LAST_PAGE}.`;
const stamp = (epoch) => new Date(epoch * 1000).toISOString().slice(0, 16).replace("T", " ");
return [
  `Mod ${MOD_ID} : pages 1 à ${pagesRead} lues (demandées : 1 à ${LAST_PAGE}).`,
  `Le plus ancien lu : ${stamp(oldest)} UTC — le plus récent : ${stamp(newest)} UTC.`,
  `${distinct} messages distincts, ${shown} affichés${SINCE ? ` (postés après ${SINCE})` : ""}.`,
  "",
  ...lines,
].join("\n");
```

## Si ça casse

- « HTTP 403 … refus persistant » : Cloudflare limite ce client pour un temps. Attendre (une heure, puis le lendemain) et ne répéter qu'une fois ; sinon demander le collage à l'utilisateur, qui reste le moyen le plus sûr.
- « aucun message (fin du fil, ou structure HTML changée) » sur la page 1 : la mise en page de Nexus a changé. Retrouver la forme de la requête et du balisage dans le script `app-*.js` chargé par la page du mod (chercher `RequestHelper` et `CommentContainer`), corriger le script ci-dessus, puis le revérifier avec la commande de test donnée en tête, en mettant au besoin l'échantillon du test à jour.
- Moins de messages distincts qu'annoncé : les fils épinglés sont répétés en tête de chaque page ; le script ne les compte qu'une fois.
