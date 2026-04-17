<template>
  <Transition name="fade">
    <div v-if="isOpen" class="mobile-menu-overlay" @click.self="$emit('close')">
      <div class="menu-content glass-card">
        <button class="close-btn" @click="$emit('close')">&times;</button>
        <ul class="nav-links">
          <li v-for="link in navigation" :key="link.path" @click="$emit('close')">
            <NuxtLink :to="link.path">{{ link.label }}</NuxtLink>
          </li>
        </ul>
        <div class="menu-footer">
          <p>&copy; 2026 {{ siteName }}</p>
        </div>
      </div>
    </div>
  </Transition>
</template>

<script setup>
defineProps({
  isOpen: Boolean,
  navigation: Array,
  siteName: String
})
defineEmits(['close'])
</script>

<style scoped>
.mobile-menu-overlay {
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  background: rgba(15, 23, 42, 0.4);
  backdrop-filter: blur(8px);
  z-index: 9999;
  display: flex;
  justify-content: flex-end;
}

.menu-content {
  width: 85%;
  max-width: 320px;
  height: 100%;
  background: white;
  padding: 4rem 2rem;
  position: relative;
  display: flex;
  flex-direction: column;
}

.close-btn {
  position: absolute;
  top: 1.5rem;
  right: 1.5rem;
  background: none;
  border: none;
  font-size: 2.5rem;
  color: #64748b;
  cursor: pointer;
}

.nav-links {
  list-style: none;
  margin-top: 2rem;
}

.nav-links li {
  margin-bottom: 2rem;
}

.nav-links a {
  text-decoration: none;
  font-size: 1.5rem;
  font-weight: 700;
  color: #1e293b;
  font-family: 'Outfit', sans-serif;
}

.nav-links a.router-link-active {
  color: var(--primary);
}

.menu-footer {
  margin-top: auto;
  border-top: 1px solid #f1f5f9;
  padding-top: 2rem;
  color: #94a3b8;
  font-size: 0.9rem;
}

/* Transition */
.fade-enter-active, .fade-leave-active {
  transition: opacity 0.3s ease;
}
.fade-enter-from, .fade-leave-to {
  opacity: 0;
}
.fade-enter-active .menu-content {
  transition: transform 0.3s cubic-bezier(0.16, 1, 0.3, 1);
}
.fade-enter-from .menu-content {
  transform: translateX(100%);
}
.fade-leave-active .menu-content {
  transition: transform 0.3s ease-in;
}
.fade-leave-to .menu-content {
  transform: translateX(100%);
}
</style>
