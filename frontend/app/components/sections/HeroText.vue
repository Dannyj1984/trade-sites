<template>
  <section class="hero-struct fade-in" :style="{ backgroundImage: `url(${section.image})` }">
    <div class="overlay">
      <div class="container">
        <div class="hero-content">
          <div class="badge-wrapper">
            <span class="badge" :style="{ color: section.badgeColour ?? config.theme.primaryColor }">{{ section.badge
              }}</span>
          </div>
          <h1 class="hero-title">
            {{ section.titleMain || 'PRECISION IN EVERY' }}
            <span :style="{ color: config.theme.primaryColor }">{{ section.titleHighlight || 'STRUCTURE.' }}</span>
          </h1>
          <p class="hero-subtitle">{{ section.subtitle }}</p>
          <div class="hero-actions">
            <NuxtLink :to="section.primaryCtaLink" class="btn btn-portfolio"
              :style="{ background: config.theme.primaryColor }">
              {{ section.primaryCta }}
            </NuxtLink>
            <NuxtLink :to="section.secondaryCtaLink" class="btn btn-services">
              {{ section.secondaryCta }}
            </NuxtLink>
          </div>
        </div>
      </div>
    </div>
    <div class="vertical-line"></div>
  </section>
</template>

<script setup>
const { config } = useConfig()
defineProps({
  section: Object
})
</script>

<style scoped>
.hero-struct {
  height: 100vh;
  min-height: 800px;
  background-size: cover;
  background-position: center;
  position: relative;
  display: flex;
  align-items: center;
  color: white;
}

.overlay {
  position: absolute;
  inset: 0;
  background: linear-gradient(to right, rgba(0, 0, 0, 0.7) 0%, rgba(0, 0, 0, 0.4) 50%, rgba(0, 0, 0, 0.2) 100%);
  display: flex;
  align-items: center;
}

.hero-content {
  max-width: 800px;
  position: relative;
  z-index: 2;
}

.badge-wrapper {
  margin-bottom: 2rem;
}

.badge {
  font-weight: 700;
  letter-spacing: 0.1em;
  font-size: 0.9rem;
  text-transform: uppercase;
  border-left: 3px solid currentColor;
  padding-left: 1rem;
}

.hero-title {
  font-size: 6rem;
  line-height: 0.9;
  font-weight: 900;
  margin-bottom: 2rem;
  font-family: 'Outfit', sans-serif;
  text-transform: uppercase;
}

.hero-subtitle {
  font-size: 1.25rem;
  color: rgba(255, 255, 255, 0.8);
  margin-bottom: 3rem;
  max-width: 600px;
  line-height: 1.6;
}

.hero-actions {
  display: flex;
  gap: 1.5rem;
}

.btn {
  padding: 1.25rem 2.5rem;
  font-size: 1rem;
  font-weight: 700;
  text-transform: uppercase;
  letter-spacing: 0.05em;
  border: none;
  cursor: pointer;
  transition: all 0.3s ease;
}

.btn-portfolio {
  color: white;
}

.btn-portfolio:hover {
  transform: translateY(-5px);
  filter: brightness(1.2);
}

.btn-services {
  background: rgba(226, 242, 255, 0.9);
  color: #0f172a;
}

.btn-services:hover {
  background: white;
  transform: translateY(-5px);
}

.vertical-line {
  position: absolute;
  right: 5%;
  top: 50%;
  transform: translateY(-50%);
  width: 2px;
  height: 200px;
  background: rgba(178, 59, 0, 0.4);
  /* Subtle primary color tint */
}

@media (max-width: 1024px) {
  .hero-title {
    font-size: 4rem;
  }
}

@media (max-width: 768px) {
  .hero-title {
    font-size: 3rem;
  }

  .hero-actions {
    flex-direction: column;
  }
}
</style>
