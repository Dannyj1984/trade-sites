<template>
  <section class="cta-banner" :style="{ backgroundColor: section.backgroundColor || '#111827' }">
    <div class="container flex-row items-center justify-between">
      <h2 class="cta-title text-uppercase">{{ section.title || 'READY TO BUILD THE FUTURE?' }}</h2>
      <NuxtLink :to="section.ctaLink" class="btn btn-primary" :style="{ backgroundColor: config.theme.primaryColor }">
        {{ section.ctaText || 'COLLABORATE WITH US' }}
      </NuxtLink>
    </div>
  </section>
</template>

<script setup>
const { config } = useConfig()
defineProps({
  section: Object
})
</script>

<style scoped>
.cta-banner {
  padding: 5rem 2rem;
  color: white;
}

.flex-row {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 2rem;
}

.cta-title {
  font-size: 2.5rem;
  font-weight: 900;
  margin: 0;
  letter-spacing: -0.02em;
}

.btn-cta {
  padding: 1.25rem 2.5rem;
  color: white;
  border: none;
  font-weight: 800;
  font-size: 1rem;
  text-transform: uppercase;
  letter-spacing: 0.1em;
  cursor: pointer;
  transition: all 0.3s ease;
}

.btn-cta:hover {
  transform: translateY(-3px);
  filter: brightness(1.1);
}

@media (max-width: 768px) {
  .flex-row {
    flex-direction: column;
    text-align: center;
  }

  .cta-title {
    font-size: 2rem;
  }
}
</style>
