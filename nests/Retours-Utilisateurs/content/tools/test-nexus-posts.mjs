// Test hors ligne du script de documentation/lire-commentaires-nexus.md.
// Usage, depuis la racine du dépôt : node nests/Retours-Utilisateurs/content/tools/test-nexus-posts.mjs
// Extrait le bloc de script du document et l'exécute tel quel, avec un `fetch` simulé construit
// d'après le balisage réel du 04/12/2026. Trois scénarios : relecture routinière filtrée par
// date, lecture complète sans filtre, refus de Cloudflare. Attendre cinq messages affichés
// dans le second scénario, deux dans le premier, une erreur « refus persistant » dans le troisième.
import { readFileSync } from "node:fs";

const docPath = new URL("../../documentation/lire-commentaires-nexus.md", import.meta.url);
const doc = readFileSync(docPath, "utf8");
const match = doc.match(/```js\r?\n([\s\S]*?)\r?\n```/);
if (!match) throw new Error(`bloc de script introuvable dans ${docPath.pathname}`);
const script = match[1];

const li = (id, author, epoch, body, classes = "comment ", extra = "") => `
<li class="${classes}" id="comment-${id}">
  <div class="comment-head clearfix">
    <a class="comment-user" href="https://next.nexusmods.com/profile/${author}">
      <img src="x" title="${author}" alt="${author}" width="55" height="55" />
    </a>
    <div class="comment-details">
      <span class="comment-name">
        <a href="https://next.nexusmods.com/profile/${author}">
          ${author}
        </a>
      </span>
    </div>
  </div>
  <div class="comment-content">
    <div id="locked-comment-label-${id}" class="locked" style="${id === 176320077 ? "" : "display:none;"}">
      Locked
    </div>
    <div id="sticky-comment-label-${id}" class="sticky" style="display:none;">
      Sticky
    </div>
    <time class="dst-date-adjust" data-date="${epoch}" data-date-format="d M Y, g:iA">04 Dec 2026, 3:05PM</time>
    <div class="comment-content-text" id="comment-content-${id}" style="">
      ${body}
    </div>
    <ul class="comment-inline clearfix">
    </ul>
  </div>${extra}
</li>`;
const page1 = "<ol>" + li(181104327, "tommas666", 1796396748, `Hi! I don't know &quot;this&quot; &amp; that.<br><br>Test:<br>- a &lt;b&gt; thing`, "comment ",
  `<ol class="comment-kids">${li(181105833, "Tyraen1er", 1796404496, `Reply with <pre><code>[HarmonyPatch(typeof(AbilityData))]  <br><span class="wbbtab"></span><span class="wbbtab"></span>&nbsp;public static class X<br>{<br>}</code></pre> end`, "comment comment-author")}${li(181110486, "tommas666", 1796411100, `body<ol><li>num list item</li><li>two</li></ol>after`, "comment ", `<ol class="comment-kids">${li(181114314, "Tyraen1er", 1796418360, "Thanks", "comment comment-author")}</ol>`)}</ol>`)
  + li(176320077, "nexusno2000", 1790500440, "Cold iron") + "</ol>";
const pages = { 1: page1, 2: "<ol></ol>" };

const AsyncFunction = (async function () {}).constructor;

async function scenario(label, lastPage, since, table) {
  const source = script
    .replace(/^const LAST_PAGE = .*$/m, `const LAST_PAGE = ${lastPage};`)
    .replace(/^const SINCE = .*$/m, `const SINCE = ${since === null ? '""' : JSON.stringify(since)};`);
  let calls = 0;
  const fetchStub = async (url) => {
    calls++;
    const page = Number(decodeURIComponent(url).match(/page:(\d+)/)[1]);
    const html = table[page];
    return html === undefined
      ? { ok: false, status: 403, text: async () => "" }
      : { ok: true, status: 200, text: async () => html };
  };
  try {
    const output = await new AsyncFunction("fetch", source)(fetchStub);
    console.log(`--- ${label} (${calls} requête(s)) ---\n${output}\n`);
  } catch (error) {
    console.log(`--- ${label} (${calls} requête(s)) : ERREUR ---\n${error.message}\n`);
  }
}

await scenario("routine : une page, SINCE fixé", 1, "2026-12-04T18:07:00Z", pages);
await scenario("complet : deux pages, sans filtre", 2, null, pages);
await scenario("tout refusé", 1, "2026-12-04T18:07:00Z", {});
