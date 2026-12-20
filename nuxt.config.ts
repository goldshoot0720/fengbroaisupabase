// https://nuxt.com/docs/api/configuration/nuxt-config
import { randomUUID } from 'node:crypto'
import { dirname, join } from 'node:path'
import { fileURLToPath } from 'node:url'
import { getRepoStats } from './utils/repoStats.js'

const rootDir = dirname(fileURLToPath(import.meta.url))
const repoStats = getRepoStats(rootDir)

export default defineNuxtConfig({
  compatibilityDate: '2025-07-15',
  devtools: { enabled: true },

  // SSR 模式（伺服器端渲染）
  ssr: true,

  routeRules: {
    '/about': { redirect: '/?page=about' }
  },

  // Avoid client white-screen when Vite fails to resolve Nuxt virtual "#app-manifest"
  // (dev: Failed to fetch dynamically imported module / entry.js).
  experimental: {
    appManifest: false
  },

  // 應用程式配置
  app: {
    head: {
      title: '鋒兄AI Supabase',
      titleTemplate: '%s - 鋒兄AI Supabase',
      meta: [
        { charset: 'utf-8' },
        { name: 'viewport', content: 'width=device-width, initial-scale=1' },
        { name: 'description', content: '鋒兄AI Supabase - 專業的訂閱、食物、影片和圖片管理平台' },
        { name: 'keywords', content: '鋒兄,Nuxt,資訊管理,訂閱管理,食物管理,影片庫,圖片庫' },
        { name: 'author', content: '鋒兄塗哥公關資訊' },
        { property: 'og:title', content: '鋒兄AI Supabase' },
        { property: 'og:description', content: '專業的資訊管理系統，整合訂閱、食物、影片和圖片管理功能' },
        { property: 'og:type', content: 'website' },
        { name: 'twitter:card', content: 'summary_large_image' },
        { name: 'twitter:title', content: '鋒兄AI Supabase' },
        { name: 'twitter:description', content: '專業的資訊管理系統，整合訂閱、食物、影片和圖片管理功能' }
      ],
      link: [
        { rel: 'icon', type: 'image/x-icon', href: '/favicon.ico' },
        { rel: 'icon', type: 'image/png', sizes: '16x16', href: '/favicon-16x16.png' },
        { rel: 'icon', type: 'image/png', sizes: '32x32', href: '/favicon-32x32.png' },
        { rel: 'icon', type: 'image/png', sizes: '192x192', href: '/pwa-192x192.png' },
        { rel: 'apple-touch-icon', sizes: '180x180', href: '/apple-touch-icon.png' },
        { rel: 'shortcut icon', href: '/favicon.ico' }
      ]
    }
  },

  // 模組
  modules: ['@vite-pwa/nuxt'],

  // PWA 設定
  pwa: {
    registerType: 'autoUpdate',
    manifest: {
      name: '鋒兄AI Supabase',
      short_name: '鋒兄AI',
      description: '鋒兄AI Supabase - 專業的訂閱、食物、影片和圖片管理平台',
      theme_color: '#123E30',
      background_color: '#F0F5F0',
      display: 'standalone',
      orientation: 'portrait',
      scope: '/',
      start_url: '/',
      icons: [
        {
          src: 'favicon.ico',
          sizes: '64x64 32x32 24x24 16x16',
          type: 'image/x-icon'
        },
        {
          src: 'favicon-16x16.png',
          sizes: '16x16',
          type: 'image/png'
        },
        {
          src: 'favicon-32x32.png',
          sizes: '32x32',
          type: 'image/png'
        },
        {
          src: 'pwa-192x192.png',
          sizes: '192x192',
          type: 'image/png'
        },
        {
          src: 'pwa-512x512.png',
          sizes: '512x512',
          type: 'image/png'
        },
        {
          src: 'pwa-512x512.png',
          sizes: '512x512',
          type: 'image/png',
          purpose: 'any maskable'
        }
      ]
    },
    workbox: {
      // SSR builds have no index.html for Workbox to discover. Cache the
      // public shell once per build, keeping its hashed chunks in sync.
      additionalManifestEntries: [{ url: '/', revision: randomUUID() }],
      navigateFallback: '/',
      navigateFallbackAllowlist: [/^\/(?:\?.*)?$/, /^\/about\/?(?:\?.*)?$/],
      // Finance showcase images are multi-MB; keep them out of SW precache.
      globPatterns: ['**/*.{js,css,html,svg,ico,woff2}', 'pwa-*.png', 'favicon*.png', 'apple-touch-icon.png'],
      globIgnores: ['index.html', '**/finance/**', '**/media-codecs/**'],
      maximumFileSizeToCacheInBytes: 3 * 1024 * 1024,
      importScripts: ['/custom-sw.js'],
      runtimeCaching: [
        {
          // Only cache safe Supabase GETs. Never intercept Storage uploads/downloads
          // (POST/PUT/large binary) — that causes "NetworkError when attempting to fetch resource".
          urlPattern: ({ url, request }) => {
            if (request.method !== 'GET' && request.method !== 'HEAD') return false
            if (!/\.supabase\.co$/i.test(url.hostname)) return false
            // Storage object API must bypass SW (upload / download / multipart).
            if (url.pathname.includes('/storage/v1/')) return false
            return true
          },
          handler: 'NetworkFirst',
          options: {
            cacheName: 'supabase-api-cache',
            // 網路卡住時最多等 3 秒就改用快取，避免弱網下整頁一直轉圈。
            networkTimeoutSeconds: 3,
            expiration: {
              maxEntries: 100,
              maxAgeSeconds: 60 * 60 * 24 // 1 day
            },
            cacheableResponse: {
              statuses: [200]
            }
          }
        },
        {
          urlPattern: /\.(?:png|jpg|jpeg|svg|gif|webp)$/i,
          handler: 'CacheFirst',
          options: {
            cacheName: 'image-cache',
            expiration: {
              maxEntries: 200,
              maxAgeSeconds: 60 * 60 * 24 * 30 // 30 days
            }
          }
        }
      ]
    },
    devOptions: {
      enabled: false
    }
  },

  // 全域 CSS
  css: ['~/assets/css/variables.css', '~/assets/css/workspace.css'],

  // face-api / ffmpeg.wasm / transformers (Whisper) are browser-only
  vite: {
    optimizeDeps: {
      include: ['@vladmandic/face-api'],
      exclude: [
        '@ffmpeg/ffmpeg',
        '@ffmpeg/util',
        '@huggingface/transformers'
      ]
    },
    ssr: {
      external: [
        '@vladmandic/face-api',
        '@ffmpeg/ffmpeg',
        '@ffmpeg/util',
        '@huggingface/transformers'
      ]
    },
    worker: {
      format: 'es'
    }
  },

  // Netlify 部署配置
  nitro: {
    preset: 'netlify',
    publicAssets: [
      { baseURL: '/media-codecs/worker', dir: join(rootDir, 'node_modules/@ffmpeg/ffmpeg/dist/esm') },
      { baseURL: '/media-codecs/core', dir: join(rootDir, 'node_modules/@ffmpeg/core/dist/esm') }
    ],
    // The API and scheduled functions share helpers outside server/. Bundle them
    // so Nitro can start independently of the generated entry's directory.
    externals: { inline: [join(rootDir, 'utils')] }
  },

  // Project keeps components/ at repo root (not under app/).
  // Absolute path so Nuxt 4 app/ layout still scans them for auto-import.
  components: [
    {
      path: join(rootDir, 'components'),
      pathPrefix: false
    }
  ],

  runtimeConfig: {
    // Private keys (only available on server-side)
    supabaseUrl: process.env.SUPABASE_URL,
    supabaseAnonKey: process.env.SUPABASE_ANON_KEY,
    SUPABASE_SERVICE_ROLE_KEY: process.env.SUPABASE_SERVICE_ROLE_KEY,
    VAPID_EMAIL: process.env.VAPID_EMAIL,
    VAPID_PRIVATE_KEY: process.env.VAPID_PRIVATE_KEY,
    RESEND_API_KEY: process.env.RESEND_API_KEY,
    NETLIFY_SITE_ID: process.env.NETLIFY_SITE_ID,
    NETLIFY_AUTH_TOKEN: process.env.NETLIFY_AUTH_TOKEN,
    // Public keys (exposed to client-side)
    public: {
      supabaseUrl: process.env.SUPABASE_URL,
      supabaseAnonKey: process.env.SUPABASE_ANON_KEY,
      // Build: SUPABASE_BUCKET or NUXT_PUBLIC_SUPABASE_BUCKET
      // Runtime override (Nitro): NUXT_PUBLIC_SUPABASE_BUCKET
      supabaseBucket:
        process.env.NUXT_PUBLIC_SUPABASE_BUCKET ||
        process.env.SUPABASE_BUCKET ||
        'uploads',
      NETLIFY_SITE_ID: process.env.NETLIFY_SITE_ID,
      vapidPublicKey: process.env.NUXT_PUBLIC_VAPID_PUBLIC_KEY || '',
      // Build-time repo meta for 鋒兄首頁 / 鋒兄關於
      ...repoStats
    }
  }
})
