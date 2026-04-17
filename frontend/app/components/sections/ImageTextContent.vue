<template>
  <section class="py-16 md:py-24 bg-white overflow-hidden">
    <div class="container mx-auto px-6">
      <div 
        class="flex flex-col-reverse items-center gap-12 lg:gap-20"
        :class="layout === 'Image Left' ? 'md:flex-row-reverse' : 'md:flex-row'"
      >
        <!-- Text Column -->
        <div class="w-full md:w-1/2 space-y-6">
          <h2 v-if="title" class="text-4xl md:text-5xl font-script text-slate-800 leading-tight">
            {{ title }}
          </h2>
          <div v-if="content" class="text-lg text-slate-600 leading-relaxed whitespace-pre-line">
            {{ content }}
          </div>
          <div v-if="ctaLabel" class="pt-4">
            <a 
              v-if="ctaLink"
              :href="ctaLink"
              class="inline-block bg-slate-950 text-white px-8 py-3.5 rounded-full font-bold text-sm tracking-wide hover:bg-slate-800 transition-colors shadow-lg shadow-slate-200"
            >
              {{ ctaLabel }}
            </a>
          </div>
        </div>

        <!-- Image Column -->
        <div class="w-full md:w-1/2">
          <div class="relative group">
            <!-- Decorative Background Element -->
            <div class="absolute -inset-4 bg-slate-50 rounded-3xl -z-10 transform group-hover:scale-105 transition-transform duration-500"></div>
            
            <!-- Main Image Card -->
            <div class="aspect-square bg-white rounded-2xl shadow-2xl shadow-slate-200 border border-slate-100 p-4 md:p-8 flex items-center justify-center overflow-hidden">
              <img 
                v-if="image"
                :src="image" 
                class="max-w-full max-height-full object-contain transition-transform duration-700 group-hover:scale-110" 
                :alt="title"
              />
              <div v-else class="w-full h-full bg-slate-50 rounded-lg flex items-center justify-center text-slate-300">
                <span class="text-sm font-medium">Select Image...</span>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  </section>
</template>

<script setup>
defineProps({
  title: String,
  content: String,
  ctaLabel: String,
  ctaLink: String,
  image: String,
  layout: {
    type: String,
    default: 'Image Right'
  }
})
</script>

<style scoped>
@import url('https://fonts.googleapis.com/css2?family=Dancing+Script:wght@700&display=swap');

.font-script {
  font-family: 'Dancing Script', cursive;
}
</style>
