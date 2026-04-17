<template>
  <section class="hero-portfolio">
    <div class="container relative">
      <div class="vertical-line" :style="{ background: config.theme.primaryColor }"></div>

      <div class="hero-content fade-in-up">
        <p class="index-label uppercase tracking-widest text-xs font-bold text-gray-500 mb-8">
          {{ section.label || 'PORTFOLIO // INDEX' }}
        </p>

        <h1 v-if="!section.text" class="hero-title font-black leading-none mb-12">
          Engineering
          <span class="italic font-light" :style="{ color: config.theme.primaryColor }">
            Excellence
          </span>
          <br>
          through structural
          <br>
          integrity.
        </h1>
        <h1 v-else class="hero-title font-black leading-none mb-12">
          {{ section.text }}
        </h1>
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
.hero-portfolio {
  padding-top: 6rem;
  padding-bottom: 3rem;
  background-color: white;
}

.relative {
  position: relative;
  padding-left: 4rem;
}

.vertical-line {
  position: absolute;
  left: 0;
  top: 0;
  bottom: 0;
  width: 1px;
  opacity: 0.3;
}

.hero-title {
  font-size: 6.5rem;
  letter-spacing: -0.04em;
  color: #0f172a;
  max-width: 1000px;
}

@media (max-width: 1280px) {
  .hero-title {
    font-size: 5rem;
  }
}

@media (max-width: 768px) {
  .hero-title {
    font-size: 3.5rem;
  }

  .relative {
    padding-left: 2rem;
  }
}

@media (max-width: 480px) {
  .hero-title {
    font-size: 2.75rem;
  }
}
</style>
