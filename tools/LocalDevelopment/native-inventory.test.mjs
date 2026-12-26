import test from 'node:test';
import assert from 'node:assert/strict';
import { mkdtempSync, mkdirSync, writeFileSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve, sep } from 'node:path';
import { fileURLToPath } from 'node:url';
import { spawnSync } from 'node:child_process';
import { findNativeSignals, inventory } from './native-inventory.mjs';

const script = fileURLToPath(new URL('./native-inventory.mjs', import.meta.url));

function fixture(run) {
  const tempParent = resolve(tmpdir());
  const root = mkdtempSync(join(tempParent, 'oc156-native-inventory-'));
  const write = (path, content) => {
    const full = join(root, path);
    mkdirSync(dirname(full), { recursive: true });
    writeFileSync(full, content);
  };
  try { run({ root, write }); }
  finally {
    const target = resolve(root);
    assert.ok(target.startsWith(tempParent + sep));
    assert.ok(target.slice(tempParent.length + 1).startsWith('oc156-native-inventory-'));
    rmSync(target, { recursive: true });
  }
}

test('OC-156 discovers all named native idioms, aliases and engine name strings', () => {
  for (const code of [
    'using Native = Il2CppScheduleOne.PlayerScripts.Player;',
    'using S1API.Entities;',
    'using UnityEngine;',
    'AccessTools.Method(type, "Run");',
    'type.GetMethod("Run");', 'type.GetMethods();',
    'type.GetProperty("Value");', 'type.GetProperties();',
    'type.GetField("Value");', 'type.GetFields();',
    'TypeByName("SomeType");', '[HarmonyPatch(typeof(Foo), "Run")]',
    'nameof(Il2CppScheduleOne.PlayerScripts.Player)',
    'var name = "UnityEngine.Renderer";',
    'var name = "Il2CppScheduleOne.Doors.StaticDoor";',
    'var member = typeof(Foo).GetConstructor(Type.EmptyTypes);',
  ]) assert.notEqual(findNativeSignals(code).length, 0, code);
});

test('OC-156 comments do not turn pure consumers into native consumers or hide real code', () => {
  assert.deepEqual(findNativeSignals('// Il2Cpp fake\n/* S1API fake */\nclass Pure {}'), []);
  assert.deepEqual(findNativeSignals('var url = "http://example"; // UnityEngine fake'), []);
  assert.notEqual(findNativeSignals('var url = "http://example"; UnityEngine.Object.Destroy(x);').length, 0);
});

test('OC-156 planted unmapped consumer outside repo fails the command', () => fixture(({ root, write }) => {
  write('tools/OrganizedCrime/Runtime/AnonymousHost.cs', 'using Il2CppScheduleOne.PlayerScripts; class AnonymousHost {}');
  write('tests/OrganizedCrime.Tests/Fixtures/native-inventory.md', '| Consumer | Declaration | Member | Disposition |\n|---|---|---|---|\n');
  const result = spawnSync(process.execPath, [script, '--root', root], { encoding: 'utf8' });
  assert.equal(result.status, 1);
  assert.match(result.stderr, /unmapped.*AnonymousHost/);
}));

test('OC-156 a mapping must name an existing declaration member', () => fixture(({ root, write }) => {
  write('tools/OrganizedCrime/Runtime/Host.cs', 'using S1API.Entities; class Host {}');
  write('tests/OrganizedCrime.Tests/Fixtures/native-inventory.md',
    '| Consumer | Declaration | Member | Disposition |\n|---|---|---|---|\n' +
    '| tools/OrganizedCrime/Runtime/Host.cs | tools/OrganizedCrime/Runtime/Declarations.cs | Contracts | declared |\n');
  assert.match(inventory(root).errors.join('\n'), /declaration file missing/);
  write('tools/OrganizedCrime/Runtime/Declarations.cs', 'class Declarations {}');
  assert.match(inventory(root).errors.join('\n'), /declaration member missing/);
  write('tools/OrganizedCrime/Runtime/Declarations.cs',
    'class Declarations { public static IReadOnlyList<NativeContract> Contracts => new NativeContract[0]; }');
  assert.deepEqual(inventory(root).errors, []);
}));

test('OC-156 pending entries and duplicate mappings fail acceptance', () => fixture(({ root, write }) => {
  write('tools/OrganizedCrime/Runtime/Host.cs', 'AccessTools.Method(t, "Run");');
  const row = '| tools/OrganizedCrime/Runtime/Host.cs | - | - | pending |\n';
  write('tests/OrganizedCrime.Tests/Fixtures/native-inventory.md', row + row);
  const errors = inventory(root).errors.join('\n');
  assert.match(errors, /duplicate mapping/);
  assert.match(errors, /pending/);
}));

test('OC-156 reviewed non-native matches need a reason, not a folder exclusion', () => fixture(({ root, write }) => {
  write('tools/OrganizedCrime/Runtime/PlainReflection.cs', 'type.GetProperty("OwnSetting");');
  write('tests/OrganizedCrime.Tests/Fixtures/native-inventory.md',
    '| tools/OrganizedCrime/Runtime/PlainReflection.cs | - | - | review: only reflects the mod-owned preference object |\n');
  assert.deepEqual(inventory(root).errors, []);
  write('tools/OrganizedCrime/Runtime/Native/NewHost.cs', 'using S1API.Entities;');
  assert.match(inventory(root).errors.join('\n'), /unmapped.*NewHost/);
}));

test('OC-156 exclusions must be explicit reasoned rows without declaration placeholders', () => fixture(({ root, write }) => {
  write('tools/OrganizedCrime/Runtime/Plain.cs', 'type.GetProperty("OwnSetting");');
  const row = reason => '| tools/OrganizedCrime/Runtime/Plain.cs | - | - | ' + reason + ' |\n';
  write('tests/OrganizedCrime.Tests/Fixtures/native-inventory.md', row('review: '));
  assert.match(inventory(root).errors.join('\n'), /pending or invalid/);
  write('tests/OrganizedCrime.Tests/Fixtures/native-inventory.md', row('review: reflects only an OC-owned managed preference'));
  assert.deepEqual(inventory(root).errors, []);
  write('tests/OrganizedCrime.Tests/Fixtures/native-inventory.md', row('review: reflects only an OC-owned managed preference').replace('| - | - |', '| Fake.cs | Contracts |'));
  assert.match(inventory(root).errors.join('\n'), /exclusion must/);
}));
