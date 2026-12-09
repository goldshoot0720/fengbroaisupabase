export const getFileName = (filePath) => {
  if (!filePath) return ''
  const last = filePath.split(/[?#]/, 1)[0].split('/').pop() || 'download'
  try { return decodeURIComponent(last) } catch { return last }
}

export function getAttachmentUrl(file) {
  try {
    const url = new URL(file)
    if (/\/storage\/v1\/object\/(public|sign)\//.test(url.pathname)) {
      url.searchParams.set('download', getFileName(file))
    } else if (/\/storage\/buckets\/[^/]+\/files\/[^/]+\/view$/.test(url.pathname)) {
      url.pathname = url.pathname.replace(/\/view$/, '/download')
    }
    return url.href
  } catch {
    return file
  }
}
