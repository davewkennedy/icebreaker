// Builds a level grid (.GRD) from tools/levels/capstone-levels.txt, in the binary format
// David reverse-engineered in 2008 (LevelGridPipeline/LevelGridProcessor.cs is the
// reference). Run from the icebreaker folder:  node tools/make-grd.js
// Writes port/Game/Content/Level Grids/CAPSTONE.GRD.
//
// Layout (little-endian), per the processor:
//   header:  int16 2, int16 0, int32 0, byte levelCount, int32 0, int32 0
//   per level (names table): int16 0, int16 nameEnd (cumulative), int32 0
//   names:   the level names, back to back, one byte per character
//   per level: int16 0, int32 0, 196 terrain bytes, 1 wasteland byte,
//              196 object bytes, 1 music byte, 4 seeker-count bytes (0 here),
//              int16 descriptionLength, description bytes
// The fields the 2008 notes call "magicNumber" are ignored by the processor; zeros are
// written there.
const fs = require('fs');
const path = require('path');

const SIZE = 14, TILES = SIZE * SIZE;
const TERRAIN = { '.': 1, g: 6, i: 17, v: 12, l: 21, p: 23, s: 36, w: 45, u: 38 };
const OBJECTS = { '.': 0, B: 1, R: 2, G: 3, P: 4, W: 21, C: 22 };
for (let r = 1; r <= 9; r++) OBJECTS[String(r)] = 8 + r;   // rocks: ROCK_1 = 9 ... ROCK_9 = 17

const srcFile = path.join('tools', 'levels', 'capstone-levels.txt');
const outFile = path.join('port', 'Game', 'Content', 'Level Grids', 'CAPSTONE.GRD');

function parse(text) {
  const lines = text.split(/\r?\n/).filter((l) => !l.startsWith('#'));
  const levels = [];
  let cur = null, grid = [];
  const flushGrid = () => {
    if (!cur || !grid.length) return;
    if (grid.length !== SIZE) throw new Error(`${cur.name}: a grid has ${grid.length} rows, not ${SIZE}`);
    (cur.terrain ? (cur.objects = grid) : (cur.terrain = grid));
    grid = [];
  };
  for (const raw of lines) {
    const line = raw.trimEnd();
    const kv = /^(level|music|wasteland|description):\s*(.*)$/.exec(line);
    if (kv) {
      if (kv[1] === 'level') { flushGrid(); cur = { name: kv[2] }; levels.push(cur); }
      else cur[kv[1]] = kv[2];
    } else if (line === '') flushGrid();
    else {
      if (line.length !== SIZE) throw new Error(`${cur && cur.name}: row "${line}" is not ${SIZE} wide`);
      grid.push(line);
    }
  }
  flushGrid();
  return levels;
}

function encodeGrid(rows, table, what, name) {
  const out = [];
  for (const row of rows) for (const ch of row) {
    if (!(ch in table)) throw new Error(`${name}: unknown ${what} char "${ch}"`);
    out.push(table[ch]);
  }
  return out;
}

const levels = parse(fs.readFileSync(srcFile, 'utf8'));
const bytes = [];
const u8 = (v) => bytes.push(v & 0xff);
const i16 = (v) => { u8(v); u8(v >> 8); };
const i32 = (v) => { i16(v); i16(v >> 16); };
const ascii = (s) => { for (const ch of s) { const c = ch.charCodeAt(0); if (c > 126) throw new Error(`non-ASCII in "${s}"`); u8(c); } };

i16(2); i16(0); i32(0); u8(levels.length); i32(0); i32(0);
let end = 0;
for (const lv of levels) { end += lv.name.length; i16(0); i16(end); i32(0); }
for (const lv of levels) ascii(lv.name);
for (const lv of levels) {
  if (!lv.objects) throw new Error(`${lv.name}: needs a terrain grid and an object grid`);
  i16(0); i32(0);
  encodeGrid(lv.terrain, TERRAIN, 'terrain', lv.name).forEach(u8);
  u8(TERRAIN[lv.wasteland || '.']);
  encodeGrid(lv.objects, OBJECTS, 'object', lv.name).forEach(u8);
  u8(Number(lv.music || 0));
  u8(0); u8(0); u8(0); u8(0);                 // no seekers
  const desc = lv.description || '';
  i16(desc.length); ascii(desc);
}
fs.writeFileSync(outFile, Buffer.from(bytes));
console.log(`${levels.length} levels -> ${outFile} (${bytes.length} bytes): ${levels.map((l) => l.name).join(', ')}`);
