<template>
  <section class="services-hero section-padding">
    <div class="container relative">
      <div class="header-flex">
        <div class="title-side fade-in-left">
          <p class="badge uppercase tracking-widest text-[10px] font-extrabold mb-4" :style="{ color: config.theme.primaryColor }">
            {{ section.badge || 'CAPABILITY MATRIX' }}
          </p>
          <h1 class="hero-title font-black uppercase leading-none mb-8 text-gray-900">
            {{ section.titleMain || 'STRUCTURAL' }}<br>
            {{ section.titleHighlight || 'EXCELLENCE.' }}
          </h1>
          <div class="accent-line" :style="{ background: config.theme.primaryColor }"></div>
        </div>
        
        <div class="subtitle-side fade-in-right">
          <p class="hero-subtitle text-gray-500 text-sm leading-relaxed max-w-[300px]">
            {{ section.subtitle }}
          </p>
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
.services-hero {
  padding-top: 10rem;
  padding-bottom: 4rem;
}

.header-flex {
  display: flex;
  justify-content: space-between;
  align-items: flex-end;
  gap: 4rem;
}

.hero-title {
  font-size: 5rem;
  letter-spacing: -0.02em;
}

.accent-line {
  width: 120px;
  height: 4px;
}

.subtitle-side {
  padding-bottom: 1rem;
}

@media (max-width: 1024px) {
  .header-flex {
    flex-direction: column;
    align-items: flex-start;
  }
  .hero-title {
    font-size: 4rem;
  }
}

@media (max-width: 768px) {
  .hero-title {
    font-size: 3rem;
  }
}
</style>
