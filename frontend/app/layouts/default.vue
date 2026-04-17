<template>
  <div v-if="config" :style="rootStyles">
    <component :is="activeNavbar" :tenant="currentTenant" />

    <main :class="{ 'has-floating-nav': config.theme.navbarType === 'Floating' }">
      <slot />
    </main>

    <footer :class="{ 'footer-dark': config.theme.footerType === 'Dark' }">
      <div class="container mx-auto px-8 footer-content">
        <div class="footer-brand">
          <h3>{{ config.siteName }}</h3>
          <p>{{ config.theme.footerDescription }}</p>
        </div>
        <div class="footer-links">
          <h4>Quick Links</h4>
          <ul>
            <li v-for="link in config.navigation" :key="link.path">
              <NuxtLink :to="`/${currentTenant}${link.path === '/' ? '' : link.path}`">{{ link.label }}</NuxtLink>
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
        <p>&copy; 2026 {{ config.siteName }}. All rights reserved. | Privacy Policy | Terms of Service</p>
      </div>
    </footer>
  </div>
  <div v-else-if="isLoading" class="loading-screen">
    <div class="spinner"></div>
  </div>
</template>

<script setup>
import NavbarStandard from '~/components/navbars/NavbarStandard.vue'
import NavbarCentered from '~/components/navbars/NavbarCentered.vue'
import NavbarFloating from '~/components/navbars/NavbarFloating.vue'

const { config, isLoading, loadConfig } = useConfig()
const route = useRoute()

// Resolve tenant name from first path segment
const currentTenant = computed(() => {
  const segments = route.params.slug
  return Array.isArray(segments) ? (segments[0] || '') : (segments || '')
})

const tenantIdMap = {
  'struct': 'struct.com',
  'clienta': 'clientA.com',
  'clientb': 'clientB.com',
  'napoli': 'napoli.com',
  'clinic': 'cheshirebowelclinic.co.uk',
  'creative': 'thebridgecreative.co.uk',
}

const activeTenantKey = currentTenant.value.toLowerCase()
if (tenantIdMap[activeTenantKey]) {
  // Using top-level await lets the layout fetch config (and resolve SSR correctly!) BEFORE rendering the slot
  await loadConfig(tenantIdMap[activeTenantKey])
}

const navbarMap = {
  'Standard': NavbarStandard,
  'Centered': NavbarCentered,
  'Floating': NavbarFloating
}

const activeNavbar = computed(() => {
  const type = config.value?.theme?.navbarType || 'Standard'
  return navbarMap[type] || NavbarStandard
})

const rootStyles = computed(() => ({
  '--primary': config.value?.theme?.primaryColor || '#000',
  '--secondary': config.value?.theme?.secondaryColor || '#fff',
  '--font-family': config.value?.theme?.fontFamily || "'Inter', sans-serif"
}))
</script>

<style>
.logo {
  font-weight: bold;
  font-size: 1.5rem;
  color: var(--primary);
}

footer {
  padding: 1rem 0 2rem;
  background: #fff;
  border-top: 1px solid #eee;
  margin-top: 6rem;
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
  font-size: 1.8rem;
  margin-bottom: 1rem;
  color: var(--primary);
}

.footer-brand p {
  color: #94a3b8;
  max-width: 300px;
}

.footer-links h4,
.footer-social h4 {
  font-size: 1.1rem;
  margin-bottom: 1.5rem;
  text-transform: uppercase;
  letter-spacing: 1px;
}

.footer-links ul {
  list-style: none;
}

.footer-links li {
  margin-bottom: 0.8rem;
}

.footer-links a {
  color: #94a3b8;
  text-decoration: none;
}

.footer-links a:hover {
  color: var(--primary);
}

.social-icons {
  display: flex;
  gap: 1.5rem;
  font-size: 1.5rem;
  color: #94a3b8;
}

.footer-bottom {
  text-align: center;
  padding-top: 2rem;
  border-top: 1px solid rgba(0, 0, 0, 0.05);
  color: #64748b;
  font-size: 0.9rem;
}

.footer-dark .footer-bottom {
  border-top-color: rgba(255, 255, 255, 0.05);
}

.has-floating-nav {
  padding-top: 6rem;
}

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
  border-top-color: var(--primary, #333);
  border-radius: 50%;
  animation: spin 0.8s linear infinite;
}

@keyframes spin {
  to {
    transform: rotate(360deg);
  }
}
</style>
