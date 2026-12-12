<template>
  <div class="home-page">
    <div class="home-identity">
      <HomeLandscape class="home-landscape" />
      <div class="home-copy">
        <h2>{{ greeting }}，鋒兄</h2>
        <time v-if="workDate" :datetime="workDate"><NavIcon name="daily" />{{ workDateLabel }}</time>
        <button class="overview" type="button" @click="emit('navigate', 'dashboard')">
          查看儀表板 <NavIcon name="chevron-right" />
        </button>
      </div>
    </div>

    <div class="home-workspace">
      <section class="expiry-panel" aria-labelledby="expiry-heading">
        <h2 id="expiry-heading"><NavIcon name="bell" />到期提醒</h2>
        <div v-for="row in priorities" :key="row.page" class="expiry-row">
          <span class="symbol" :class="row.page"><NavIcon :name="row.page" /></span>
          <div class="expiry-copy">
            <h3>{{ row.title }} <small>{{ row.period }}</small></h3>
            <p v-if="row.page === 'food' && expiredSummary" class="expired-summary">{{ expiredSummary }}</p>
            <p v-if="row.summary" aria-live="polite" :class="{ 'needs-attention': row.hasItems }">{{ row.summary }}</p>
          </div>
          <button v-if="row.retry" type="button" class="row-action" :aria-label="`重新讀取${row.title}`" @click="row.retry({ force: true })">重試</button>
          <button v-else type="button" class="row-action" @click="emit('navigate', row.page)">
            管理{{ row.title }}<NavIcon name="chevron-right" />
          </button>
        </div>
        <div v-if="missingSources.length" class="source-link">
          <NavIcon name="database" />
          <span>{{ missingSources.join('、') }}尚未連接資料來源</span>
          <button type="button" @click="emit('navigate', 'settings')">前往設定</button>
        </div>
      </section>

      <nav class="shortcut-panel" aria-labelledby="shortcut-heading">
        <h2 id="shortcut-heading"><NavIcon name="grid" />常用入口</h2>
        <div class="shortcuts">
          <button v-for="item in shortcuts" :key="item.page" type="button" @click="emit('navigate', item.page)">
            <span class="symbol" :class="item.page"><NavIcon :name="item.page === 'note' ? 'content' : item.page" /></span>
            {{ item.label }}
          </button>
        </div>
      </nav>
    </div>

    <section
      v-if="sleepWarning"
      class="sleep-warning"
      :class="`sleep-warning--${sleepWarning.level}`"
      role="alert"
      aria-live="polite"
    >
      <NavIcon name="moon" /><strong>{{ sleepWarning.title }}</strong>
      <span>{{ sleepWarning.message }}</span>
    </section>

    <section v-if="tubeAlert" class="tube-home-alert" role="alert" aria-live="polite">
      <div class="tube-home-alert__copy">
        <span class="tube-home-alert__label">鋒兄tube</span>
        <strong>3 天內有 {{ tubeAlert.count }} 部新影片</strong>
        <p>{{ tubeAlert.summary }}</p>
      </div>
      <div class="tube-home-alert__actions">
        <button class="hero-btn hero-btn-primary" type="button" @click="emit('navigate', 'tools:tube')">查看鋒兄tube</button>
        <button class="hero-btn hero-btn-secondary" type="button" @click="dismissTubeAlert">稍後提醒</button>
      </div>
    </section>

    <section v-if="tubeStaleAlert" class="tube-home-alert" role="alert" aria-live="polite">
      <div class="tube-home-alert__copy">
        <span class="tube-home-alert__label">鋒兄tube</span>
        <strong>{{ tubeStaleAlert.count }} 個頻道超過 3 個月沒更新</strong>
        <p>{{ tubeStaleAlert.summary }}</p>
      </div>
      <div class="tube-home-alert__actions">
        <button class="hero-btn hero-btn-primary" type="button" @click="emit('navigate', 'tools:tube')">查看鋒兄tube</button>
        <button class="hero-btn hero-btn-secondary" type="button" @click="dismissTubeStaleAlert">今天略過</button>
      </div>
    </section>

    <section v-if="financeAlert" class="tube-home-alert finance-home-alert" role="alert" aria-live="polite">
      <div class="tube-home-alert__copy">
        <span class="tube-home-alert__label">鋒兄金融</span>
        <strong>金融指標創新高</strong>
        <p>{{ financeAlert.summary }}</p>
      </div>
      <div class="tube-home-alert__actions">
        <button class="hero-btn hero-btn-primary" type="button" @click="emit('navigate', 'tools:finance')">查看鋒兄金融</button>
        <button class="hero-btn hero-btn-secondary" type="button" @click="dismissFinanceAlert">今天略過</button>
      </div>
    </section>

    <footer class="home-footer">
      <span>鋒兄 © 2026 至 2027 FengBroAI Supabase</span>
      <span>上次更新 <strong>{{ lastUpdateDateLabel }}</strong></span>
      <span>程式碼總行數 <strong>{{ linesOfCodeLabel }}</strong> 行</span>
    </footer>
  </div>
</template>

<script setup>
import { computed, onMounted, onUnmounted, ref } from 'vue'
import {
  FENG_TUBE_CHANNELS,
  FENG_TUBE_CHANNELS_STORAGE_KEY
} from '../../utils/fengTubeChannels'

import HomeLandscape from '../ui/HomeLandscape.vue'
import NavIcon from '../ui/NavIcon.vue'
import { useDashboard } from '../../composables/useDashboard'
import { todayKey } from '../../utils/notificationHelpers'
import { FINANCE_INSTRUMENTS_STORAGE_KEY } from '../../utils/fengbroFinanceCustom'

const emit = defineEmits(['navigate'])
const runtimeConfig = useRuntimeConfig()

const { loadFoods, loadSubscriptions, subscriptionAlerts, subscriptionReadState, foodAlerts, foodReadState, formatDaysRemaining } = useDashboard()

const shortcuts = [
  { page: 'trial-purchase', label: '試用／首購' },
  { page: 'shopping', label: '購物清單' },
  { page: 'note', label: '筆記' },
  { page: 'common', label: '常用帳號' },
  { page: 'reinstall', label: '重灌軟體' },
  { page: 'gallery', label: '圖片庫' },
  { page: 'video', label: '影片' },
  { page: 'music', label: '音樂' },
]

function priorityRow(page, title, period, items, state, reload) {
  let summary
  const readable = ['ready', 'cached', 'offline'].includes(state)
  if (readable) {
    const first = items[0]
    summary = first
      ? `${items.length} 項，${first.name || '未命名'}${formatDaysRemaining(first.daysRemaining)}到期`
      : '這段期間沒有到期項目'
    if (state === 'cached') summary += '（快取，更新中）'
    if (state === 'offline') summary += '（上次資料，更新失敗）'
  } else if (state === 'unconfigured') {
    summary = ''
  } else {
    summary = state === 'error' ? '讀取失敗' : '讀取中…'
  }
  return { page, title, period, state, summary, retry: ['offline', 'error'].includes(state) ? reload : null, hasItems: readable && items.length > 0 }
}

const priorities = computed(() => [
  priorityRow('subscription', '訂閱', '3 天內', subscriptionAlerts.value.critical, subscriptionReadState.value, loadSubscriptions),
  priorityRow('food', '食品', '7 天內', foodAlerts.value.critical, foodReadState.value, loadFoods),
])

const missingSources = computed(() => priorities.value
  .filter(row => row.state === 'unconfigured')
  .map(row => row.title))

const expiredSummary = computed(() => {
  const items = foodAlerts.value.expired
  if (!['ready', 'cached', 'offline'].includes(foodReadState.value) || !items.length) return ''
  return `${items.length} 項已過期，${items[0].name || '未命名食品'}過期 ${Math.abs(items[0].daysRemaining)} 天`
})
const workDate = ref('')
const workDateLabel = computed(() => workDate.value && new Intl.DateTimeFormat('zh-TW', {
  year: 'numeric', month: 'long', day: 'numeric', weekday: 'long'
}).format(new Date(workDate.value + 'T12:00:00')))

const lastUpdateDateLabel = computed(() => {
  const raw = runtimeConfig.public?.lastUpdateDate
  if (typeof raw !== 'string' || !raw) return '—'
  // Prefer ISO date (YYYY-MM-DD) from build; show as-is for zh-TW readability.
  return raw.slice(0, 10)
})

const linesOfCodeLabel = computed(() => {
  const n = Number(runtimeConfig.public?.linesOfCode)
  if (!Number.isFinite(n) || n <= 0) return '—'
  return n.toLocaleString('zh-TW')
})

const currentHour = ref(null)
const greeting = computed(() => {
  const hour = currentHour.value
  if (hour === null) return '你好'
  if (hour < 5 || hour >= 18) return '晚上好'
  return hour < 12 ? '早安' : '午安'
})
const tubeAlertVideos = ref([])
const tubeAlertDismissed = ref(false)
const tubeStaleChannels = ref([])
const tubeStaleDismissed = ref(false)
const financeHighItems = ref([])
const financeAlertDismissed = ref(false)
let sleepWarningTimer = null

const TUBE_ALERT_DISMISS_KEY = 'feng-tube-alert-dismissed-date'
const TUBE_STALE_ALERT_DISMISS_KEY = 'feng-tube-stale-alert-dismissed-date'
const FINANCE_ALERT_DISMISS_KEY = 'feng-finance-alert-dismissed-date'

const updateCurrentHour = () => {
  const now = new Date()
  currentHour.value = now.getHours()
  workDate.value = todayKey(now)
}

const sleepWarning = computed(() => {
  if (currentHour.value === null) return null

  if (currentHour.value >= 0 && currentHour.value <= 2) {
    return {
      level: 'yellow',
      title: '睡眠提醒',
      message: '夜深了，記得早點休息。'
    }
  }

  if (currentHour.value >= 3 && currentHour.value <= 6) {
    return {
      level: 'red',
      title: '睡眠提醒',
      message: '已經是凌晨了，請先休息。'
    }
  }

  return null
})

const tubeAlert = computed(() => {
  if (tubeAlertDismissed.value || tubeAlertVideos.value.length === 0) return null
  const channelNames = [...new Set(tubeAlertVideos.value.map(video => video.channelLabel).filter(Boolean))]
  const summary = channelNames.length > 0
    ? `新片來自 ${channelNames.slice(0, 4).join('、')}${channelNames.length > 4 ? ' 等頻道' : ''}。`
    : '指定頻道有新的 YouTube 影片。'

  return {
    count: tubeAlertVideos.value.length,
    summary
  }
})

const tubeStaleAlert = computed(() => {
  if (tubeStaleDismissed.value || tubeStaleChannels.value.length === 0) return null
  const names = tubeStaleChannels.value
    .slice(0, 4)
    .map(channel => `${channel.label}（${channel.daysSinceLatest} 天）`)
    .join('、')

  return {
    count: tubeStaleChannels.value.length,
    summary: `${names}${tubeStaleChannels.value.length > 4 ? ' 等頻道' : ''} 已停更，可到鋒兄tube 移除或保留。`
  }
})

const financeAlert = computed(() => {
  if (financeAlertDismissed.value || financeHighItems.value.length === 0) return null
  const labels = financeHighItems.value.map(item => `${item.name} ${item.price}`).join('、')
  return {
    count: financeHighItems.value.length,
    summary: `${labels} 已達創新高，請到鋒兄金融確認來源與數值。`
  }
})

/** 首頁提醒沿用工具頁存下的頻道清單（產品預設清單已清空）。 */
const readSavedList = (key) => {
  if (!import.meta.client) return []
  try {
    const saved = JSON.parse(localStorage.getItem(key) || '[]')
    return Array.isArray(saved) ? saved : []
  } catch {
    return []
  }
}

const loadTubeAlert = async () => {
  try {
    const savedChannels = readSavedList(FENG_TUBE_CHANNELS_STORAGE_KEY)
    if (!savedChannels.length && !FENG_TUBE_CHANNELS.length) return
    const response = await $fetch('/api/feng-tools/youtube', {
      query: savedChannels.length > 0 ? { channels: JSON.stringify(savedChannels) } : undefined
    })
    tubeAlertVideos.value = Array.isArray(response?.newVideos) ? response.newVideos : []
    tubeStaleChannels.value = Array.isArray(response?.staleChannels) ? response.staleChannels : []
  } catch (error) {
    console.warn('[HomePage] 鋒兄tube 通知載入失敗', error)
  }
}

const loadFinanceAlert = async () => {
  try {
    const instruments = readSavedList(FINANCE_INSTRUMENTS_STORAGE_KEY)
    if (!instruments.length) return
    const response = await $fetch('/api/feng-tools/finance', {
      method: 'POST',
      body: { instruments, skipHistory: true }
    })
    financeHighItems.value = (response?.quotes || []).filter(item => item.recordTag === 'new-high')
  } catch (error) {
    console.warn('[HomePage] 鋒兄金融通知載入失敗', error)
  }
}

const dismissTubeAlert = () => {
  tubeAlertDismissed.value = true
  if (import.meta.client) {
    localStorage.setItem(TUBE_ALERT_DISMISS_KEY, todayKey())
  }
}

const dismissTubeStaleAlert = () => {
  tubeStaleDismissed.value = true
  if (import.meta.client) {
    localStorage.setItem(TUBE_STALE_ALERT_DISMISS_KEY, todayKey())
  }
}

const dismissFinanceAlert = () => {
  financeAlertDismissed.value = true
  if (import.meta.client) {
    localStorage.setItem(FINANCE_ALERT_DISMISS_KEY, todayKey())
  }
}

onMounted(() => {
  updateCurrentHour()
  sleepWarningTimer = window.setInterval(updateCurrentHour, 60 * 1000)

  if (import.meta.client) {
    tubeAlertDismissed.value = localStorage.getItem(TUBE_ALERT_DISMISS_KEY) === todayKey()
    tubeStaleDismissed.value = localStorage.getItem(TUBE_STALE_ALERT_DISMISS_KEY) === todayKey()
    financeAlertDismissed.value = localStorage.getItem(FINANCE_ALERT_DISMISS_KEY) === todayKey()
  }
  if (!tubeAlertDismissed.value || !tubeStaleDismissed.value) loadTubeAlert()
  if (!financeAlertDismissed.value) loadFinanceAlert()
})

onUnmounted(() => {
  if (sleepWarningTimer) {
    window.clearInterval(sleepWarningTimer)
  }
})

</script>

<style scoped>
.home-page {
  width: 100%;
  margin-inline: auto;
  display: grid;
  gap: var(--sp-5);
  grid-template-columns: minmax(0, 1fr);
}
.home-identity {
  --sky: color-mix(in srgb, var(--primary-solid) 15%, var(--bg-surface));
  position: relative;
  overflow: hidden;
  padding: var(--sp-8) clamp(1.25rem, 4vi, 4rem);
  background: var(--sky);
  border-radius: var(--radius-xl);
}
.home-landscape {
  position: absolute;
  inset: 0 0 0 auto;
  width: min(78%, 49rem);
  height: 100%;
  mask-image: linear-gradient(to right, transparent, currentColor 36%);
}
.home-copy { position: relative; }
.home-page .home-copy h2 { font-size: clamp(1.75rem, 3vi, 2.5rem); line-height: 1.3; }
.home-copy time, .home-page button, .home-page h2, .source-link, .expiry-row {
  display: flex;
  align-items: center;
  gap: var(--sp-2);
}
.home-copy time { margin-block: var(--sp-2) var(--sp-5); color: var(--text-secondary); }
.home-page button {
  min-height: var(--control-h-lg);
  border: 0;
  background: transparent;
  color: var(--primary-text);
  border-radius: var(--radius-md);
  font: inherit;
  font-weight: 500;
  cursor: pointer;
  justify-content: center;
}
.home-page button:hover { background: var(--surface-hover); }
.home-page button:active { background: var(--surface-active); }
.home-page .overview {
  padding-inline: var(--sp-5) var(--sp-3);
  background: var(--primary-text);
  color: var(--bg-surface);
}
.home-page .overview:hover { background: var(--success-solid); color: var(--on-solid); }
.home-workspace {
  display: grid;
  grid-template-columns: minmax(0, 1fr) minmax(0, 1fr);
  gap: var(--sp-5);
}
.expiry-panel, .shortcut-panel {
  padding: var(--sp-6);
  border: var(--hairline);
  background: var(--bg-surface);
  border-radius: var(--radius-xl);
  display: flex;
  flex-direction: column;
}
.home-page h2 { font-size: var(--text-xl); }
.home-workspace h2 svg { color: var(--primary-text); width: 1.4rem; height: 1.4rem; }
.home-page h3 { font-size: var(--text-lg); }
.expiry-row { flex: 1; gap: var(--sp-4); padding-block: var(--sp-4); }
.expiry-row + .expiry-row { border-top: var(--hairline); }
.expiry-copy, .source-link span { flex: 1; min-width: 0; }
.expiry-row small, .expiry-row p, .home-footer, .source-link {
  font-size: var(--text-sm);
  color: var(--text-secondary);
}
.expiry-row small { margin-inline-start: var(--sp-1); font-weight: 400; }
.expiry-row p { margin-top: var(--sp-1); overflow-wrap: anywhere; }
.expiry-row .needs-attention { color: var(--warning-text); }
.home-page .row-action { font-size: var(--text-sm); gap: var(--sp-1); padding-inline: var(--sp-2); }
.row-action svg { width: 1rem; }
.source-link {
  background: var(--section-tint);
  border-radius: var(--radius-md);
  padding-inline: var(--sp-3);
}
.source-link button { text-decoration: underline; text-underline-offset: 0.2em; }
.shortcuts {
  display: grid;
  grid-template-columns: repeat(4, minmax(0, 1fr));
  gap: var(--sp-2);
  margin-top: var(--sp-4);
  flex: 1;
}
.shortcuts button {
  flex-direction: column;
  color: var(--text-primary);
  padding: var(--sp-2) 0;
  font-size: var(--text-sm);
}
.symbol {
  display: grid;
  place-items: center;
  width: 3rem;
  height: 3rem;
  border-radius: var(--radius-xl);
  background: var(--primary-light);
  color: var(--primary-text);
}
.symbol svg { width: 1.5rem; height: 1.5rem; }
.subscription, .common, .gallery { background: var(--info-light); color: var(--info-text); }
.trial-purchase, .note { background: var(--warning-light); color: var(--warning-text); }
.video, .music { background: var(--danger-light); color: var(--danger-text); }
.hero-btn { padding-inline: var(--sp-3); }
.home-page .hero-btn-secondary { background: var(--bg-surface); }
.expiry-row .expired-summary { color: var(--danger-text); font-weight: 600; }

.sleep-warning, .tube-home-alert {
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  gap: var(--sp-3);
  padding: var(--sp-3) var(--sp-4);
  border: var(--hairline);
  border-radius: var(--radius-md);
  background: var(--warning-light);
  color: var(--warning-text);
}
.sleep-warning--red, .finance-home-alert { background: var(--danger-light); color: var(--danger-text); }
.tube-home-alert { justify-content: space-between; }
.tube-home-alert__copy { flex: 1 1 18rem; min-width: 0; overflow-wrap: anywhere; }
.tube-home-alert__copy strong { display: block; font-size: var(--text-lg); }
.tube-home-alert__label { font-size: var(--text-sm); }
.tube-home-alert__actions, .home-footer { display: flex; flex-wrap: wrap; gap: var(--sp-2); }
.home-page .hero-btn-primary { background: var(--primary-solid); color: var(--on-primary); border-color: transparent; }
.home-page .hero-btn-primary:hover { background: var(--primary-solid-hover); }
.home-footer { border-top: var(--hairline); padding-block: var(--sp-3); gap: var(--sp-2) var(--sp-5); }
.home-footer strong { font-weight: 500; font-variant-numeric: tabular-nums; }

.home-footer span:first-child { margin-inline-end: auto; }
@media (max-width: 1024px) {
  .home-workspace { grid-template-columns: minmax(0, 1fr); }
  .expiry-panel, .shortcut-panel { padding: var(--sp-4); }
}
@media (min-width: 769px) and (max-width: 1024px) {
  .home-landscape { width: 100%; height: 86%; top: auto; mask-image: linear-gradient(to right, transparent 36%, currentColor 70%); }
}
@media (max-width: 680px) {
  .home-workspace, .home-page { gap: var(--sp-3); }
  .home-identity { padding: var(--sp-5) var(--sp-4); }
  .home-landscape { width: 100%; height: min(78%, 31vi); top: auto; mask-image: linear-gradient(to right, transparent 49%, currentColor 78%); }
  .home-copy time { font-size: var(--text-sm); }
  .expiry-row { gap: var(--sp-2); }
  .home-page .row-action { padding-inline: 0; }
  .symbol { width: 2.5rem; height: 2.5rem; border-radius: var(--radius-lg); }
  .shortcuts { gap: var(--sp-1); }
  .shortcuts button { font-size: var(--text-xs); }
  .home-footer span:first-child { width: 100%; }
}
@media (max-width: 370px) {
  .expiry-row .symbol, .source-link svg { display: none; }
  .shortcuts { row-gap: var(--sp-3); }
  .shortcuts button { font-size: var(--text-2xs); }
}
</style>
