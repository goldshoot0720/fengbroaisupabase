import { once } from 'node:events'
import { PassThrough } from 'node:stream'
import { createError, getHeader, readBody, sendStream, setHeader } from 'h3'
import {
  cleanupWorkDir,
  convertMediaUrls,
  isAllowedMediaUrl,
  normalizeMp4Quality,
  openFileStream
} from '../../../utils/ytDlpMedia'

/**
 * Convert YouTube / Bilibili URLs to MP3 or MP4 via yt-dlp.
 * Requires yt-dlp + ffmpeg on the server PATH (local/Docker). Not available on typical Netlify functions.
 */
export default defineEventHandler(async (event) => {
  const body = await readBody(event).catch(() => ({}))
  const urlsRaw = Array.isArray(body?.urls) ? body.urls : body?.url ? [body.url] : []
  const urls = urlsRaw.map((u: unknown) => String(u || '').trim()).filter(Boolean)

  if (!urls.length) {
    throw createError({ statusCode: 400, statusMessage: '請至少提供一個網址' })
  }
  if (urls.length > 7) {
    throw createError({ statusCode: 400, statusMessage: '一次最多 7 個網址' })
  }
  if (!urls.every(isAllowedMediaUrl)) {
    throw createError({
      statusCode: 400,
      statusMessage: '僅支援 YouTube 或 Bilibili 網址'
    })
  }

  const format = body?.format === 'mp4' ? 'mp4' : 'mp3'
  const mp4Quality = normalizeMp4Quality(body?.mp4Quality)

  const accept = getHeader(event, 'accept') || ''

  if (accept.includes('application/x-ndjson')) {
    const lifetime = new AbortController()
    const abort = () => lifetime.abort()
    event.node.res.once('close', abort)
    setHeader(event, 'Content-Type', 'application/x-ndjson; charset=utf-8')
    setHeader(event, 'Cache-Control', 'no-store')
    const stream = new PassThrough()
    const emit = (message: object) =>
      !lifetime.signal.aborted && stream.write(JSON.stringify(message) + '\n')

    async function convertAndSend() {
      let workDir
      try {
        emit({ type: 'status', message: '正在準備轉檔…' })
        const result = await convertMediaUrls({
          urls, format, mp4Quality, signal: lifetime.signal,
          onLog(line: string, item: number, total: number) {
            emit({ type: 'log', line })
            const match = /^\[download\]\s+([\d.]+)%/.exec(line)
            if (match) {
              emit({ type: 'status', message: '正在下載來源 ' + item + ' / ' + total, percent: Math.min(100, Number(match[1])) })
            } else if (/^\[(Merger|ExtractAudio|VideoRemuxer|Metadata|SubtitlesConvertor)\]/.test(line)) {
              emit({ type: 'status', message: '正在處理影音 ' + item + ' / ' + total })
            } else if (/^\[\d+\/\d+\]/.test(line) || line === '正在打包成品…') {
              emit({ type: 'status', message: line })
            }
          }
        })
        workDir = result.workDir
        emit({ type: 'file', filename: result.filename, mime: result.mime, size: result.size, success: result.successCount, total: result.total })
        for await (const chunk of openFileStream(result.filePath)) {
          lifetime.signal.throwIfAborted()
          if (!emit({ type: 'chunk', data: chunk.toString('base64') })) {
            await once(stream, 'drain', { signal: lifetime.signal })
          }
        }
        emit({ type: 'done' })
      } catch (err: any) {
        emit({ type: 'error', message: err.message || '轉檔失敗' })
      } finally {
        event.node.res.off('close', abort)
        stream.end()
        if (workDir) await cleanupWorkDir(workDir)
      }
    }
    void convertAndSend()
    return sendStream(event, stream)
  }

  try {
    const result = await convertMediaUrls({
      urls,
      format,
      mp4Quality
    })

    // If client wants JSON metadata only (debug)
    if (accept.includes('application/json') && body?.metaOnly) {
      const payload = {
        success: true,
        filename: result.filename,
        mime: result.mime,
        size: result.size,
        successCount: result.successCount,
        total: result.total,
        logs: result.logs
      }
      await cleanupWorkDir(result.workDir)
      return payload
    }

    setHeader(event, 'Content-Type', result.mime)
    setHeader(
      event,
      'Content-Disposition',
      `attachment; filename*=UTF-8''${encodeURIComponent(result.filename)}`
    )
    setHeader(event, 'X-Fengbro-Success-Count', String(result.successCount))
    setHeader(event, 'X-Fengbro-Total', String(result.total))
    setHeader(event, 'X-Fengbro-Filename', encodeURIComponent(result.filename))
    if (result.size) setHeader(event, 'Content-Length', String(result.size))

    const stream = openFileStream(result.filePath)
    stream.on('close', () => {
      cleanupWorkDir(result.workDir).catch(() => {})
    })
    stream.on('error', () => {
      cleanupWorkDir(result.workDir).catch(() => {})
    })

    return sendStream(event, stream)
  } catch (err: any) {
    if (err?.code === 'TOOLS_MISSING') {
      throw createError({
        statusCode: 503,
        statusMessage: err.message || '找不到 yt-dlp / ffmpeg',
        data: err.status || null
      })
    }
    throw createError({
      statusCode: 500,
      statusMessage: err?.message || String(err),
      data: { logs: err?.logs || [] }
    })
  }
})
