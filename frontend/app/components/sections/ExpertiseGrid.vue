<template>
  <section class="expertise-grid fade-in">
    <div class="container">
      <div class="section-header">
        <div class="header-left">
          <span class="eyebrow" :style="{ color: config.theme.primaryColor }">OUR EXPERTISE</span>
          <h2>{{ section.title }}</h2>
        </div>
        <div class="header-right">
          <div class="horizontal-divider"></div>
        </div>
      </div>

      <div class="grid-container">
        <div v-for="(item, index) in section.items" :key="index" class="expertise-card">
          <div class="icon-box" :style="{ color: config.theme.primaryColor }">
            <component :is="getIcon(item.icon)" />
          </div>
          <div class="card-content">
            <h3>{{ item.title }}</h3>
            <p>{{ item.description }}</p>
            <a :href="`/${config.siteName}/services`" class="learn-more">
              LEARN MORE <span class="arrow">→</span>
            </a>
          </div>
        </div>
      </div>
    </div>
  </section>
</template>

<script setup>
import { Compass, Home, Wrench } from 'lucide-vue-next'

const { config } = useConfig()
defineProps({
  section: Object
})
const tenant = config.value.tenantId

const getIcon = (iconName) => {
  const icons = {
    Compass,
    Home,
    Wrench
  }
  return icons[iconName] || Home
}
</script>

<style scoped>
.expertise-grid {
  padding: 8rem 0;
  background: white;
}

.section-header {
  display: flex;
  align-items: flex-end;
  justify-content: space-between;
  margin-bottom: 5rem;
  gap: 3rem;
}

.header-left {
  flex: 1;
}

.header-right {
  flex: 1;
  padding-bottom: 0.8rem;
}

.eyebrow {
  display: block;
  font-size: 0.8rem;
  font-weight: 700;
  text-transform: uppercase;
  letter-spacing: 0.1em;
  margin-bottom: 1rem;
}

h2 {
  font-size: 3.5rem;
  line-height: 1.1;
  font-weight: 800;
  color: #0f172a;
}

.horizontal-divider {
  width: 100%;
  height: 1px;
  background: #e2e8f0;
}

.grid-container {
  display: grid;
  grid-template-columns: repeat(3, 1/3);
  /* fallback */
  grid-template-columns: repeat(3, 1fr);
  gap: 2px;
  background: #f1f5f9;
  border: 1px solid #f1f5f9;
}

.expertise-card {
  background: white;
  padding: 4rem 3rem;
  display: flex;
  flex-direction: column;
  gap: 2rem;
  transition: all 0.3s ease;
}

.expertise-card:hover {
  background: #f8fafc;
  transform: translateY(-5px);
  z-index: 2;
  box-shadow: 0 20px 25px -5px rgba(0, 0, 0, 0.1);
}

.icon-box {
  width: 48px;
  height: 48px;
}

.icon-box svg {
  width: 100%;
  height: 100%;
  stroke-width: 1.5;
}

.card-content h3 {
  font-size: 1.5rem;
  margin-bottom: 1rem;
  font-weight: 700;
}

.card-content p {
  color: #64748b;
  margin-bottom: 2rem;
  line-height: 1.6;
}

.learn-more {
  display: inline-flex;
  align-items: center;
  gap: 0.5rem;
  color: #0f172a;
  text-decoration: none;
  font-weight: 800;
  font-size: 0.8rem;
  text-transform: uppercase;
  letter-spacing: 0.05em;
  transition: gap 0.3s ease;
}

.learn-more:hover {
  gap: 1rem;
}

@media (max-width: 1024px) {
  .grid-container {
    grid-template-columns: 1fr;
  }

  .section-header {
    flex-direction: column;
    align-items: flex-start;
  }

  .header-right {
    display: none;
  }
}
</style>
