const YOUTUBE_HOSTS = new Set([
  'youtube.com',
  'www.youtube.com',
  'm.youtube.com',
  'music.youtube.com',
  'youtu.be',
  'www.youtu.be'
])

const BILIBILI_HOSTS = new Set([
  'bilibili.com',
  'www.bilibili.com',
  'm.bilibili.com',
  'b23.tv',
  'www.b23.tv'
])

export function isAllowedMediaUrl(raw) {
  try {
    const u = new URL(String(raw || '').trim())
    if (u.username || u.password || !/^https?:$/i.test(u.protocol)) return false
    const host = u.hostname.toLowerCase()
    if (YOUTUBE_HOSTS.has(host)) return true
    if (BILIBILI_HOSTS.has(host)) return true
    if (host.endsWith('.youtube.com') || host.endsWith('.bilibili.com')) return true
    return false
  } catch {
    return false
  }
}

export function normalizeMediaUrl(raw) {
  const url = String(raw || '').trim()
  try {
    const uri = new URL(url)
    if (!isBilibiliHost(uri.hostname)) return url
    const tracking = new Set([
      'spm_id_from',
      'from_spmid',
      'vd_source',
      'share_source',
      'share_medium',
      'share_plat',
      'share_session_id',
      'unique_k'
    ])
    const kept = []
    uri.searchParams.forEach((value, key) => {
      if (!tracking.has(key.toLowerCase())) kept.push([key, value])
    })
    uri.search = ''
    for (const [k, v] of kept) uri.searchParams.append(k, v)
    return uri.toString()
  } catch {
    return url
  }
}

export function isBilibiliHost(host) {
  const h = String(host || '').toLowerCase()
  return h === 'b23.tv' || h === 'bilibili.com' || h.endsWith('.bilibili.com')
}
