<template>
  <section class="carousel-section py-20 overflow-hidden bg-bg-soft dark:bg-gray-900 fade-in">
    <div class="container mx-auto px-6">
      <!-- Title/Sub Optional -->
      <div v-if="section.title" class="text-center mb-12">
        <h2 class="text-3xl md:text-5xl font-heading mb-4">{{ section.title }}</h2>
        <p v-if="section.subtitle" class="text-text-muted max-w-2xl mx-auto">{{ section.subtitle }}</p>
      </div>

      <div class="relative flex items-center justify-center h-[300px] md:h-[500px]">
        <!-- Previous Image (on the Right per user request) -->
        <div 
          v-if="items.length > 1"
          class="absolute right-0 md:right-[10%] w-[200px] md:w-[400px] aspect-video transition-all duration-700 ease-in-out cursor-pointer opacity-40 scale-75 z-0 blur-[2px]"
          @click="prev"
        >
          <img :src="items[prevIndex].image" class="w-full h-full object-cover rounded-xl shadow-lg" />
        </div>

        <!-- Next Image (on the Left per user request) -->
        <div 
          v-if="items.length > 2"
          class="absolute left-0 md:left-[10%] w-[200px] md:w-[400px] aspect-video transition-all duration-700 ease-in-out cursor-pointer opacity-40 scale-75 z-0 blur-[2px]"
          @click="next"
        >
          <img :src="items[nextIndex].image" class="w-full h-full object-cover rounded-xl shadow-lg" />
        </div>

        <!-- Current Image (Center) -->
        <div class="relative w-[300px] md:w-[600px] aspect-video transition-all duration-700 ease-in-out z-20 shadow-premium group">
          <img 
            v-if="items[currentIndex]"
            :src="items[currentIndex].image" 
            class="w-full h-full object-cover rounded-xl border-4 border-white dark:border-gray-800" 
          />
          
          <!-- Navigation Arrows -->
          <button 
            @click="next" 
            class="absolute left-4 top-1/2 -translate-y-1/2 bg-white/80 dark:bg-black/50 p-3 rounded-full shadow-lg opacity-0 group-hover:opacity-100 transition-opacity z-30"
            title="Next"
          >
            <span class="text-2xl">←</span>
          </button>
          <button 
            @click="prev" 
            class="absolute right-4 top-1/2 -translate-y-1/2 bg-white/80 dark:bg-black/50 p-3 rounded-full shadow-lg opacity-0 group-hover:opacity-100 transition-opacity z-30"
            title="Previous"
          >
            <span class="text-2xl">→</span>
          </button>
        </div>
      </div>

      <!-- Indicators -->
      <div class="flex justify-center gap-2 mt-12">
        <button 
          v-for="(_, index) in items" 
          :key="index"
          @click="currentIndex = index"
          class="w-3 h-3 rounded-full transition-all duration-300"
          :class="index === currentIndex ? 'bg-primary w-8' : 'bg-gray-300 dark:bg-gray-700'"
        ></button>
      </div>
    </div>
  </section>
</template>

<script setup>
const props = defineProps({
  section: {
    type: Object,
    default: () => ({ items: [] })
  }
})

const currentIndex = ref(0)
const items = computed(() => props.section.items || [])

const nextIndex = computed(() => (currentIndex.value + 1) % items.value.length)
const prevIndex = computed(() => (currentIndex.value - 1 + items.value.length) % items.value.length)

const next = () => {
  currentIndex.value = nextIndex.value
}

const prev = () => {
  currentIndex.value = prevIndex.value
}
</script>

<style scoped>
.shadow-premium {
  box-shadow: 0 25px 50px -12px rgba(0, 0, 0, 0.25);
}
</style>
