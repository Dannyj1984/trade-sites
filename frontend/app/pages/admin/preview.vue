<template>
  <div v-if="previewConfig" :style="rootStyles">
    <!-- Navbar -->
    <component :is="activeNavbar" :tenant="currentTenant" />

    <!-- Content -->
    <main :class="{ 'has-floating-nav': previewConfig.theme.navbarType === 'Floating' }">
      <div v-if="pageConfig">
        <SectionBuilder :sections="pageConfig.sections || []" />
      </div>
      <div v-else class="preview-not-found">
        <h1>Page: {{ pagePath }}</h1>
        <p>This page doesn't exist in the current draft.</p>
      </div>
    </main>

    <!-- Footer -->
    <footer :class="{ 'footer-dark': previewConfig.theme.footerType === 'Dark' }">
      <div class="container footer-content">
        <div class="footer-brand">
          <h3>{{ previewConfig.siteName }}</h3>
          <p>{{ previewConfig.theme.footerDescription }}</p>
        </div>
        <div class="footer-links">
          <h4>Quick Links</h4>
          <ul>
            <li v-for="link in previewConfig.navigation" :key="link.path">
              <NuxtLink :to="link.path">{{ link.label }}</NuxtLink>
            </li>
          </ul>
        </div>
        <div class="footer-social">
          <h4>Connect With Us</h4>
          <div class="social-icons">
            <span></span> <span></span> <span></span>
          </div>
        </div>
      </div>
      <div class="footer-bottom">
        <p>&copy; 2026 {{ previewConfig.siteName }}. All rights reserved.</p>
      </div>
    </footer>
  </div>
  <div v-else class="preview-loading">
    <div class="spinner"></div>
    <p>Waiting for editor config...</p>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import NavbarStandard from '~/components/navbars/NavbarStandard.vue'
import NavbarCentered from '~/components/navbars/NavbarCentered.vue'
import NavbarFloating from '~/components/navbars/NavbarFloating.vue'
import SectionBuilder from '~/components/SectionBuilder.vue'

definePageMeta({ layout: 'blank' })

const previewConfig = ref<any>(null)
const pagePath = ref('index')
const currentTenant = ref('preview')

const { config: globalConfig } = useConfig()

// Navbar Mapping
const navbarMap: Record<string, any> = {
  'Standard': NavbarStandard,
  'Centered': NavbarCentered,
  'Floating': NavbarFloating
}

const activeNavbar = computed(() => {
  const type = previewConfig.value?.theme?.navbarType || 'Standard'
  return navbarMap[type] || NavbarStandard
})

const pageConfig = computed(() => {
  if (!previewConfig.value) return null
  return previewConfig.value.pages?.[pagePath.value] || null
})

const rootStyles = computed(() => ({
  '--primary': previewConfig.value?.theme?.primaryColor || '#000',
  '--secondary': previewConfig.value?.theme?.secondaryColor || '#fff',
  '--font-family': previewConfig.value?.theme?.fontFamily || "'Inter', sans-serif"
}))

// Communication Bridge
onMounted(() => {
  // Listen for config from parent
  window.addEventListener('message', (event) => {
    if (event.data.type === 'site-config-preview') {
      previewConfig.value = event.data.config
      // CRITICAL: Synchronize with the global Nuxt state so all sub-components (Navbars, Sections)
      // see the draft data via useConfig()
      globalConfig.value = event.data.config

      pagePath.value = event.data.pagePath || 'index'
      currentTenant.value = event.data.tenantId || 'preview'
    }
  })

  // Signal that we are ready
  if (window.opener) {
    window.opener.postMessage({ type: 'preview-ready' }, '*')
  }
  // Also signal to parent if in iframe
  if (window.parent && window.parent !== window) {
    window.parent.postMessage({ type: 'preview-ready' }, '*')
  }
})
</script>

<style scoped>
.preview-loading {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  min-height: 100vh;
  gap: 1rem;
  color: #64748b;
}

.spinner {
  width: 32px;
  height: 32px;
  border: 3px solid #e2e8f0;
  border-top-color: #6366f1;
  border-radius: 50%;
  animation: spin 0.8s linear infinite;
}

.preview-not-found {
  padding: 5rem 2rem;
  text-align: center;
}

@keyframes spin {
  to {
    transform: rotate(360deg);
  }
}

/* Reused Layout Styles */
footer {
  padding: 4rem 0 2rem;
  background: #fff;
  border-top: 1px solid #eee;
  margin-top: 4rem;
}

.footer-dark {
  background: #1a1512;
  color: #fff;
  border-top: none;
}

.footer-content {
  gap: 4rem;
  margin-bottom: 4rem;
  display: flex;
  flex-direction: column;
  justify-content: start;
  align-items: start;

  @media (min-width: 768px) {
    flex-direction: row;
    justify-content: space-between;
  }

}

.footer-brand h3 {
  font-size: 1.5rem;
  margin-bottom: 0.5rem;
  color: var(--primary);
}

.footer-brand p {
  color: #94a3b8;
  font-size: 0.9rem;
}

.footer-links h4,
.footer-social h4 {
  font-size: 0.9rem;
  margin-bottom: 1rem;
  text-transform: uppercase;
}

.footer-links ul {
  list-style: none;
  padding: 0;
}

.footer-links li {
  margin-bottom: 0.5rem;
}

.footer-links a {
  color: #94a3b8;
  text-decoration: none;
  font-size: 0.9rem;
}

.footer-bottom {
  text-align: center;
  padding-top: 2rem;
  margin-top: 2rem;
  border-top: 1px solid rgba(0, 0, 0, 0.05);
  font-size: 0.8rem;
  color: #94a3b8;
}

.has-floating-nav {
  padding-top: 5rem;
}
</style>
