<template>
  <section class="hero fade-in" :class="{ 'theme-dark': section.theme === 'Dark' }"
    :style="{ backgroundImage: `url(${section.image})` }">
    <div class="overlay">
      <div class="content" :class="{ 'glass-card': section.theme !== 'Dark' }">
        <span v-if="section.badge" class="badge" :style="{ background: config.theme.primaryColor, color: 'white' }">{{
          section.badge
        }}</span>
        <h1>{{ section.title }}</h1>
        <p>{{ section.subtitle }}</p>
        <div v-if="section.cta" class="actions">
          <button class="btn btn-primary" :style="{ background: config.theme.primaryColor }">{{ section.cta }}</button>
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
.hero.theme-dark {
  color: white;
}

.hero.theme-dark .overlay {
  background: rgba(0, 0, 0, 0.6);
}

.hero.theme-dark h1 {
  color: white;
}

.hero.theme-dark p {
  color: rgba(255, 255, 255, 0.9);
}

.content {
  /* max-width: 900px; */
  padding: 4rem;
  text-align: center;
}

.content.glass-card {
  padding: 4rem;
}

.badge {
  display: inline-block;
  color: white;
  padding: 0.25rem 1rem;
  border-radius: 50px;
  font-size: 0.8rem;
  font-weight: 700;
  text-transform: uppercase;
  margin-bottom: 2rem;
}

h1 {
  font-size: 4.5rem;
  line-height: 1;
  margin-bottom: 2rem;
  color: #0f172a;
}

p {
  font-size: 1.5rem;
  color: #475569;
  margin-bottom: 3rem;
  max-width: 700px;
  margin-left: auto;
  margin-right: auto;
}

.actions {
  display: flex;
  gap: 1rem;
  justify-content: center;
}

.btn-secondary {
  background: rgba(0, 0, 0, 0.05);
  color: #1e293b;
}
</style>
