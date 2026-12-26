// OC-158: exercise the standalone project, not the source-linked xUnit copy.
// Run from the worktree root: node tools/LocalDevelopment/oc-158-storyprep-smoke.mjs
import assert from 'node:assert/strict';
import { spawnSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';

const root = fileURLToPath(new URL('../../', import.meta.url));
const project = 'tools/OrganizedCrime.StoryPrep';
function dotnet(args) {
  const result = spawnSync('dotnet', args, { cwd: root, encoding: 'utf8' });
  process.stdout.write(result.stdout ?? '');
  process.stderr.write(result.stderr ?? '');
  assert.ifError(result.error);
  assert.equal(result.status, 0, `OC-158: dotnet ${args.join(' ')} must succeed`);
  return result.stdout;
}

dotnet(['build', project, '-c', 'Release']);
const listing = dotnet(['run', '--project', project, '-c', 'Release', '--no-build', '--', '--list']);
assert.match(listing, /Release 1 mission keys, in arc order:/);
assert.match(listing, /intro accepted only, no mission touched/);
assert.match(listing, /cannot be used with --through; completing it requires story recognition/);
console.log('OC-158 standalone StoryPrep build/list smoke test passed.');
