// Compares the .cs files the 2008 IceBreaker.csproj compiled with the .cs files now in
// port/Game, so the port compiles exactly what the original did.
// Run from the icebreaker folder:  node tools/compare-compile-list.js
const fs = require('fs');
const path = require('path');

const csproj = fs.readFileSync('original/Capstone/IceBreaker/IceBreaker.csproj', 'utf8');
const orig = new Set([...csproj.matchAll(/Compile Include="([^"]+\.cs)"/g)].map((m) => m[1].split('\\').join('/')));

const now = [];
(function walk(dir) {
  for (const f of fs.readdirSync(dir)) {
    const p = path.join(dir, f);
    if (fs.statSync(p).isDirectory()) { if (!['bin', 'obj', 'Content'].includes(f)) walk(p); }
    else if (f.endsWith('.cs')) now.push(path.relative('port/Game', p).split(path.sep).join('/'));
  }
})('port/Game');

console.log('2008 compiled:', orig.size, ' now in folder:', now.length);
console.log('In the folder but NOT compiled in 2008:', now.filter((f) => !orig.has(f)).join(', ') || '(none)');
console.log('Compiled in 2008 but missing now:', [...orig].filter((f) => !now.includes(f)).join(', ') || '(none)');
