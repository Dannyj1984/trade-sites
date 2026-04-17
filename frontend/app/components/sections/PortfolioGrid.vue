<template>
  <section class="portfolio-grid-section section-padding">
    <div class="container container-grid">
      <!-- Category Filter -->
      <div class="filter-bar border-t border-b border-gray-100 py-6 mb-16 overflow-x-auto">
        <div class="flex gap-12">
          <button 
            v-for="cat in categories" 
            :key="cat"
            class="filter-btn text-xs font-bold tracking-widest uppercase transition-all"
            :class="[activeCategory === cat ? 'active' : 'text-gray-400 hover:text-gray-900']"
            @click="activeCategory = cat"
          >
            {{ cat }}
          </button>
        </div>
      </div>

      <!-- Projects Grid -->
      <div class="projects-masonry">
        <div 
          v-for="(project, index) in filteredProjects" 
          :key="index" 
          class="project-card fade-in-up"
          :class="`index-${index % 4}`"
        >
          <div class="image-wrapper shadow-xl mb-6">
            <img :src="project.image" :alt="project.title" class="project-img object-cover">
          </div>
          <div class="project-info">
            <span class="category text-[10px] font-bold tracking-widest uppercase text-gray-400 block mb-2">
              PROJECT 0{{ index + 1 }} // {{ project.category }}
            </span>
            <h3 class="name text-2xl font-black mb-1 uppercase tracking-tight text-gray-900">{{ project.title }}</h3>
            <p class="location text-sm text-gray-500">{{ project.location }}</p>
          </div>
        </div>
      </div>
    </div>
  </section>
</template>

<script setup>
const { config } = useConfig()
const props = defineProps({
  section: Object
})

const activeCategory = ref('ALL WORKS')
const categories = ['ALL WORKS', 'COMMERCIAL', 'RESIDENTIAL', 'RENOVATIONS', 'INDUSTRIAL']

const filteredProjects = computed(() => {
  if (activeCategory.value === 'ALL WORKS') return props.section.projects
  return props.section.projects.filter(p => p.category.toUpperCase() === activeCategory.value)
})
</script>

<style scoped>
.portfolio-grid-section {
  padding: 4rem 2rem 10rem;
}

.container-grid {
  max-width: 1400px;
}

.filter-btn {
  position: relative;
  border: none;
  background: transparent;
  padding: 0.5rem 0;
  cursor: pointer;
}

.filter-btn.active {
  color: #B23B00; /* Primary color */
  border-bottom: 2px solid currentColor;
}

.projects-masonry {
  display: grid;
  grid-template-columns: repeat(2, 1fr);
  gap: 6rem 4rem;
}

.project-card {
  transition: all 0.5s ease;
}

/* Creating that unbalanced/staggered layout */
.index-1, .index-3 {
  transform: translateY(12rem);
}

.image-wrapper {
  overflow: hidden;
  height: 500px;
}

.project-img {
  width: 100%;
  height: 100%;
  display: block;
  transition: transform 0.8s cubic-bezier(0.165, 0.84, 0.44, 1);
}

.project-card:hover .project-img {
  transform: scale(1.05);
}

@media (max-width: 1024px) {
  .projects-masonry {
    grid-template-columns: 1fr;
    gap: 4rem;
  }
  .index-1, .index-3 {
    transform: none;
  }
  .image-wrapper {
    height: 400px;
  }
}

@media (max-width: 768px) {
  .image-wrapper {
    height: 300px;
  }
}
</style>
