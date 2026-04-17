<template>
  <section class="text-block-section fade-in" :style="{ backgroundColor: section.backgroundColor || 'transparent' }">
    <div class="container mx-auto px-6 py-4">
      <div class="text-content"
        :class="[`text-align-${(section.alignment || 'Center').toLowerCase()}`, `text-size-${(section.fontSize || 'Large').toLowerCase()}`]"
        :style="{ color: section.textColor || 'var(--text-main)' }">
        <p v-if="section.content">{{ section.content }}</p>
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
.text-block-section {
  width: 100%;
}

.text-content {
  max-width: 900px;
  margin: 0 auto;
  line-height: 1.4;
  font-family: var(--font-family, 'Outfit', sans-serif);
}

/* Alignments */
.text-align-center {
  text-align: center;
}

.text-align-left {
  text-align: left;
  margin-left: 0;
}

.text-align-right {
  text-align: right;
  margin-right: 0;
}

/* Font Sizes */
.text-size-medium {
  font-size: 1.5rem;
}

.text-size-large {
  font-size: 2.5rem;
  font-weight: 500;
}

.text-size-xl {
  font-size: 3.5rem;
  font-weight: 600;
  line-height: 1.2;
}

@media (max-width: 768px) {
  .text-size-medium {
    font-size: 1.25rem;
  }

  .text-size-large {
    font-size: 1.75rem;
  }

  .text-size-xl {
    font-size: 2.25rem;
  }
}
</style>
