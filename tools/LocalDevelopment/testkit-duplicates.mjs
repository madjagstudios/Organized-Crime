// OC-157: lexical C# duplicate guard. This deliberately does not claim semantic equivalence.
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { createHash } from 'node:crypto';

// Keep literal contents; discard only trivia. Braces inside comments/strings cannot create types.
export function tokens(source) {
  const pattern = /\/\/[^\r\n]*|\/\*[\s\S]*?\*\/|(?:\$+)?"{3,}[\s\S]*?"{3,}|\$?@"(?:""|[^"])*"|@\$"(?:""|[^"])*"|\$?"(?:\\.|[^"\\])*"|'(?:\\.|[^'\\])*'|[A-Za-z_@][\w@]*|\d+(?:\.\d+)?|[^\s]/g;
  return [...source.matchAll(pattern)].filter(m => !m[0].startsWith('//') && !m[0].startsWith('/*'))
    .map(m => ({ text: m[0], offset: m.index }));
}

export function declarations(source, file) {
  const ts = tokens(source), result = [];
  const typeBodies = new Set(), scopes = [];
  const prefixes = new Set(['{', '}', ';', ']', 'public', 'private', 'protected', 'internal', 'sealed', 'abstract', 'static', 'partial', 'readonly', 'ref', 'new', 'unsafe', 'file']);
  for (let i = 0; i < ts.length; i++) {
    if (ts[i].text === '{') {
      // Block namespaces are declaration scopes; method/lambda/initializer bodies are not.
      let j = i - 1;
      while (j >= 0 && /^[A-Za-z_@][\w@]*$|^\.$/.test(ts[j].text) && ts[j].text !== 'namespace') j--;
      scopes.push(typeBodies.has(i) || ts[j]?.text === 'namespace');
    }
    if (ts[i].text === '}') scopes.pop();
    if (scopes.length && !scopes.at(-1)) continue;
    if (!['class', 'struct', 'record'].includes(ts[i].text)) continue;
    // record class/record struct is one declaration; constraints are not declarations.
    if (ts[i - 1]?.text === 'record' || ts[i - 1]?.text === ':') continue;
    if (i > 0 && !prefixes.has(ts[i - 1].text)) continue;
    let nameIndex = i + 1;
    if (['class', 'struct'].includes(ts[nameIndex]?.text)) nameIndex++;
    const name = ts[nameIndex]?.text;
    if (!/^[A-Za-z_]\w*$/.test(name ?? '')) continue;
    if (!['{', ';', '(', '<', ':'].includes(ts[nameIndex + 1]?.text)) continue;
    let open = nameIndex + 1;
    while (open < ts.length && !['{', ';'].includes(ts[open].text)) open++;
    if (!ts[open]) continue;
    if (ts[open].text === '{') typeBodies.add(open);
    let end = open + 1, depth = ts[open].text === '{' ? 1 : 0;
    while (end < ts.length && depth) {
      if (ts[end].text === '{') depth++;
      if (ts[end].text === '}') depth--;
      end++;
    }
    if (depth) throw new Error(`Unbalanced declaration in ${file}: ${name}`);
    // Normalize only declaration access/sealed and self name, plus equivalent Path qualification.
    // Members, defaults, literals, parameter names and base interfaces remain significant.
    let shape = ts.slice(i, end).map(t => t.text === name ? '$SELF' : t.text);
    shape = shape.join('\x1f').replaceAll('System\x1f.\x1fIO\x1f.\x1fPath', 'Path');
    result.push({ file, name, start: ts[i].offset, end: ts[end - 1].offset + ts[end - 1].text.length,
      line: source.slice(0, ts[i].offset).split('\n').length, shape });
  }
  for (const item of result) item.nested = result.some(parent => parent.start < item.start && parent.end > item.end);
  return result;
}

// Exceptions pin the complete group and its shape. A new copy or changed declaration
// cannot silently inherit an exception. Reasons and per-file bindings live in OC-157-steps.md.
export const nestedExceptions = JSON.parse(fs.readFileSync(new URL('./testkit-duplicate-exceptions.json', import.meta.url), 'utf8'));
const digest = shape => createHash('sha256').update(shape).digest('hex');
function identity(type) {
  const file = type.file.replaceAll('\\', '/');
  const marker = 'OrganizedCrime.Tests/';
  const at = file.lastIndexOf(marker);
  return (at < 0 ? file : file.slice(at + marker.length)) + ':' + type.name;
}
export function findDuplicates(files, exceptions = nestedExceptions) {
  const types = files.flatMap(({ file, source }) => declarations(source, file));
  const shared = types.filter(t => t.file.replaceAll('\\', '/').includes('/TestKit/') && !t.nested);
  const nested = types.filter(t => !t.file.replaceAll('\\', '/').includes('/TestKit/') && t.nested);
  const violations = [];
  for (const candidate of nested) for (const kit of shared) {
    const sameName = candidate.name === kit.name;
    const sameShape = candidate.shape === kit.shape;
    if (sameName || sameShape) violations.push({ candidate, kit, reason: sameName ? 'name' : 'shape' });
  }
  const groups = new Map();
  for (const type of nested) {
    if (!groups.has(type.shape)) groups.set(type.shape, []);
    groups.get(type.shape).push(type);
  }
  let excepted = 0;
  for (const [shape, group] of groups) {
    if (group.length < 2) continue;
    const members = group.map(identity).sort();
    if (exceptions.some(e => e.reason && e.sha256 === digest(shape) && JSON.stringify([...e.members].sort()) === JSON.stringify(members))) {
      excepted++;
      continue;
    }
    for (const candidate of group.slice(1)) violations.push({ candidate, kit: group[0], reason: 'nested-shape' });
  }
  return { shared: shared.length, nested: nested.length, excepted, violations };
}

function sources(directory) {
  return fs.readdirSync(directory, { withFileTypes: true }).flatMap(entry => {
    if (['bin', 'obj', '.git'].includes(entry.name)) return [];
    const file = path.join(directory, entry.name);
    if (entry.isDirectory()) return sources(file);
    return entry.name.endsWith('.cs') ? [{ file, source: fs.readFileSync(file, 'utf8') }] : [];
  });
}

export function check(directory) {
  const report = findDuplicates(sources(directory));
  for (const { candidate, kit, reason } of report.violations)
    console.error(`${candidate.file}:${candidate.line} ${candidate.name} duplicates ${reason === 'nested-shape' ? 'nested' : 'TestKit'} ${kit.name} by ${reason} (${kit.file}:${kit.line})`);
  console.log(`TestKit duplicate check: ${report.shared} shared types, ${report.nested} nested types, ${report.violations.length} violations, ${report.excepted} documented nested groups.`);
  return report.violations.length ? 1 : 0;
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url))
  process.exitCode = check(process.argv[2] ?? 'tests/OrganizedCrime.Tests');
