// Run after npm run build. Pass .output/public/sw.js for the node-server preset.
import { readFileSync } from 'node:fs'
import assert from 'node:assert/strict'

const worker = readFileSync(process.argv[2] || 'dist/sw.js', 'utf8')
const fallback = worker.match(/createHandlerBoundToURL\(["']([^"']+)["']\)/)?.[1]
assert.equal(fallback, '/', 'Expected the PWA to launch at the root')
const entries = worker.match(/precacheAndRoute\(\[([\s\S]*?)\]/)?.[1] || ''
const roots = [...entries.matchAll(/\burl:\s*["']\/["'],\s*revision:\s*["']([^"']+)["']/g)]
assert.equal(roots.length, 1, 'The generated worker needs exactly one versioned root fallback')
console.log('PWA launch fallback is precached')
