// Każda wartość z filtra, która pasuje do angielskiej gry, musi pasować też po spolszczeniu.
//   node test/loot-filters.mjs <angielskie tabele> <tabele po spolszczeniu> <filtr>...
import fs from 'fs';
import { loadSchema, ValidFor } from '../src/schema.mjs';
import { readScalarStrings } from '../src/datWriter.mjs';
const [enDir, plDir, ...filters] = process.argv.slice(2);
const schema = await loadSchema();
const names = (dir, t) => {
  const p = [dir, enDir].map((d) => `${d}/${t}.datc64`).find((f) => fs.existsSync(f)); // brak w staging = plik bez zmian
  return [...new Set(readScalarStrings(fs.readFileSync(p), t, schema, ValidFor.PoE2).Name.filter(Boolean))];
};
const TABLE = { class: 'ItemClasses', basetype: 'BaseItemTypes', hasexplicitmod: 'Mods', hasimplicitmod: 'Mods', hasmod: 'Mods' };
const sets = Object.fromEntries([...new Set(Object.values(TABLE))].map((t) => [t, { en: names(enDir, t), pl: names(plDir, t) }]));
let bad = 0;
for (const f of filters) {
  let checked = 0; const lost = new Set(), unknown = new Set();
  for (const line of fs.readFileSync(f, 'utf8').split(/\r?\n/)) {
    const m = /^\s*(Class|BaseType|HasExplicitMod|HasImplicitMod|HasMod)\b\s*([^"#]*)(.*)/i.exec(line);
    if (!m) continue;
    const exact = m[2].includes('=='), s = sets[TABLE[m[1].toLowerCase()]];
    const vals = [...m[3].matchAll(/"([^"]*)"/g)].map((x) => x[1]);
    for (const v of vals.length ? vals : m[2].replace(/[=!<>]+\d*/g, '').trim().split(/\s+/).filter(Boolean)) {
      const hit = (l) => l.some((n) => exact ? n === v : n.toLowerCase().includes(v.toLowerCase()));
      checked++;
      if (!hit(s.en)) unknown.add(`${m[1]} ${v}`); else if (!hit(s.pl)) lost.add(`${m[1]} ${v}`);
    }
  }
  bad += lost.size + (checked ? 0 : 1);
  console.log(`${lost.size || !checked ? 'BŁĄD' : 'OK'} ${f.split(/[\\/]/).pop()}: sprawdzone ${checked}, zepsute ${lost.size}, nieznane też w angielskiej grze ${unknown.size}`, [...lost].slice(0, 12), [...unknown].slice(0, 5));
}
process.exit(bad ? 1 : 0);
