<template>
  <section class="cta-group-section pt-4 pb-4 container mx-auto px-6 flex justify-center fade-in">
    <div class="cta-container">
      <NuxtLink v-for="(btn, index) in section.buttons" :key="index" :to="btn.link" class="cta-btn"
        :class="getButtonClasses(btn)">
        {{ btn.label }}
      </NuxtLink>
    </div>
  </section>
</template>

<script setup>
const { config } = useConfig()
defineProps({
  section: {
    type: Object,
    default: () => ({ buttons: [] })
  }
})

const getButtonClasses = (btn) => {
  const variant = (btn.variant || 'Primary').toLowerCase()
  const shape = (btn.shape || 'Square').toLowerCase()
  return [`btn-variant-${variant}`, `btn-shape-${shape}`]
}
</script>

<style scoped>
.cta-group-section {
  width: 100%;
}

.cta-container {
  display: flex;
  flex-direction: column;
  flex-wrap: wrap;
  justify-content: center;
  align-items: center;
  gap: 1.5rem;
  width: 100%;
  max-width: 1200px;
}

@media (min-width: 768px) {
  .cta-container {
    flex-direction: row;
    align-items: stretch;
  }

  .cta-btn {
    flex: 1 1 auto;
    /* Limit to max 4 items across. Gap is 1.5rem. Calculation is ~25% minus gaps */
    max-width: calc(25% - 1.125rem);
    min-width: 200px;
  }
}

/* Note: Universal styles moved to main.css */
.cta-btn {
  padding: 1.25rem 2rem;
  font-weight: 700;
  text-transform: uppercase;
  letter-spacing: 0.05em;
  text-decoration: none;
  text-align: center;
  transition: all 0.3s ease;
  cursor: pointer;
  width: 100%;
  display: flex;
  justify-content: center;
  align-items: center;
}

.cta-btn:hover {
  filter: brightness(1.1);
  transform: translateY(-4px);
  box-shadow: 0 10px 15px -3px rgba(0, 0, 0, 0.1), 0 4px 6px -2px rgba(0, 0, 0, 0.05);
}
</style>
