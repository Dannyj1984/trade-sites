<template>
  <section class="hero-image-section flex justify-center items-center fade-in bg-white"
    :style="{ backgroundColor: section.backgroundColor || '' }">
    <div class="container mx-auto px-6">
      <div class="flex justify-center w-full">
        <img v-if="section.image" :src="section.image" alt="Hero Image" class="hero-img" :style="{
          width: section.imageWidth || '100%',
          maxWidth: '100%',
          height: section.height || 'auto',
          objectFit: section.imageFit || 'cover'
        }" />
      </div>
    </div>
  </section>
</template>

<script setup>
defineProps({
  section: {
    type: Object,
    default: () => ({})
  }
})
</script>

<style scoped>
.hero-image-section {
  width: 100%;
  padding: 2.5rem 0;
  /* Standard vertical whitespace */
}

.hero-img {
  display: block;
}

@media (max-width: 768px) {
  .hero-image-section {
    padding: 1.5rem 0;
  }
}
</style>