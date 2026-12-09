/** Consume newline-delimited conversion events, including split UTF-8 records. */
export async function readMediaConversion(response, onStatus, onLog) {
  const reader = response.body.getReader()
  const decoder = new TextDecoder()
  let pending = ''
  let file
  let complete = false
  let received = 0
  const chunks = []

  function accept(line) {
    if (!line.trim()) return
    const event = JSON.parse(line)
    switch (event.type) {
      case 'error': throw new Error(event.message || '轉檔失敗')
      case 'log': onLog(event.line); break
      case 'status': onStatus(event.message, event.percent); break
      case 'file':
        file = event
        onStatus('正在接收成品…', 0)
        break
      case 'chunk': {
        if (!file) throw new Error('缺少檔案資訊')
        const bytes = Uint8Array.from(atob(event.data), c => c.charCodeAt(0))
        chunks.push(bytes)
        received += bytes.length
        onStatus('正在接收成品…', Math.min(100, received / file.size * 100))
        break
      }
      case 'done': complete = true; break
    }
  }

  try {
    while (true) {
      const { value, done } = await reader.read()
      pending += decoder.decode(value, { stream: !done })
      const lines = pending.split('\n')
      pending = lines.pop()
      for (const line of lines) accept(line)
      if (done) break
    }
    accept(pending)
    if (!complete || !file || !received || received !== file.size) throw new Error('檔案接收不完整，請重新轉換')
    return { ...file, blob: new Blob(chunks, { type: file.mime }) }
  } finally {
    await reader.cancel().catch(() => {})
    reader.releaseLock()
  }
}
