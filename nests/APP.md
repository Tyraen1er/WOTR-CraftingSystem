# Nest app

A nest may carry a web app in the optional `app/` folder at its root. Trieste
looks for `app/index.html` only: when it exists, the nests canvas shows a button
next to the nest that opens it in a Trieste tab.

## What the app is

- A static page: HTML, CSS, JavaScript and data files. Trieste serves the
  `app/` folder itself and never starts a server or background service for the
  app; its only programs are the short actions below. Do not build a server to
  bridge the gap.
- The app's own data lives in `app/`, never in `content/`; data that agents or
  scripts prepare for the page is written into `app/` too. Without the
  consents below, the page sees nothing outside this folder.
- Settings that belong to one user stay in the browser storage (`localStorage`,
  `IndexedDB`): the app keeps the same address from one launch to the next.
- Do not use cookies: every served site of a project shares them.

## Saving data

- The page saves a data file of `app/` with a `PUT` to its address. The first
  write asks the user's consent in a bar of the tab; the consent is remembered
  on this computer and withdrawn by right-clicking the page.
- Data files only: pages, scripts, styles and SVG are refused, as are names
  without an extension, `actions/`, `package.json` and `node_modules`. The
  parent folder must already exist; the page can neither delete a file nor
  create a folder.
- Send `If-Match` with the `ETag` of the version you read: a newer version on
  disk answers `412` instead of being overwritten.

## Reading the project

- `fetch('/.trieste/project/<path>')` reads any file of the project, read-only.
  A folder path answers JSON: `{ entries: [{ name, type, size, modified }],
  truncated }`, `type` being `file` or `directory`.
- Hidden files, secrets and keys are never served. Files come back as data:
  pages and scripts arrive as plain text and never run in the app.
- The first read asks the user's consent, like saving. Without it, `403`.

## Actions

- When the page needs more than reading — run a tool, write outside `app/`,
  reach the network with secrets — put a short script in
  `app/actions/<name>.mjs` (letters, digits, `-`, `_`). The page calls
  `fetch('/.trieste/actions/<name>', { method: 'POST', body: JSON.stringify(params) })`.
- Trieste runs the script with the Node it ships, from the project root
  (`process.cwd()`), with the request body on standard input; whatever it
  writes on standard output becomes the response, as JSON. Exit code 0 answers
  `200`; any other answers `500` with the end of its standard error. Set
  `process.exitCode` rather than calling `process.exit()`, which can cut the
  output.
- One minute and 8 MiB of output at most: the script and anything it started
  are then stopped. Nothing keeps running. To follow a state, the page asks
  again at intervals.
- Import only Node built-ins and files of `app/actions/`: no dependencies to
  install, no folder links.
- The first call asks the user's consent; any change to a file of
  `app/actions/` asks again. A refusal holds until Trieste restarts.

Consents stay on the computer that granted them: they never travel with the
nest, so a colleague's copy of the app asks again.
