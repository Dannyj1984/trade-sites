<template>
  <section class="info-grid fade-in">
    <div class="container">
      <h2 v-if="section.title">{{ section.title }}</h2>
      <div class="grid">
        <div v-for="(item, index) in section.items" :key="index" class="grid-item card-shadow">
          <div class="icon-circle" :style="{ background: config.theme.primaryColor }">
            {{ item.icon || '★' }}
          </div>
          <h3>{{ item.title }}</h3>
          <p>{{ item.desc }}</p>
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
.info-grid { padding: 8rem 0; background: #fafafa; }
h2 { text-align: center; font-size: 3.5rem; margin-bottom: 6rem; color: #1e293b; }
.grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(350px, 1fr));
  gap: 3rem;
  max-width: 1200px;
  margin: 0 auto;
  padding: 0 2rem;
}
.grid-item {
  background: white;
  padding: 4rem 3rem;
  text-align: center;
  border-radius: 20px;
  box-shadow: 0 10px 30px -10px rgba(0,0,0,0.1);
  transition: transform 0.3s ease;
}
.grid-item:hover { transform: translateY(-10px); }
.icon-circle {
  width: 70px;
  height: 70px;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  color: white;
  font-size: 2rem;
  margin: 0 auto 2.5rem;
}
h3 { margin-bottom: 1.5rem; font-size: 2rem; color: #1e293b; }
p { color: #64748b; line-height: 1.8; font-size: 1.15rem; }
</style>
