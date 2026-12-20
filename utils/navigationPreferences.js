// Navigation must still work when browser storage is disabled or full.
export function readNavigationPreference(key) {
  try {
    return localStorage.getItem(key)
  } catch {
    return null
  }
}

export function saveNavigationPreference(key, value) {
  try {
    localStorage.setItem(key, value)
  } catch {
    // Keep the in-memory selection for this visit.
  }
}
