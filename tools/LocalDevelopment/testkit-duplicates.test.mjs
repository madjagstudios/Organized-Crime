import assert from 'node:assert/strict';
import { createHash } from 'node:crypto';
import test from 'node:test';
import fs from 'node:fs';
import { fileURLToPath } from 'node:url';
import os from 'node:os';
import path from 'node:path';
import { spawnSync } from 'node:child_process';
import { declarations, findDuplicates } from './testkit-duplicates.mjs';

const kit = { file: 'tests/TestKit/FakeClock.cs', source: 'internal sealed class FakeClock : IClock { public int Read() => 11; }' };
function check(source) { return findDuplicates([kit, { file: 'tests/Example.cs', source }]); }

test('rejects a nested name collision even with a different body', () => {
  const result = check('class Example { private class FakeClock { } }');
  assert.equal(result.violations.length, 1); assert.equal(result.violations[0].reason, 'name');
  assert.equal(check('class Example { private record FakeClock(int Day); }').violations.length, 1);
});
test('rejects renamed/reformatted copies and ignores comment trivia', () => {
  const result = check('class Example\n{ private sealed class LocalClock : IClock\n{ /* drift */ public int Read ( ) => 11 ; } }');
  assert.equal(result.violations.length, 1); assert.equal(result.violations[0].reason, 'shape');
});
test('finds deeper nesting without relying on indentation', () => {
  assert.equal(check('class Example { class Inner { class Renamed : IClock { public int Read()=>11; } } }').violations.length, 1);
});
test('allows distinct behavior and top-level types outside TestKit', () => {
  assert.equal(check('class Example { class Other : IClock { public int Read()=>12; } }').violations.length, 0);
  assert.equal(check('class FakeClock : IClock { public int Read()=>11; }').violations.length, 0);
});
test('literal/comment contents cannot fabricate declarations and literal whitespace remains significant', () => {
  const source = 'class Example { string s = "class FakeClock { }"; /* class FakeClock {} */ }';
  assert.equal(check(source).violations.length, 0);
  const files = [
    { file: 'tests/TestKit/One.cs', source: 'class One { string Read()=>"a b"; }' },
    { file: 'tests/Example.cs', source: 'class Example { class Two { string Read()=>"ab"; } }' }
  ];
  assert.equal(findDuplicates(files).violations.length, 0);
  assert.equal(declarations('class Outer { string s = @"{""}"; record Data { } }', 'test.cs').length, 2);
});
test('normalizes equivalent System.IO.Path qualification and self constructors', () => {
  const files = [
    { file: 'tests/TestKit/One.cs', source: 'class One { public One() { Path.GetTempPath(); } }' },
    { file: 'tests/Example.cs', source: 'class Example { class Two { public Two() { System.IO.Path.GetTempPath(); } } }' }
  ];
  assert.equal(findDuplicates(files).violations.length, 1);
});
test('CLI fails on an injected duplicate and succeeds after its removal', t => {
  const directory = fs.mkdtempSync(path.join(os.tmpdir(), 'oc157-guard-'));
  t.after(() => {
    assert.ok(path.resolve(directory).startsWith(path.resolve(os.tmpdir()) + path.sep));
    fs.rmSync(directory, { recursive: true, force: true });
  });
  fs.mkdirSync(path.join(directory, 'TestKit'));
  fs.writeFileSync(path.join(directory, 'TestKit', 'FakeClock.cs'), kit.source);
  const fixture = path.join(directory, 'Example.cs');
  fs.writeFileSync(fixture, 'class Example { class Copied : IClock { public int Read()=>11; } }');
  const cli = new URL('./testkit-duplicates.mjs', import.meta.url);
  const run = () => spawnSync(process.execPath, [fileURLToPath(cli), directory], { encoding: 'utf8' });
  const rejected = run(); assert.equal(rejected.status, 1); assert.match(rejected.stderr, /duplicates TestKit FakeClock by shape/);
  fs.writeFileSync(fixture, 'class Example { class ScenarioClock : IClock { public int Read()=>42; } }');
  assert.equal(run().status, 0);
});

test('OC-157 rejects nested copies without a TestKit counterpart, including positional records', () => {
  for (const body of ['class Subscription { public void Dispose() {} }', 'record Snapshot(int Cash);', 'record struct Snapshot(int Cash);']) {
    const result = findDuplicates([
      { file: 'tests/A.cs', source: 'class A { ' + body + ' }' },
      { file: 'tests/B.cs', source: 'class B { ' + body + ' }' }
    ]);
    assert.equal(result.violations.length, 1);
    assert.equal(result.violations[0].reason, 'nested-shape');
  }
});
test('OC-157 contextual record identifiers and with expressions are not declarations', () => {
  const source = 'class Example { void Update() { record = record with { Value = 1 }; record = record with { Value = 1 }; var copy = record with { Value = 2 }; record.ToString(); } record Data(int Value); record class Other; record struct Value(int Count); }';
  assert.deepEqual(declarations(source, 'test.cs').map(t => t.name), ['Example', 'Data', 'Other', 'Value']);
});

test('OC-157 exact exceptions do not allow extra copies or changed shapes', () => {
  const files = ['A', 'B'].map(n => ({ file: 'tests/OrganizedCrime.Tests/' + n + '.cs', source: 'class ' + n + ' { record Harness(int Count); }' }));
  const shape = declarations(files[0].source, files[0].file)[1].shape;
  const exception = { members: ['A.cs:Harness', 'B.cs:Harness'], sha256: createHash('sha256').update(shape).digest('hex'), reason: 'Different enclosing fixture bindings.' };
  assert.equal(findDuplicates(files, [exception]).excepted, 1);
  assert.equal(findDuplicates(files, [exception]).violations.length, 0);
  const extra = { file: 'tests/OrganizedCrime.Tests/C.cs', source: 'class C { record Harness(int Count); }' };
  assert.equal(findDuplicates([...files, extra], [exception]).violations.length, 2);
  const changed = files.map(f => ({ ...f, source: f.source.replace('int Count', 'long Count') }));
  assert.equal(findDuplicates(changed, [exception]).violations.length, 1);
  assert.equal(findDuplicates(files, [{ ...exception, reason: '' }]).violations.length, 1);
});
test('OC-157 parses records in declaration scopes while ignoring method identifiers and constraints', () => {
  const source = 'namespace Tests { public partial class Outer<T> where T : class { public void Run() { record value; record = record with { Value = 1 }; } private readonly record struct Data(int Value); [Marker] private record Other; class Inner {} } }';
  assert.deepEqual(declarations(source, 'test.cs').map(t => [t.name, t.nested]), [['Outer', false], ['Data', true], ['Other', true], ['Inner', true]]);
});
test('OC-157 CLI rejects two nested copies with no shared type', t => {
  const directory = fs.mkdtempSync(path.join(os.tmpdir(), 'oc157-guard-'));
  t.after(() => {
    assert.ok(path.resolve(directory).startsWith(path.resolve(os.tmpdir()) + path.sep));
    fs.rmSync(directory, { recursive: true, force: true });
  });
  fs.writeFileSync(path.join(directory, 'A.cs'), 'class A { record Snapshot(int Cash); }');
  const second = path.join(directory, 'B.cs');
  fs.writeFileSync(second, 'class B { record Snapshot(int Cash); }');
  const cli = new URL('./testkit-duplicates.mjs', import.meta.url);
  const run = () => spawnSync(process.execPath, [fileURLToPath(cli), directory], { encoding: 'utf8' });
  const rejected = run();
  assert.equal(rejected.status, 1);
  assert.match(rejected.stderr, /duplicates nested Snapshot by nested-shape/);
  fs.writeFileSync(second, 'class B { void Run() { record = record with { Cash = 1 }; record = record with { Cash = 1 }; } }');
  assert.equal(run().status, 0);
});
