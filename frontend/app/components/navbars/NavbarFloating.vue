<template>
  <header class="navbar-floating">
    <div class="container floating-container glass-card">
      <div class="logo-circle" :style="{ background: displayConfig.theme.primaryColor }">
        {{ (displayConfig.siteName || '...').substring(0, 2).toUpperCase() }}
      </div>
      <nav class="nav-menu desktop-only">
        <ul class="nav-links">
          <li v-for="link in displayConfig.navigation" :key="link.path">
            <NuxtLink :to="link.path">{{ link.label }}</NuxtLink>
          </li>
        </ul>
      </nav>

      <!-- Hamburger -->
      <button class="hamburger" @click="isMenuOpen = true">
        <span></span>
        <span></span>
        <span></span>
      </button>

      <MobileMenu 
        :is-open="isMenuOpen" 
        :navigation="displayConfig.navigation" 
        :site-name="displayConfig.siteName"
        @close="isMenuOpen = false"
      />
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
.navbar-floating {
  position: fixed;
  top: 2rem;
  left: 0;
  right: 0;
  z-index: 2000;
}
.floating-container {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 0.75rem 2rem;
  max-width: 900px;
  border-radius: 100px; /* Pill shape */
}
.logo-circle {
  width: 40px;
  height: 40px;
  border-radius: 50%;
  color: white;
  display: flex;
  align-items: center;
  justify-content: center;
  font-weight: 900;
}
.nav-links { display: flex; list-style: none; gap: 2rem; }
.nav-links a { text-decoration: none; color: #1e293b; font-weight: 700; font-size: 0.9rem; }
.nav-links a.router-link-active { color: var(--primary); }

.hamburger {
  display: none;
  flex-direction: column;
  gap: 5px;
  background: none;
  border: none;
  cursor: pointer;
  padding: 0.25rem;
}
.hamburger span {
  display: block;
  width: 22px;
  height: 2px;
  background: #1e293b;
  border-radius: 2px;
}

@media (max-width: 768px) {
  .desktop-only { display: none; }
  .hamburger { display: flex; }
  .floating-container { max-width: 90%; padding: 0.5rem 1.5rem; }
}
</style>
