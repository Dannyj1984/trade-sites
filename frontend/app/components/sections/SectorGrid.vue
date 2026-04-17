<template>
  <section class="sector-grid-section section-padding">
    <div class="container masonry-grid">
      <div v-for="(sector, index) in section.sectors" :key="index"
        :class="['sector-card', sector.displayClass, 'fade-in-up']" :style="getClass(sector, config)">
        <!-- Dynamic Icon or Image -->
        <template v-if="sector.icon">
          <div class="icon-top mb-12">
            <component :is="getIcon(sector.icon)" :size="32" :style="{ color: config.theme.primaryColor }"
              stroke-width="1.5" />
          </div>
        </template>
        <template v-else-if="sector.image">
          <div class="image-wrapper mb-8" :class="{ 'aspect-video': sector.displayClass === 'image-text-alt' }">
            <img :src="sector.image" :alt="sector.title" class="monochrome">
          </div>
        </template>

        <div class="info">
          <span class="sector-num text-[10px] font-bold block mb-4 uppercase"
            :class="sector.displayClass === 'dark-block' ? 'text-gray-600' : 'text-gray-400'">
            SECTOR 0{{ index + 1 }}
          </span>
          <h3 class="sector-title text-3xl font-black mb-6 uppercase tracking-tight"
            :class="sector.displayClass === 'dark-block' ? 'text-white' : 'text-gray-900'">
            {{ sector.title }}
          </h3>
          <p class="sector-description text-sm leading-relaxed mb-10"
            :class="sector.displayClass === 'dark-block' ? 'text-gray-400' : 'text-gray-500'"
            :style="index === 0 ? 'max-w-[400px]' : ''">
            {{ sector.description }}
          </p>
          <a href="#"
            class="link-btn uppercase text-[10px] font-black tracking-widest hover:translate-x-2 transition-transform inline-block"
            :style="{ color: config.theme.primaryColor }">
            {{ sector.ctaText || 'LEARN MORE' }} →
          </a>
        </div>
      </div>
    </div>
  </section>
</template>

<script setup>
import { Building2, Settings2, Compass, Home, Wrench } from 'lucide-vue-next'
const { config } = useConfig()
defineProps({
  section: Object
})

const getClass = (sector, config) => {
  if (sector.displayClass === 'bg-block') {
    return { backgroundColor: config.theme.secondaryColor || '#E2F2FF' }
  }
  if (sector.displayClass === 'dark-block') {
    return { color: config.theme.secondaryColor || '#E2F2FF' }
  }
  return {}
}

const getIcon = (name) => {
  const icons = { Building2, Settings2, Compass, Home, Wrench }
  return icons[name] || Building2
}
</script>

<style scoped>
.sector-grid-section {
  padding: 4rem 2rem 10rem;
}

.masonry-grid {
  display: grid;
  grid-template-columns: 1.2fr 0.8fr;
  grid-template-rows: auto auto;
  gap: 2rem;
  max-width: 1300px;
}

.sector-card {
  padding: 4rem;
  background: white;
  transition: all 0.4s ease;
}

.sector-card.bg-block {
  grid-column: 2;
  grid-row: 1 / 3;
  display: flex;
  flex-direction: column;
}

.sector-card.dark-block {
  background: #0f172a;
  color: white;
}

.sector-card.image-text {
  background: white;
}

.sector-card.image-text-alt {
  display: flex;
  flex-direction: column-reverse;
}

.image-wrapper img {
  width: 100%;
  height: 400px;
  object-fit: cover;
  filter: grayscale(100%) contrast(1.1);
}

.image-text-alt .image-wrapper {
  margin-top: 4rem;
  margin-bottom: 0;
}

@media (max-width: 1024px) {
  .masonry-grid {
    grid-template-columns: 1fr;
    grid-template-rows: auto;
  }

  .sector-card.bg-block {
    grid-column: 1;
    grid-row: auto;
  }
}

@media (max-width: 768px) {
  .sector-card {
    padding: 2rem;
  }

  .sector-title {
    font-size: 2rem;
  }
}
</style>
