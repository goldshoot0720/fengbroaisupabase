import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { execFileSync } from 'node:child_process';

const readme = readFileSync(new URL('../README.md', import.meta.url), 'utf8');
const root = readFileSync(new URL('../../../README.md', import.meta.url), 'utf8');
const url = 'https://raw.githubusercontent.com/goldshoot0720/fengbroaisupabase/main/apps/cli/fengbro-ai-cli.tgz';

test('兩份 README 提供相同的四平台安裝與驗證指令', () => {
  for (const shell of ['cmd', 'powershell', 'zsh', 'bash']) {
    const suffix = shell === 'powershell' ? '.ps1' : '';
    const commands = [
      '```' + shell,
      `npm${suffix} install -g ${url}`,
      `fengbro3${suffix} --version`,
      `fengbro3${suffix} --help`,
      '```',
    ].join('\n');
    for (const doc of [root, readme]) {
      assert.ok(doc.replaceAll('\r\n', '\n').includes(commands), shell);
    }
  }
});

test('安裝包包含最新 CLI 說明', () => {
  const packed = execFileSync('tar', ['-xOf', 'fengbro-ai-cli.tgz', 'package/README.md'], {
    cwd: new URL('../', import.meta.url), encoding: 'utf8',
  });
  assert.equal(packed.replaceAll('\r\n', '\n'), readme.replaceAll('\r\n', '\n'));
});
