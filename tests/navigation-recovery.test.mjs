import assert from 'node:assert/strict'
import { readFileSync } from 'node:fs'
import test from 'node:test'
import { resolveAppPageId, useNavigation } from '../composables/useNavigation.js'

function launch(t, storage) {
  const calls = []
  const globals = {
    window: { innerWidth: 384 },
    localStorage: storage,
    useState: (_, init) => ({ value: init() }),
    useRoute: () => ({ path: '/', query: {}, hash: '' }),
    useRouter: () => ({
      push: location => calls.push(['push', location.query.page]),
      replace: location => calls.push(['replace', location.query.page])
    })
  }
  for (const [key, value] of Object.entries(globals)) {
    const old = Object.getOwnPropertyDescriptor(globalThis, key)
    Object.defineProperty(globalThis, key, { configurable: true, value })
    t.after(() => old ? Object.defineProperty(globalThis, key, old) : delete globalThis[key])
  }
  return { ...useNavigation(), calls }
}

test('failed preference read leaves home usable and reopening retries restoration', t => {
  let blocked = true
  const nav = launch(t, {
    getItem() {
      if (blocked) throw new Error('blocked')
      return 'food'
    },
    setItem() {}
  })
  nav.restoreLastPage()
  assert.equal(nav.currentPage.value, 'home')
  blocked = false
  nav.restoreLastPage()
  assert.deepEqual(nav.calls, [['replace', 'food']])
})

test('failed writes allow mobile menu selection and history replay without extra pushes', t => {
  const nav = launch(t, { setItem() { throw new Error('quota') } })
  nav.toggleSidebar()
  nav.setCurrentPage('food')
  assert.equal(nav.sidebarOpen.value, false)
  nav.toggleSidebar()
  nav.applyPage('home')
  assert.equal(nav.currentPage.value, 'home')
  assert.equal(nav.sidebarOpen.value, false)
  assert.deepEqual(nav.calls, [['push', 'food']])
})

test('error recovery explicitly selects home to bypass last-page restoration', () => {
  const template = readFileSync(new URL('../app/error.vue', import.meta.url), 'utf8')
  const link = new URL(template.match(/href="([^"]+)"/)[1], 'https://example.org')
  assert.equal(resolveAppPageId(link.searchParams.get('page')), 'home')
})
