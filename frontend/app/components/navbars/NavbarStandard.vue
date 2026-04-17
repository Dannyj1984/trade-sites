<template>
  <header class="navbar-standard">
    <nav class="container container-flex">
      <NuxtLink :to="`/${tenant}`" class="no-underline">
        <div class="logo">{{ displayConfig.siteName }}</div>
      </NuxtLink>
      <ul class="nav-links desktop-only">
        <li v-for="link in displayConfig.navigation" :key="link.path">
          <NuxtLink :to="`/${tenant}${link.path === '/' ? '' : link.path}`">{{ link.label }}</NuxtLink>
        </li>
      </ul>
      <div class="cta-nav desktop-only">
        <NuxtLink :to="`/${tenant}/contact`" class="btn btn-primary" :style="{ background: displayConfig.theme.primaryColor }">
          Connect</NuxtLink>
      </div>

      <!-- Hamburger -->
      <button class="hamburger" @click="isMenuOpen = true">
        <span></span>
        <span></span>
        <span></span>
      </button>

      <MobileMenu :is-open="isMenuOpen" :navigation="displayConfig.navigation" :site-name="displayConfig.siteName"
        @close="isMenuOpen = false" />
    </nav>
  </header>
</template>

<script setup lang="ts">
import MobileMenu from '~/components/navbars/MobileMenu.vue'
const { config } = useConfig()
const isMenuOpen = ref(false)
const props = defineProps<{
  tenant?: string,
  config?: any
}>()

const displayConfig = computed(() => props.config || config.value || { theme: {}, navigation: [] })
</script>

<style scoped>
.navbar-standard {
  background: white;
  border-bottom: 1px solid #e5e7eb;
  position: sticky;
  top: 0;
  z-index: 1000;
  padding: 1rem 0;
}

.logo {
  font-weight: 800;
  font-size: 1.5rem;
  color: var(--primary);
  font-family: 'Outfit', sans-serif;
}

.no-underline {
  text-decoration: none !important;
  color: inherit;
}

.nav-links {
  display: flex;
  list-style: none;
  gap: 2.5rem;
}

.nav-links a {
  text-decoration: none;
  color: #475569;
  font-weight: 600;
  font-size: 1rem;
  transition: color 0.2s;
}

.nav-links a.router-link-active {
  color: var(--primary);
}

.nav-links a:hover {
  color: var(--primary);
}

.btn-primary {
  padding: 0.6rem 1.5rem;
  font-size: 0.9rem;
}

.hamburger {
  display: none;
  flex-direction: column;
  gap: 6px;
  background: none;
  border: none;
  cursor: pointer;
  padding: 0.5rem;
}

.hamburger span {
  display: block;
  width: 28px;
  height: 3px;
  background: #1e293b;
  border-radius: 2px;
}

@media (max-width: 768px) {
  .desktop-only {
    display: none;
  }

  .hamburger {
    display: flex;
  }
}
</style>
