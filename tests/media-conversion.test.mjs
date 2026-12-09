import assert from 'node:assert/strict'
import { test } from 'node:test'
import { getAttachmentUrl } from '../utils/documentAttachment.js'
import { isAllowedMediaUrl, normalizeMediaUrl } from '../utils/mediaUrl.js'
import { readMediaConversion } from '../utils/readMediaConversion.js'

test('download links preserve signed storage parameters and the original file name', () => {
  const source = 'https://project.example/storage/v1/object/sign/docs/%E6%B8%AC%E8%A9%A6.pdf?token=sample'
  const url = new URL(getAttachmentUrl(source))
  assert.equal(url.searchParams.get('token'), 'sample')
  assert.equal(url.searchParams.get('download'), '測試.pdf')
  const legacy = 'https://files.example/v1/storage/buckets/docs/files/abc/view?project=demo'
  assert.equal(getAttachmentUrl(legacy), legacy.replace('/view?', '/download?'))
  assert.equal(getAttachmentUrl('/docs/readme.txt'), '/docs/readme.txt')
})

test('media history accepts supported hosts and drops Bilibili tracking while preserving the selected part', () => {
  assert.equal(isAllowedMediaUrl('https://youtube.com.example.invalid/a'), false)
  assert.equal(isAllowedMediaUrl('https://user:password@youtube.com/demo'), false)
  const sample = 'https://www.bilibili.com/video/demo?p=2&vd_source=tracker'
  assert.equal(isAllowedMediaUrl(sample), true)
  assert.equal(normalizeMediaUrl(sample), 'https://www.bilibili.com/video/demo?p=2')
})

function streamOf(events) {
  const data = new TextEncoder().encode(events.map(event => JSON.stringify(event)).join('\n'))
  return new Response(new ReadableStream({
    start(controller) {
      for (let pos = 0; pos < data.length; pos += 7) controller.enqueue(data.slice(pos, pos + 7))
      controller.close()
    }
  }))
}

test('streaming conversions preserve split UTF-8 messages and verify the entire output', async () => {
  const events = [
    { type: 'status', message: '準備中' },
    { type: 'log', line: '處理音軌' },
    { type: 'file', filename: '音軌.mp3', mime: 'audio/mpeg', size: 4 },
    { type: 'chunk', data: 'YWI=' }, { type: 'chunk', data: 'Y2Q=' },
    { type: 'done' }
  ]
  const statuses = []
  const logs = []
  const result = await readMediaConversion(streamOf(events), (...args) => statuses.push(args), value => logs.push(value))
  assert.deepEqual(logs, ['處理音軌'])
  assert.equal(statuses[0][0], '準備中')
  assert.deepEqual(statuses.slice(-2).map(s => s[1]), [50, 100])
  assert.equal(result.filename, '音軌.mp3')
  assert.equal(await result.blob.text(), 'abcd')
  for (const dropped of [4, 5]) {
    await assert.rejects(readMediaConversion(streamOf(events.filter((_, i) => i !== dropped)), () => {}, () => {}), /接收不完整/)
  }
})
