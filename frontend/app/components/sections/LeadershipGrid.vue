<template>
  <section class="leadership-section section-padding container">
    <div class="header">
      <p class="subtitle text-uppercase" :style="{ color: config.theme.primaryColor }">{{ section.subtitle || 'THE MINDS BEHIND THE STEEL' }}</p>
      <div class="row items-center justify-between">
        <h2 class="section-title text-uppercase">{{ section.title || 'MEET THE LEADERSHIP' }}</h2>
        <p class="header-description">{{ section.headerDescription }}</p>
      </div>
    </div>
    <div class="leadership-grid">
      <div v-for="(person, index) in section.people" :key="index" class="person-card fade-in-up" :style="{ transitionDelay: (index * 0.1) + 's' }">
        <div class="image-wrapper">
          <img :src="person.image" :alt="person.name" class="monochrome">
          <div class="overlay"></div>
        </div>
        <div class="info">
          <h3 class="name text-uppercase">{{ person.name }}</h3>
          <p class="role text-uppercase" :style="{ color: config.theme.primaryColor }">{{ person.role }}</p>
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
.leadership-section {
  padding: 10rem 2rem;
}

.header {
  margin-bottom: 6rem;
}

.subtitle {
  font-weight: 700;
  letter-spacing: 0.15em;
  font-size: 0.8rem;
  margin-bottom: 1.5rem;
}

.section-title {
  font-size: 3.5rem;
  font-weight: 900;
}

.header-description {
  max-width: 350px;
  font-size: 0.9rem;
  line-height: 1.6;
  color: #64748b;
  text-align: right;
}

.leadership-grid {
  display: grid;
  grid-template-columns: repeat(4, 1fr);
  gap: 1.5rem;
}

.person-card {
  transition: all 0.4s ease;
}

.image-wrapper {
  position: relative;
  overflow: hidden;
  margin-bottom: 1.5rem;
}

.image-wrapper img {
  width: 100%;
  aspect-ratio: 1;
  object-fit: cover;
  filter: grayscale(100%) contrast(1.1);
  transition: all 0.6s cubic-bezier(0.4, 0, 0.2, 1);
}

.person-card:hover .image-wrapper img {
  filter: grayscale(0%) contrast(1);
  transform: scale(1.05);
}

.overlay {
  position: absolute;
  inset: 0;
  background: linear-gradient(to top, rgba(0,0,0,0.3) 0%, transparent 40%);
  opacity: 0;
  transition: opacity 0.4s ease;
}

.person-card:hover .overlay {
  opacity: 1;
}

.info {
  display: flex;
  flex-direction: column;
  gap: 0.25rem;
}

.name {
  font-size: 1.25rem;
  font-weight: 800;
}

.role {
  font-size: 0.75rem;
  font-weight: 700;
  letter-spacing: 0.1em;
}

@media (max-width: 1024px) {
  .leadership-grid {
    grid-template-columns: repeat(2, 1fr);
    gap: 2rem;
  }
}

@media (max-width: 768px) {
  .header-description {
    text-align: left;
    max-width: 100%;
  }
  
  .section-title {
    font-size: 2.5rem;
  }
}

@media (max-width: 480px) {
  .leadership-grid {
    grid-template-columns: 1fr;
  }
}
</style>
