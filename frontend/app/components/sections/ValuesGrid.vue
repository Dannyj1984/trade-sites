<template>
  <section class="values-section section-padding">
    <div class="container">
      <div class="header">
        <h2 class="section-title text-uppercase">{{ section.title || 'OUR CORE VALUES' }}</h2>
        <div class="accent-line" :style="{ background: config.theme.primaryColor }"></div>
      </div>
      <div class="values-grid">
        <div v-for="(item, index) in section.items" :key="index" class="value-card fade-in-up" :style="{ transitionDelay: (index * 0.1) + 's' }">
          <div class="icon-wrapper" :style="{ color: config.theme.primaryColor }">
            <component :is="item.icon" v-if="item.icon" size="32" stroke-width="1.5" />
          </div>
          <h3 class="value-title text-uppercase">{{ item.title }}</h3>
          <p class="value-description">{{ item.description }}</p>
        </div>
      </div>
    </div>
  </section>
</template>

<script setup>
import { ShieldCheck, Compass, Scale } from 'lucide-vue-next'

const { config } = useConfig()
defineProps({
  section: Object
})

const components = {
  ShieldCheck,
  Compass,
  Scale
}
</script>

<style scoped>
.values-section {
  padding: 10rem 2rem;
  background-color: #f8fafc;
  /* Very subtle cool gray background */
}

.header {
  margin-bottom: 5rem;
  position: relative;
}

.section-title {
  font-size: 2.25rem;
  font-weight: 800;
  margin-bottom: 1rem;
}

.accent-line {
  width: 80px;
  height: 4px;
}

.values-grid {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 2rem;
}

.value-card {
  background: white;
  padding: 4rem 3rem;
  border: 1px solid #e2e8f0;
  transition: all 0.4s ease;
}

.value-card:hover {
  transform: translateY(-10px);
  box-shadow: 0 20px 40px rgba(0, 0, 0, 0.05);
  border-color: transparent;
}

.icon-wrapper {
  margin-bottom: 2.5rem;
}

.value-title {
  font-size: 1.25rem;
  font-weight: 800;
  margin-bottom: 1.5rem;
  letter-spacing: 0.05em;
}

.value-description {
  font-size: 1rem;
  line-height: 1.7;
  color: #64748b;
}

@media (max-width: 1024px) {
  .values-grid {
    grid-template-columns: 1fr;
  }
  
  .value-card {
    padding: 3rem 2rem;
  }
}
</style>
