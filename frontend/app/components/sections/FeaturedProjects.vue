<template>
  <section class="featured-projects fade-in">
    <div class="container container-grid">
      <div class="project-info">
        <span class="eyebrow" :style="{ color: config.theme.primaryColor }">CASE STUDIES</span>
        <h2 class="title">{{ section.title }}</h2>
        <p class="description">{{ section.subtitle }}</p>
        <div class="btn-placeholder">
          <button class="btn btn-outline">{{ section.cta }}</button>
        </div>
      </div>
      
      <div class="project-grid">
        <div v-for="(project, index) in section.projects" :key="index" :class="`project-card item-${index}`">
          <img :src="project.image" :alt="project.alt" class="project-image" />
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
.featured-projects {
  padding: 8rem 0;
  background: white;
}

.container-grid {
  display: grid;
  grid-template-columns: 350px 1fr;
  gap: 4rem;
  align-items: center;
}

.eyebrow {
  display: block;
  font-size: 0.8rem;
  font-weight: 700;
  text-transform: uppercase;
  letter-spacing: 0.1em;
  margin-bottom: 1rem;
}

.title {
  font-size: 3.5rem;
  font-weight: 800;
  line-height: 1;
  margin-bottom: 2rem;
  font-family: 'Outfit', sans-serif;
  text-transform: uppercase;
  color: #0f172a;
}

.description {
  font-size: 1.1rem;
  color: #64748b;
  margin-bottom: 3rem;
  max-width: 300px;
}

.btn-outline {
  background: transparent;
  border: 1px solid #cbd5e1;
  color: #0f172a;
  padding: 1rem 2rem;
  font-weight: 700;
  text-transform: uppercase;
  font-size: 0.9rem;
  transition: all 0.3s ease;
}

.btn-outline:hover {
  background: #0f172a;
  color: white;
  border-color: #0f172a;
}

.project-grid {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 2rem;
}

.project-card {
  position: relative;
  overflow: hidden;
  box-shadow: 0 4px 6px -1px rgba(0, 0, 0, 0.1), 0 2px 4px -1px rgba(0, 0, 0, 0.06);
}

.project-image {
  width: 100%;
  height: 100%;
  object-fit: cover;
  display: block;
  aspect-ratio: 1 / 1;
  transition: transform 0.6s cubic-bezier(0.165, 0.84, 0.44, 1);
}

/* .item-1 {
  transform: translateY(2rem);
} */

.project-card:hover .project-image {
  transform: scale(1.05);
}

@media (max-width: 1024px) {
  .container-grid {
    grid-template-columns: 1fr;
    text-align: center;
  }
  .description {
    max-width: 100%;
    margin-left: auto;
    margin-right: auto;
  }
}

@media (max-width: 768px) {
  .project-grid {
    grid-template-columns: 1fr;
  }
  .title {
    font-size: 2.5rem;
  }
}
</style>
