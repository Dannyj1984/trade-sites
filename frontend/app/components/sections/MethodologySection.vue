<template>
  <section class="methodology-section section-padding py-24"
    :style="{ backgroundColor: config.theme.secondaryColor || '#E2F2FF' }">
    <div class="container flex-row items-center justify-between gap-12">
      <div class="methodology-content max-w-[600px] fade-in-left">
        <h2 class="section-title text-5xl font-black mb-16 uppercase tracking-tight text-gray-900 leading-none">
          {{ section.title1 }} <br> {{ section.title2 }}
        </h2>

        <div class="steps flex flex-col gap-12">
          <div v-for="(step, index) in section.steps" :key="index" class="step-item flex gap-8">
            <span class="step-num text-3xl font-black italic opacity-30" :style="{ color: config.theme.primaryColor }">
              0{{ index + 1 }}
            </span>
            <div class="step-info">
              <h3 class="step-title font-bold mb-2 uppercase tracking-wide">{{ step.title }}</h3>
              <p class="step-description text-sm text-gray-500 leading-relaxed max-w-[400px]">
                {{ step.description }}
              </p>
            </div>
          </div>
        </div>
      </div>

      <div class="methodology-image-side relative fade-in-right">
        <div class="image-wrapper shadow-2xl">
          <img :src="section.image" alt="Technical Drawing" class="technical-drawing object-cover">
          <div class="overlay-mesh"></div>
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
.methodology-section {
  padding: 10rem 2rem;
  overflow: hidden;
}

.flex-row {
  display: flex;
  align-items: center;
  justify-content: space-between;
}

.methodology-image-side {
  width: 50%;
  transform: translateX(10%);
}

.technical-drawing {
  width: 100%;
  height: 600px;
  filter: grayscale(100%) brightness(0.9) contrast(1.1);
  display: block;
}

.overlay-mesh {
  position: absolute;
  inset: 0;
  background: linear-gradient(135deg, rgba(178, 59, 0, 0.1) 0%, transparent 100%);
  /* Subtle primary color tint */
}

@media (max-width: 1024px) {
  .flex-row {
    flex-direction: column;
    align-items: flex-start;
  }

  .methodology-image-side {
    width: 100%;
    transform: none;
    margin-top: 4rem;
  }

  .technical-drawing {
    height: 400px;
  }
}

@media (max-width: 768px) {
  .section-title {
    font-size: 3rem;
  }
}
</style>
