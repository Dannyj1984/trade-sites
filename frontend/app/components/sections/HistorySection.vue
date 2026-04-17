<template>
  <section class="history-section container section-padding">
    <div class="grid">
      <div class="content-side fade-in-left">
        <span class="est" :style="{ color: config.theme.primaryColor }">{{ section.est || 'EST. 1984' }}</span>
        <h2 class="section-title text-uppercase">{{ section.title || 'OUR HISTORY' }}</h2>
        <div class="description" v-html="section.description"></div>
      </div>
      <div class="image-side fade-in-right">
        <div class="image-container">
          <img :src="section.image" :alt="section.title" class="monochrome">
          <div class="accent-line" :style="{ background: config.theme.primaryColor }"></div>
        </div>
      </div>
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
.history-section {
  padding: 8rem 2rem;
}

.grid {
  display: grid;
  grid-template-columns: 1fr 1.2fr;
  gap: 6rem;
  align-items: center;
}

.est {
  display: block;
  font-weight: 700;
  letter-spacing: 0.15em;
  margin-bottom: 1rem;
  font-size: 0.8rem;
}

.section-title {
  font-size: 3rem;
  font-weight: 900;
  margin-bottom: 2.5rem;
  letter-spacing: -0.02em;
}

.description {
  font-size: 1.1rem;
  line-height: 1.8;
  color: #4b5563;
  max-width: 500px;
}

.description :deep(p) {
  margin-bottom: 1.5rem;
}

.image-side {
  position: relative;
}

.image-container {
  position: relative;
  width: 100%;
}

.monochrome {
  width: 100%;
  height: auto;
  filter: grayscale(100%) contrast(1.1);
  display: block;
}

.accent-line {
  position: absolute;
  top: 50%;
  left: -3rem;
  transform: translateY(-50%);
  width: 3px;
  height: 150px;
}

@media (max-width: 1024px) {
  .grid {
    grid-template-columns: 1fr;
    gap: 4rem;
  }
  
  .accent-line {
    display: none;
  }
}
</style>
