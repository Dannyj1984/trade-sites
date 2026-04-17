<template>
  <section class="portfolio-cta-section section-padding"
    :style="{ backgroundColor: config.theme.secondaryColor || '#E2F2FF' }">
    <div class="container flex items-center justify-between py-12 gap-8">
      <div class="cta-content max-w-[600px]">
        <h2 class="cta-title text-5xl font-black mb-6 uppercase tracking-tight text-gray-900 leading-none">
          {{ section.title }}
        </h2>
        <p class="cta-description text-gray-500 text-lg">
          {{ section.description }}
        </p>
      </div>

      <div class="cta-actions flex flex-col gap-4 min-w-[300px]">
        <NuxtLink v-if="section.ctaLink" :to="section.ctaLink"
          class="btn btn-primary bg-primary text-white font-bold py-4 uppercase tracking-wider text-sm shadow-xl"
          :style="{ backgroundColor: config.theme.primaryColor }">
          {{ section.ctaText }}
        </NuxtLink>
        <NuxtLink v-if="section.ctaTwoLink" :to="section.ctaTwoLink"
          class="btn btn-minimal uppercase tracking-widest text-[10px] font-bold text-gray-400 hover:text-gray-900 border-b border-transparent hover:border-gray-900 self-start pb-2 transition-all">
          {{ section.ctaTwoText }}
        </NuxtLink>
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
.portfolio-cta-section {
  padding: 10rem 2rem;
}

.cta-title {
  font-size: 4rem;
  letter-spacing: -0.04em;
}

@media (max-width: 1024px) {
  .flex {
    flex-direction: column;
    text-align: left;
  }

  .cta-title {
    font-size: 3rem;
  }
}

@media (max-width: 768px) {
  .cta-title {
    font-size: 2.5rem;
  }
}
</style>
