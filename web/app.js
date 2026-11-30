// Skywave for the web: the same catalog (Radio Browser) and look as the desktop app, made for phones.
// No build step and no libraries: plain HTML, CSS and JavaScript, served as files by GitHub Pages.
'use strict';

// ── Texts ───────────────────────────────────────────────────────────────
const TEXTS = {
  en: { imported: n => `${n} favorites added from your computer.`, importSkipped: n => `${n} couldn't be added because they only stream over http.`, discover: 'Discover', discoverSub: 'Stations picked for you', search: 'Search', favorites: 'Favorites', recent: 'Recent',
    searchButton: 'Search', name: 'Station name', country: 'Country', genre: 'Genre', searching: 'Searching…', none: 'No stations found.',
    found: n => `${n} stations found.`, error: "Couldn't reach the station catalog. Check your connection.",
    favEmpty: 'Tap the heart next to a station to save it here.', recentEmpty: 'The stations you listen to will appear here.',
    because: g => `Because you like ${g}`, popular: c => `Popular in ${c}`, trending: 'Trending now', surprise: 'Surprise me',
    connecting: 'Connecting…', live: 'Playing', stopped: 'Stopped', failed: "This station couldn't be played",
    settings: 'Settings', language: 'Language', theme: 'Theme', desktopTitle: 'Skywave for Windows',
    desktopText: 'The desktop app adds song recognition with album covers, an equalizer, even volume, visualizers and much more.',
    desktopButton: 'Download for Windows', credits: 'Stations from Radio Browser · Free and open source' },
  es: { imported: n => `${n} favoritas añadidas desde tu ordenador.`, importSkipped: n => `${n} no se han podido añadir porque solo emiten por http.`, discover: 'Descubrir', discoverSub: 'Emisoras elegidas para ti', search: 'Buscar', favorites: 'Favoritas', recent: 'Recientes',
    searchButton: 'Buscar', name: 'Nombre de la emisora', country: 'País', genre: 'Género', searching: 'Buscando…', none: 'No se han encontrado emisoras.',
    found: n => `${n} emisoras encontradas.`, error: 'No se ha podido conectar con el catálogo de emisoras. Revisa tu conexión.',
    favEmpty: 'Toca el corazón de una emisora para guardarla aquí.', recentEmpty: 'Aquí aparecerán las emisoras que escuches.',
    because: g => `Porque te gusta ${g}`, popular: c => `Popular en ${c}`, trending: 'Tendencias', surprise: 'Sorpréndeme',
    connecting: 'Conectando…', live: 'Sonando', stopped: 'Detenido', failed: 'No se ha podido reproducir esta emisora',
    settings: 'Ajustes', language: 'Idioma', theme: 'Tema', desktopTitle: 'Skywave para Windows',
    desktopText: 'La app de escritorio añade reconocimiento de canciones con portadas, ecualizador, volumen igualado, visualizadores y mucho más.',
    desktopButton: 'Descargar para Windows', credits: 'Emisoras de Radio Browser · Libre y de código abierto' },
  fr: { imported: n => `${n} favoris ajoutés depuis votre ordinateur.`, importSkipped: n => `${n} n'ont pas pu être ajoutés car ils ne diffusent qu'en http.`, discover: 'Découvrir', discoverSub: 'Des stations choisies pour vous', search: 'Rechercher', favorites: 'Favoris', recent: 'Récents',
    searchButton: 'Rechercher', name: 'Nom de la station', country: 'Pays', genre: 'Genre', searching: 'Recherche…', none: 'Aucune station trouvée.',
    found: n => `${n} stations trouvées.`, error: 'Impossible de joindre le catalogue de stations. Vérifiez votre connexion.',
    favEmpty: "Touchez le cœur d'une station pour l'enregistrer ici.", recentEmpty: 'Les stations que vous écoutez apparaîtront ici.',
    because: g => `Parce que vous aimez ${g}`, popular: c => `Populaire : ${c}`, trending: 'Tendances', surprise: 'Surprenez-moi',
    connecting: 'Connexion…', live: 'En lecture', stopped: 'Arrêté', failed: 'Impossible de lire cette station',
    settings: 'Paramètres', language: 'Langue', theme: 'Thème', desktopTitle: 'Skywave pour Windows',
    desktopText: "L'application de bureau ajoute la reconnaissance des chansons avec pochettes, un égaliseur, un volume égalisé, des visualiseurs et bien plus.",
    desktopButton: 'Télécharger pour Windows', credits: 'Stations de Radio Browser · Libre et open source' },
  pt: { imported: n => `${n} favoritas adicionadas do seu computador.`, importSkipped: n => `${n} não puderam ser adicionadas porque só transmitem por http.`, discover: 'Descobrir', discoverSub: 'Estações escolhidas para você', search: 'Buscar', favorites: 'Favoritas', recent: 'Recentes',
    searchButton: 'Buscar', name: 'Nome da estação', country: 'País', genre: 'Gênero', searching: 'Buscando…', none: 'Nenhuma estação encontrada.',
    found: n => `${n} estações encontradas.`, error: 'Não foi possível acessar o catálogo de estações. Verifique sua conexão.',
    favEmpty: 'Toque no coração de uma estação para salvá-la aqui.', recentEmpty: 'As estações que você ouvir vão aparecer aqui.',
    because: g => `Porque você gosta de ${g}`, popular: c => `Popular em ${c}`, trending: 'Em alta', surprise: 'Me surpreenda',
    connecting: 'Conectando…', live: 'Tocando', stopped: 'Parado', failed: 'Não foi possível tocar esta estação',
    settings: 'Configurações', language: 'Idioma', theme: 'Tema', desktopTitle: 'Skywave para Windows',
    desktopText: 'O app para computador adiciona reconhecimento de músicas com capas, equalizador, volume equilibrado, visualizadores e muito mais.',
    desktopButton: 'Baixar para Windows', credits: 'Estações do Radio Browser · Livre e de código aberto' },
  de: { imported: n => `${n} Favoriten vom Computer hinzugefügt.`, importSkipped: n => `${n} konnten nicht hinzugefügt werden, weil sie nur über http senden.`, discover: 'Entdecken', discoverSub: 'Für dich ausgewählte Sender', search: 'Suche', favorites: 'Favoriten', recent: 'Zuletzt',
    searchButton: 'Suchen', name: 'Sendername', country: 'Land', genre: 'Genre', searching: 'Suche…', none: 'Keine Sender gefunden.',
    found: n => `${n} Sender gefunden.`, error: 'Der Senderkatalog ist nicht erreichbar. Prüfe deine Verbindung.',
    favEmpty: 'Tippe auf das Herz eines Senders, um ihn hier zu speichern.', recentEmpty: 'Die Sender, die du hörst, erscheinen hier.',
    because: g => `Weil du ${g} magst`, popular: c => `Beliebt in ${c}`, trending: 'Gerade angesagt', surprise: 'Überrasch mich',
    connecting: 'Verbinde…', live: 'Läuft', stopped: 'Gestoppt', failed: 'Dieser Sender konnte nicht abgespielt werden',
    settings: 'Einstellungen', language: 'Sprache', theme: 'Design', desktopTitle: 'Skywave für Windows',
    desktopText: 'Die Desktop-App bietet zusätzlich Songerkennung mit Covern, Equalizer, gleiche Lautstärke, Visualizer und vieles mehr.',
    desktopButton: 'Für Windows herunterladen', credits: 'Sender von Radio Browser · Frei und Open Source' },
};
const LANG_NAMES = { en: 'English', es: 'Español', fr: 'Français', pt: 'Português', de: 'Deutsch' };

// ── Themes (the same palettes as the desktop app) ──────────────────────
const hex = h => [1, 3, 5].map(i => parseInt(h.slice(i, i + 2), 16));
const mix = (a, b, t) => a.map((v, i) => Math.round(v + (b[i] - v) * t));
const rgb = c => `rgb(${c.join(',')})`;
function build(win, tint, accent, text, hero) {
  const w = hex(win), t = hex(tint), a = hex(accent), x = hex(text), lift = k => mix(w, t, k);
  return { window: w, sidebar: mix(w, [0, 0, 0], .33), surface: lift(.055), hover: lift(.075), card: lift(.10), tile: lift(.13),
    input: lift(.115), line: lift(.14), hero: hero ? hex(hero) : mix(w, a, .16), text: x, navText: mix(w, x, .68),
    muted: mix(w, x, .6), faint: mix(w, x, .37), accent: a };
}
const THEMES = {
  skywave: { name: 'Skywave', p: { window: hex('#0F1218'), sidebar: hex('#0A0D12'), surface: hex('#141A24'), hover: hex('#161D29'),
    card: hex('#1A212C'), tile: hex('#1E2633'), input: hex('#1C2330'), line: hex('#222A36'), hero: hex('#1B2940'), text: hex('#E6EAF0'),
    navText: hex('#9AA4B5'), muted: hex('#8A94A6'), faint: hex('#5C6678'), accent: hex('#4FA3FF') } },
  amethyst: { name: 'Amethyst', p: build('#120F1A', '#A98BE6', '#A77BFF', '#ECE6F5') },
  emerald: { name: 'Emerald', p: build('#0D1411', '#7FD0AE', '#3DDC97', '#E4F0EA') },
  ember: { name: 'Ember', p: build('#15110E', '#E0A77D', '#FF8A3D', '#F3EAE2') },
  rose: { name: 'Rose', p: build('#160E13', '#E08AB0', '#FF5FA2', '#F5E6EE') },
  sunset: { name: 'Sunset', p: build('#1A1017', '#E39A8C', '#FF7A59', '#F7E9E4', '#40192E') },
  ocean: { name: 'Ocean', p: build('#08141A', '#6FC3D6', '#2ED3C9', '#E2F2F4', '#0B3644') },
  forest: { name: 'Forest', p: build('#10140E', '#A8C48A', '#9BD25B', '#ECF0E4', '#23331A') },
};

// ── Saved state (in this browser only) ─────────────────────────────────
const load = (k, d) => { try { return JSON.parse(localStorage.getItem('skywave.' + k)) ?? d; } catch { return d; } };
const save = (k, v) => { try { localStorage.setItem('skywave.' + k, JSON.stringify(v)); } catch { /* private mode */ } };

const browserLang = (navigator.language || 'en').slice(0, 2);
let lang = load('lang', TEXTS[browserLang] ? browserLang : 'en');
let theme = load('theme', 'skywave');
let favorites = load('favorites', []);
let recent = load('recent', []);
let current = null;
const T = () => TEXTS[lang];

// Only what the app needs from each catalog entry is kept.
const slim = s => ({ id: s.stationuuid, name: (s.name || '').trim(), url: s.url_resolved || s.url, favicon: s.favicon || '',
  homepage: s.homepage || '', tags: s.tags || '', country: s.country || '', cc: s.countrycode || '', codec: s.codec || '', bitrate: s.bitrate || 0 });

// ── Radio Browser ──────────────────────────────────────────────────────
const MIRRORS = ['https://de1.api.radio-browser.info', 'https://fi1.api.radio-browser.info', 'https://de2.api.radio-browser.info'];
async function api(path) {
  for (const base of MIRRORS) {
    try {
      const r = await fetch(base + path);
      if (r.ok) return await r.json();
    } catch { /* try the next mirror */ }
  }
  throw new Error('catalog unreachable');
}
// A secure page can only play secure (https) streams, so others are left out.
const stations = async query => (await api('/json/stations/search?hidebroken=true&is_https=true&reverse=true&' + query))
  .filter(s => (s.url_resolved || '').startsWith('https://')).map(slim);

// ── Small helpers ──────────────────────────────────────────────────────
const $ = id => document.getElementById(id);
const esc = s => String(s).replace(/[&<>"']/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' })[c]);
const cap = s => s ? s[0].toUpperCase() + s.slice(1) : s;
const regionName = cc => { try { return new Intl.DisplayNames([lang], { type: 'region' }).of(cc.toUpperCase()); } catch { return cc; } };
const isFav = s => favorites.some(f => f.id === s.id);
const describe = s => [s.country, s.tags.split(',').slice(0, 2).join(', ')].filter(Boolean).join(' · ');

const ICONS = {
  play: '<svg viewBox="0 0 24 24"><path d="M8 5v14l11-7z"/></svg>',
  stop: '<svg viewBox="0 0 24 24"><path d="M7 7h10v10H7z"/></svg>',
  heart: '<svg viewBox="0 0 24 24"><path d="M12 21.35l-1.45-1.32C5.4 15.36 2 12.28 2 8.5 2 5.42 4.42 3 7.5 3c1.74 0 3.41.81 4.5 2.09C13.09 3.81 14.76 3 16.5 3 19.58 3 22 5.42 22 8.5c0 3.78-3.4 6.86-8.55 11.54L12 21.35z"/></svg>',
};

// Logo: the station's own picture when it's served securely, otherwise its first letter.
function logo(el, s) {
  el.textContent = (s.name[0] || '♪').toUpperCase();
  el.classList.remove('has-img');
  if (!s.favicon.startsWith('https://')) return;
  const img = new Image();
  img.alt = '';
  img.onload = () => { el.textContent = ''; el.appendChild(img); el.classList.add('has-img'); };
  img.src = s.favicon;
}

function rowHtml(s) {
  return `<div class="row${current && current.id === s.id ? ' playing' : ''}" tabindex="0" data-id="${esc(s.id)}">
    <div class="logo"></div>
    <div class="meta"><span class="name">${esc(s.name)}</span><span class="desc">${esc(describe(s))}</span></div>
    <button class="heart${isFav(s) ? ' on' : ''}" aria-label="Favorite">${ICONS.heart}</button></div>`;
}

// Draws a list of stations and wires taps: the row plays, the heart toggles the favorite.
function renderList(el, list) {
  el.innerHTML = list.map(rowHtml).join('');
  [...el.children].forEach((row, i) => {
    logo(row.querySelector('.logo'), list[i]);
    row.onclick = e => e.target.closest('.heart') ? toggleFav(list[i]) : play(list[i]);
    row.onkeydown = e => { if (e.key === 'Enter') play(list[i]); };
  });
}

// ── Pages ──────────────────────────────────────────────────────────────
let page = 'discover';
function show(p) {
  page = p;
  document.querySelectorAll('.page').forEach(el => el.hidden = el.id !== 'page-' + p);
  document.querySelectorAll('.tabs button').forEach(b => b.classList.toggle('on', b.dataset.page === p));
  if (p === 'favorites') renderLibrary();
  if (p === 'recent') renderLibrary();
  window.scrollTo(0, 0);
}

function renderLibrary() {
  renderList($('favList'), favorites);
  renderList($('recentList'), recent);
  $('favEmpty').hidden = favorites.length > 0;
  $('recentEmpty').hidden = recent.length > 0;
}

// ── Search ─────────────────────────────────────────────────────────────
// Country and genre dropdowns, in alphabetical order. Picking one searches straight away.
let filterData = null;
async function loadFilters() {
  try {
    filterData ??= await Promise.all([
      api('/json/countries?order=stationcount&reverse=true&hidebroken=true'),
      api('/json/tags?order=stationcount&reverse=true&hidebroken=true&limit=200'),
    ]);
  } catch { filterData = null; }
  const [countries, tags] = filterData || [[], []];
  const fill = (el, first, items) => {
    const keep = el.value;
    el.innerHTML = `<option value="">${esc(first)}</option>` + items.sort((a, b) => a[1].localeCompare(b[1], lang))
      .map(([v, n]) => `<option value="${esc(v)}">${esc(n)}</option>`).join('');
    el.value = keep;
  };
  fill($('qCountry'), T().country, countries.filter(c => c.iso_3166_1 && c.stationcount > 0).map(c => [c.iso_3166_1, regionName(c.iso_3166_1)]));
  fill($('qTag'), T().genre, tags.filter(t => t.name.length < 25).map(t => [t.name, cap(t.name)]));
}

async function search() {
  const name = $('qName').value.trim(), country = $('qCountry').value, tag = $('qTag').value;
  const q = new URLSearchParams({ order: 'clickcount', limit: '60' });
  if (name) q.set('name', name);
  if (country) q.set('countrycode', country);
  if (tag) { q.set('tag', tag); q.set('tagExact', 'true'); }
  $('searchStatus').textContent = T().searching;
  $('searchResults').innerHTML = '';
  try {
    const list = await stations(q.toString());
    $('searchStatus').textContent = list.length ? T().found(list.length) : T().none;
    renderList($('searchResults'), list);
  } catch { $('searchStatus').textContent = T().error; }
}

// ── Discover ───────────────────────────────────────────────────────────
async function loadDiscover() {
  const mine = [...favorites, ...favorites, ...recent]; // favorites count double
  const count = new Map();
  mine.forEach(s => s.tags.split(',').map(t => t.trim().toLowerCase()).filter(t => t.length > 1 && t.length < 25)
    .forEach(t => count.set(t, (count.get(t) || 0) + 1)));
  const genres = [...count].sort((a, b) => b[1] - a[1]).slice(0, 2).map(e => e[0]);
  const ccCount = new Map();
  mine.filter(s => s.cc).forEach(s => ccCount.set(s.cc, (ccCount.get(s.cc) || 0) + 1));
  const cc = [...ccCount].sort((a, b) => b[1] - a[1])[0]?.[0] || (navigator.language.split('-')[1] || '').toUpperCase();

  const rows = [
    ...genres.map(g => [T().because(cap(g)), `order=clickcount&limit=40&tagExact=true&tag=${encodeURIComponent(g)}`]),
    ...(cc ? [[T().popular(regionName(cc)), `order=clickcount&limit=40&countrycode=${cc}`]] : []),
    [T().trending, 'order=clicktrend&limit=30'],
    [T().surprise, 'order=random&limit=30'],
  ];
  const known = new Set(mine.map(s => s.id)), seen = new Set();
  const results = await Promise.allSettled(rows.map(r => stations(r[1])));
  const box = $('discoverRows');
  box.innerHTML = '';
  results.forEach((r, i) => {
    if (r.status !== 'fulfilled') return;
    const list = r.value.filter(s => !(i < genres.length + (cc ? 1 : 0) && known.has(s.id)) && !seen.has(s.id) && seen.add(s.id)).slice(0, 20);
    if (!list.length) return;
    const row = document.createElement('div');
    row.className = 'drow';
    row.innerHTML = `<h3>${esc(rows[i][0])}</h3><div class="strip">${list.map(s =>
      `<div class="card" tabindex="0"><div class="logo"></div><span class="name">${esc(s.name)}</span></div>`).join('')}</div>`;
    [...row.querySelectorAll('.card')].forEach((c, k) => {
      logo(c.querySelector('.logo'), list[k]);
      c.onclick = () => play(list[k]);
      c.onkeydown = e => { if (e.key === 'Enter') play(list[k]); };
    });
    box.appendChild(row);
  });
  if (!box.children.length) box.innerHTML = `<p class="status">${esc(T().error)}</p>`;
}

// ── Playback ───────────────────────────────────────────────────────────
const audio = $('audio');
audio.volume = load('volume', 80) / 100;

function play(s) {
  current = s;
  audio.src = s.url;
  audio.play().catch(() => setState('failed'));
  setState('connecting');
  fetch(MIRRORS[0] + '/json/url/' + encodeURIComponent(s.id)).catch(() => {}); // counts the listen in the catalog
  recent = [s, ...recent.filter(r => r.id !== s.id)].slice(0, 30);
  save('recent', recent);
  save('last', s);
  updatePlayer();
  if (page === 'recent' || page === 'favorites') renderLibrary();
  if ('mediaSession' in navigator) {
    navigator.mediaSession.metadata = new MediaMetadata({ title: s.name, artist: 'Skywave', album: describe(s),
      artwork: s.favicon.startsWith('https://') ? [{ src: s.favicon, sizes: '256x256' }] : [{ src: 'icon-512.png', sizes: '512x512' }] });
  }
}

function stop() { audio.pause(); audio.removeAttribute('src'); audio.load(); setState('stopped'); }
const isPlaying = () => !audio.paused && !!audio.getAttribute('src');
function toggle() { if (!current) return; isPlaying() ? stop() : play(current); }

// Previous / next go through the favorites, like on the desktop app.
function skip(dir) {
  if (!favorites.length) return;
  const i = current ? favorites.findIndex(f => f.id === current.id) : -1;
  play(favorites[i < 0 ? 0 : (i + dir + favorites.length) % favorites.length]);
}

let state = 'stopped';
function setState(st) { state = st; updatePlayer(); }
audio.addEventListener('playing', () => setState('live'));
audio.addEventListener('waiting', () => setState('connecting'));
audio.addEventListener('error', () => { if (audio.getAttribute('src')) setState('failed'); });

function toggleFav(s) {
  favorites = isFav(s) ? favorites.filter(f => f.id !== s.id) : [s, ...favorites];
  save('favorites', favorites);
  document.querySelectorAll(`.row[data-id="${CSS.escape(s.id)}"] .heart`).forEach(h => h.classList.toggle('on', isFav(s)));
  if (page === 'favorites') renderLibrary();
  updatePlayer();
}

function updatePlayer() {
  $('mini').hidden = !current;
  document.documentElement.style.setProperty('--mini', current ? '68px' : '0px');
  if (!current) return;
  const playIcon = state === 'live' || state === 'connecting' ? ICONS.stop : ICONS.play;
  $('miniName').textContent = $('nowName').textContent = current.name;
  $('miniState').innerHTML = $('nowState').innerHTML = (state === 'live' ? '<span class="eq"><i></i><i></i><i></i></span>' : '') + esc(T()[state]);
  $('miniPlay').innerHTML = $('nowPlay').innerHTML = playIcon;
  $('nowInfo').textContent = [current.country, current.bitrate ? `${current.bitrate} kbps` : '', current.codec].filter(Boolean).join(' · ');
  $('nowFav').innerHTML = ICONS.heart;
  $('nowFav').classList.toggle('fav-on', isFav(current));
  $('nowSite').hidden = !current.homepage;
  $('nowSite').href = current.homepage || '#';
  $('now').classList.toggle('live', state === 'live');
  if ($('miniLogo').dataset.id !== current.id) {
    $('miniLogo').dataset.id = current.id;
    logo($('miniLogo'), current);
    logo($('nowLogo'), current);
    $('nowTags').innerHTML = current.tags.split(',').map(t => t.trim()).filter(t => t && t.length < 25).slice(0, 4)
      .map(t => `<span>${esc(cap(t))}</span>`).join('');
    $('nowBg').style.backgroundImage = current.favicon.startsWith('https://') ? `url("${current.favicon.replace(/"/g, '%22')}")` : 'none';
  }
  document.querySelectorAll('.row').forEach(r => r.classList.toggle('playing', r.dataset.id === current.id));
}

// ── Settings ───────────────────────────────────────────────────────────
function applyTheme(id) {
  theme = THEMES[id] ? id : 'skywave';
  save('theme', theme);
  const p = THEMES[theme].p, root = document.documentElement.style;
  Object.entries(p).forEach(([k, v]) => root.setProperty('--' + k, rgb(v)));
  document.querySelector('meta[name="theme-color"]').content = rgb(p.sidebar);
  document.querySelectorAll('.theme').forEach(b => b.classList.toggle('on', b.dataset.id === theme));
}

function applyLanguage(code) {
  lang = TEXTS[code] ? code : 'en';
  save('lang', lang);
  document.documentElement.lang = lang;
  document.querySelectorAll('[data-t]').forEach(el => el.textContent = T()[el.dataset.t]);
  $('qName').placeholder = T().name;
  updatePlayer();
}

function buildSettings() {
  $('langSelect').innerHTML = Object.entries(LANG_NAMES).map(([c, n]) => `<option value="${c}">${n}</option>`).join('');
  $('langSelect').value = lang;
  $('langSelect').onchange = () => { applyLanguage($('langSelect').value); loadFilters(); loadDiscover(); };
  $('themeList').innerHTML = Object.entries(THEMES).map(([id, t]) =>
    `<button class="theme" data-id="${id}"><i style="background:linear-gradient(180deg,${rgb(t.p.hero)},${rgb(t.p.window)});box-shadow:inset 0 -10px 0 ${rgb(t.p.accent)}"></i>${t.name}</button>`).join('');
  document.querySelectorAll('.theme').forEach(b => b.onclick = () => applyTheme(b.dataset.id));
}

// ── Favorites from the desktop app ─────────────────────────────────────
// The desktop app's "Send to phone" opens this page with #import=<station ids, 16 bytes each, base64url>.
let toastTimer;
function toast(text) {
  $('toast').textContent = text;
  $('toast').hidden = false;
  clearTimeout(toastTimer);
  toastTimer = setTimeout(() => $('toast').hidden = true, 6000);
}

async function importFavorites() {
  const m = location.hash.match(/^#import=([A-Za-z0-9_-]+)$/);
  if (!m) return;
  history.replaceState(null, '', location.pathname + location.search);
  const bin = atob(m[1].replace(/-/g, '+').replace(/_/g, '/'));
  const ids = [];
  for (let i = 0; i + 16 <= bin.length; i += 16) {
    const h = [...bin.slice(i, i + 16)].map(c => c.charCodeAt(0).toString(16).padStart(2, '0')).join('');
    ids.push(`${h.slice(0, 8)}-${h.slice(8, 12)}-${h.slice(12, 16)}-${h.slice(16, 20)}-${h.slice(20)}`);
  }
  if (!ids.length) return;
  try {
    const found = await api('/json/stations/byuuid?uuids=' + ids.join(','));
    const playable = found.filter(s => (s.url_resolved || '').startsWith('https://')).map(slim)
      .sort((a, b) => ids.indexOf(a.id) - ids.indexOf(b.id));
    const added = playable.filter(s => !isFav(s));
    favorites = [...favorites, ...added];
    save('favorites', favorites);
    show('favorites');
    toast([T().imported(added.length), found.length > playable.length ? T().importSkipped(found.length - playable.length) : '']
      .filter(Boolean).join(' '));
  } catch { toast(T().error); }
}

// ── Start ──────────────────────────────────────────────────────────────
document.querySelectorAll('.tabs button').forEach(b => b.onclick = () => show(b.dataset.page));
$('searchForm').onsubmit = e => { e.preventDefault(); search(); };
$('qCountry').onchange = $('qTag').onchange = search;
$('mini').onclick = e => { if (!e.target.closest('#miniPlay')) $('now').hidden = false; };
$('miniPlay').onclick = toggle;
$('nowPlay').onclick = toggle;
$('nowPrev').onclick = () => skip(-1);
// Swiping the mini player or the big logo sideways skips between favorites.
function swipe(el, onSwipe) {
  let x = 0, y = 0;
  el.addEventListener('touchstart', e => { x = e.touches[0].clientX; y = e.touches[0].clientY; }, { passive: true });
  el.addEventListener('touchend', e => {
    const dx = e.changedTouches[0].clientX - x, dy = e.changedTouches[0].clientY - y;
    if (Math.abs(dx) > 50 && Math.abs(dx) > Math.abs(dy) * 1.5) onSwipe(dx < 0 ? 1 : -1);
  });
}
const slide = dir => {
  if (!favorites.length) return;
  skip(dir);
  ['nowLogo', 'miniLogo'].forEach(id => { const el = $(id); el.classList.remove('in-l', 'in-r'); void el.offsetWidth; el.classList.add(dir > 0 ? 'in-r' : 'in-l'); });
};
swipe($('mini'), slide);
swipe($('nowLogo'), slide);
$('nowNext').onclick = () => skip(1);
$('nowFav').onclick = () => current && toggleFav(current);
$('closeNow').onclick = () => $('now').hidden = true;
$('openSettings').onclick = () => $('settings').hidden = false;
$('closeSettings').onclick = () => $('settings').hidden = true;
$('volume').value = Math.round(audio.volume * 100);
$('volume').oninput = () => { audio.volume = $('volume').value / 100; save('volume', +$('volume').value); };

if ('mediaSession' in navigator) {
  navigator.mediaSession.setActionHandler('play', () => current && play(current));
  navigator.mediaSession.setActionHandler('pause', stop);
  navigator.mediaSession.setActionHandler('stop', stop);
  navigator.mediaSession.setActionHandler('previoustrack', () => skip(-1));
  navigator.mediaSession.setActionHandler('nexttrack', () => skip(1));
}

buildSettings();
applyTheme(theme);
applyLanguage(lang);
current = load('last', null); // the last station waits, ready to play
updatePlayer();
show('discover');
loadFilters();
loadDiscover();
importFavorites();
window.addEventListener('hashchange', importFavorites);
if ('serviceWorker' in navigator) navigator.serviceWorker.register('sw.js').catch(() => {});
