<template>
  <div v-if="pageConfig">
    <SectionBuilder :sections="pageConfig.sections || []" />
  </div>
  <div v-else-if="config" class="container not-found">
    <h1>Page Not Found</h1>
    <p>The page you are looking for does not exist.</p>
    <NuxtLink :to="`/${tenant}`" class="btn btn-primary">Back to Home</NuxtLink>
  </div>
  <div v-else-if="isLoading" class="loading-screen">
    <div class="spinner"></div>
  </div>
  <div v-else class="container not-found">
    <h1>Site Not Found</h1>
    <p>No site configured for "{{ tenant }}".</p>
  </div>
</template>

<script setup>
const { config, isLoading } = useConfig()
const route = useRoute()

// First segment is the tenant slug, rest is the page path
const tenant = computed(() => {
  const segments = route.params.slug
  return Array.isArray(segments) ? segments[0] : (segments || '')
})

const pagePath = computed(() => {
  const segments = route.params.slug
  const parts = Array.isArray(segments) ? segments.slice(1) : []
  return parts.length === 0 ? 'index' : parts.join('/')
})

const pageConfig = computed(() => {
  if (!config.value) return null
  const key = pagePath.value
  return config.value.pages?.[key] || null
})

// Dynamically set SEO metadata
useSeoMeta({
  title: () => {
    if (!config.value) return ''
    const pageTitle = pageConfig.value?.seo?.title
    return pageTitle ? `${pageTitle} | ${config.value.siteName}` : config.value.siteName
  },
  description: () => pageConfig.value?.seo?.description || config.value?.theme?.footerDescription || ''
})
</script>

<style scoped>
.not-found {
  padding: 10rem 2rem;
  text-align: center;
}
.not-found h1 { font-size: 3rem; margin-bottom: 1rem; }
.not-found p { font-size: 1.25rem; color: #64748b; margin-bottom: 2rem; }

.loading-screen {
  display: flex;
  align-items: center;
  justify-content: center;
  min-height: 100vh;
}
.spinner {
  width: 40px;
  height: 40px;
  border: 3px solid #e2e8f0;
  border-top-color: var(--primary, #000);
  border-radius: 50%;
  animation: spin 0.8s linear infinite;
}
@keyframes spin { to { transform: rotate(360deg); } }
</style>
