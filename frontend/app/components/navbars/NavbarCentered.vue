<template>
  <header class="navbar-centered">
    <div class="container navbar-content">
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
    </div>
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
.navbar-centered {
  background: white;
  border-bottom: 1px solid #f1f5f9;
  padding: 1.5rem 0;
  position: sticky;
  top: 0;
  z-index: 1000;
}

.navbar-content {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 1.5rem;
  position: relative;
}

.logo {
  font-weight: 900;
  font-size: 2rem;
  color: var(--text-main);
  font-family: 'Outfit', sans-serif;
  text-transform: uppercase;
  letter-spacing: 2px;
}

.no-underline {
  text-decoration: none !important;
  color: inherit;
}

.nav-links {
  display: flex;
  list-style: none;
  gap: 3rem;
}

.nav-links a {
  text-decoration: none;
  color: #64748b;
  font-weight: 600;
  font-size: 0.95rem;
  text-transform: uppercase;
  letter-spacing: 1px;
}

.nav-links a.router-link-active {
  color: var(--primary);
}

.hamburger {
  display: none;
  flex-direction: column;
  gap: 6px;
  background: none;
  border: none;
  cursor: pointer;
  position: absolute;
  right: 2rem;
  top: 50%;
  transform: translateY(-50%);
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

  .navbar-content {
    align-items: flex-start;
    padding-left: 2rem;
  }

  .logo {
    font-size: 1.5rem;
  }
}
</style>
