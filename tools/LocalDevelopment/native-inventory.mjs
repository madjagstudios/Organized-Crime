// Independent source inventory, not a scan of the declaration catalog.
// Usage: node tools/LocalDevelopment/native-inventory.mjs [--root <worktree>]
import { existsSync, readdirSync, readFileSync } from 'node:fs';
import { isAbsolute, join, relative, resolve, sep } from 'node:path';
import { fileURLToPath } from 'node:url';

const production = 'tools/OrganizedCrime';
const mapping = 'tests/OrganizedCrime.Tests/Fixtures/native-inventory.md';
const signals = [
  ['native type or namespace', /\b(?:Il2Cpp\w*|S1API|UnityEngine|FishNet)\b/],
  ['Harmony lookup or target', /\b(?:AccessTools|TypeByName|HarmonyPatch|HarmonyTargetMethod|HarmonyTargetMethods)\b/],
  ['reflection member lookup', /\b(?:GetMethods?|GetPropert(?:y|ies)|GetFields?|GetConstructors?|GetEvents?|GetMembers?)\s*\(/],
];

export function findNativeSignals(source) {
  // Preserve quoted strings (including engine type names and URLs) and remove
  // comments. This is deliberately broader than an AST reference inventory.
  const code = source.replace(
    /@"(?:""|[^"])*"|"(?:\\.|[^"\\])*"|'(?:\\.|[^'\\])*'|\/\/[^\r\n]*|\/\*[\s\S]*?\*\//g,
    token => token.startsWith('//') || token.startsWith('/*') ? ' '.repeat(token.length) : token);
  return signals.filter(([, pattern]) => pattern.test(code)).map(([name]) => name);
}

function sources(root, directory) {
  const files = [];
  for (const entry of readdirSync(join(root, directory), { withFileTypes: true })) {
    if (['bin', 'obj', '.git'].includes(entry.name)) continue;
    const path = directory + '/' + entry.name;
    if (entry.isDirectory()) files.push(...sources(root, path));
    else if (entry.isFile() && entry.name.endsWith('.cs')) files.push(path);
  }
  return files.sort();
}

function safePath(root, path) {
  if (isAbsolute(path)) return null;
  const full = resolve(root, path);
  const child = relative(root, full);
  return child !== '..' && !child.startsWith('..' + sep) && !isAbsolute(child) ? full : null;
}

function readMapping(root, errors) {
  const entries = new Map();
  if (!existsSync(join(root, mapping))) {
    errors.push('mapping file missing: ' + mapping);
    return entries;
  }
  for (const line of readFileSync(join(root, mapping), 'utf8').split(/\r?\n/)) {
    if (!line.trimStart().startsWith('|')) continue;
    const cells = line.split('|').slice(1, -1).map(c => c.trim().replace(/[\x60]/g, ''));
    if (!cells[0]?.startsWith(production + '/')) continue;
    if (cells.length !== 4) { errors.push('invalid mapping row: ' + cells[0]); continue; }
    const [consumer, declaration, member, disposition] = cells;
    if (entries.has(consumer)) errors.push('duplicate mapping: ' + consumer);
    entries.set(consumer, { declaration, member, disposition });
  }
  return entries;
}

export function inventory(root) {
  root = resolve(root);
  const errors = [];
  const entries = readMapping(root, errors);
  const consumers = [];
  if (!existsSync(join(root, production))) {
    errors.push('production directory missing: ' + production);
    return { consumers, errors };
  }
  for (const file of sources(root, production)) {
    const matches = findNativeSignals(readFileSync(join(root, file), 'utf8'));
    if (matches.length) consumers.push({ file, signals: matches });
  }
  for (const { file } of consumers) {
    if (!entries.has(file)) errors.push('unmapped consumer: ' + file);
  }
  for (const [file, entry] of entries) {
    const path = safePath(root, file);
    if (!path || !existsSync(path)) { errors.push('consumer file missing or outside root: ' + file); continue; }
    if (entry.disposition.startsWith('review: ') && entry.disposition.slice(8).trim().length >= 12) {
      if (entry.declaration !== '-' || entry.member !== '-')
        errors.push('exclusion must have a reason and no declaration: ' + file);
      continue;
    }
    if (entry.disposition !== 'declared') { errors.push('pending or invalid mapping: ' + file); continue; }
    const declaration = safePath(root, entry.declaration);
    if (!declaration || !existsSync(declaration)) { errors.push('declaration file missing: ' + file); continue; }
    const name = entry.member.split('.').at(-1)?.replace(/\(\)$/, '');
    if (!name || !/^[A-Za-z_]\w*$/.test(name)) { errors.push('invalid declaration member: ' + file); continue; }
    const source = readFileSync(declaration, 'utf8');
    const member = new RegExp('static\\s+IReadOnlyList<(?:Native\\.)?NativeContract>\\s+' + name + '\\s*(?:=>|\\{|\\()');
    if (!member.test(source)) errors.push('declaration member missing: ' + file + ' -> ' + entry.member);
  }
  return { consumers, errors };
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const args = process.argv.slice(2);
  if (args.length && (args.length !== 2 || args[0] !== '--root')) {
    console.error('usage: node native-inventory.mjs [--root <worktree>]');
    process.exitCode = 2;
  } else {
    try {
      const report = inventory(args[1] ?? process.cwd());
      console.log('native inventory: ' + report.consumers.length + ' source candidates, ' + report.errors.length + ' acceptance errors');
      for (const error of report.errors) console.error(error);
      process.exitCode = report.errors.length ? 1 : 0;
    } catch (error) {
      console.error('native inventory failed: ' + error.message);
      process.exitCode = 1;
    }
  }
}
