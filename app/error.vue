<template>
  <main class="error-page">
    <section>
      <p>HTTP {{ error.statusCode }}</p>
      <h1>{{ error.statusCode === 404 ? '找不到這個頁面' : '頁面暫時無法載入' }}</h1>
      <a href="/?page=home">返回鋒兄首頁</a>
    </section>
  </main>
</template>

<script setup>
defineProps({ error: { type: Object, required: true } })
</script>

<style scoped>
.error-page { display: grid; place-items: center; min-height: 100dvh; padding: var(--sp-4); }
section { width: min(100%, 30rem); padding: var(--sp-8); background: var(--masthead); color: var(--masthead-ink); border-radius: var(--card-radius); }
p { font: var(--text-sm) var(--font-mono); color: var(--masthead-muted); }
h1 { margin-block: var(--sp-3) var(--sp-6); font-size: var(--text-2xl); }
a { display: inline-flex; align-items: center; min-height: var(--control-h-lg); padding-inline: var(--sp-4); border-radius: var(--control-radius); color: var(--on-primary); background: var(--primary-solid); text-decoration: none; }
</style>
