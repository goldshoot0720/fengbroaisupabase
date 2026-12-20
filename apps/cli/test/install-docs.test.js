import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync, readdirSync } from 'node:fs';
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

test('下載包與工作區的版本、文件及所有 CLI 原始碼一致', () => {
  const cwd = new URL('../', import.meta.url);
  const tar = (...args) => execFileSync('tar', args, { cwd, encoding: 'utf8' });
  function files(dir) {
    return readdirSync(new URL(dir, cwd), { withFileTypes: true }).flatMap(entry => {
      if (entry.name.startsWith("._") || entry.name === ".DS_Store") return [];
      const path = dir + entry.name;
      return entry.isDirectory() ? files(path + '/') : [path];
    });
  }
  const expected = ['package.json', 'LICENSE', 'README.md', ...files('bin/'), ...files('src/')];
  const names = tar('-tzf', 'fengbro-ai-cli.tgz').trim().split(/\r?\n/);
  assert.deepEqual(names.sort(), expected.map(file => 'package/' + file).sort());
  for (const file of expected) {
    const packed = tar('-xOf', 'fengbro-ai-cli.tgz', 'package/' + file);
    const source = readFileSync(new URL(file, cwd), 'utf8');
    assert.equal(packed.replaceAll('\r\n', '\n'), source.replaceAll('\r\n', '\n'), file);
  }
});
