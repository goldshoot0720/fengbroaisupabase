<template>
  <section class="local-mp3" aria-label="本機影音轉 MP3">
    <label>
      <strong>選擇影音檔</strong>
      <input type="file" accept="audio/*,video/*,.mkv,.flac,.webm,.mov" :disabled="busy" @change="selectFile" />
    </label>
    <p>檔案會在此瀏覽器內轉換。</p>
    <div class="actions">
      <BaseButton :disabled="!file || busy" @click="convert">轉成 MP3</BaseButton>
      <BaseButton v-if="busy" variant="secondary" @click="job?.abort()">取消</BaseButton>
    </div>
    <p role="status">{{ status }}</p>
    <progress v-if="busy" aria-label="轉檔進度" max="100" :value="percent" />
    <template v-if="url">
      <audio controls :src="url" />
      <a :href="url" :download="filename">下載 {{ filename }}</a>
    </template>
  </section>
</template>

<script setup>
import { computed, onBeforeUnmount, ref } from 'vue'
import BaseButton from '../ui/BaseButton.vue'
import { convertLocalMp3 } from '../../utils/localMp3'

const emit = defineEmits(['busy'])
const file = ref(null)
const filename = computed(() => (file.value?.name.replace(/\.[^.]+$/, '') || 'audio') + '.mp3')
const busy = ref(false)
const status = ref('')
const percent = ref(undefined)
const url = ref('')
let job

function clearResult() {
  if (url.value) URL.revokeObjectURL(url.value)
  url.value = ''
}
function selectFile(event) {
  clearResult()
  file.value = event.target.files?.[0]
  status.value = ''
}
async function convert() {
  if (!file.value || busy.value) return
  clearResult()
  job = new AbortController()
  busy.value = true
  emit('busy', true)
  percent.value = undefined
  status.value = '正在載入轉檔工具…'
  try {
    const blob = await convertLocalMp3(file.value, job.signal, value => {
      percent.value = value
      status.value = '轉檔中 ' + value + '%'
    })
    job.signal.throwIfAborted()
    url.value = URL.createObjectURL(blob)
    const link = document.createElement('a')
    link.href = url.value
    link.download = filename.value
    link.click()
    status.value = '轉檔完成'
  } catch (err) {
    status.value = job.signal.aborted ? '已取消' : err?.message || '轉檔失敗'
  } finally {
    busy.value = false
    emit('busy', false)
  }
}
onBeforeUnmount(() => { job?.abort(); clearResult() })
</script>

<style scoped>
.local-mp3, label { display: grid; gap: var(--sp-3); }
.local-mp3 { padding: var(--card-pad); background: var(--bg-surface); border: var(--hairline); border-radius: var(--card-radius); }
input, audio, progress { max-width: 100%; }
p { color: var(--text-secondary); margin: 0; }
.actions { display: flex; gap: var(--sp-2); }
a { color: var(--primary-text); overflow-wrap: anywhere; }
</style>
