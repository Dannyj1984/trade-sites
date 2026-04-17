<template>
  <section class="flexible-grid fade-in">
    <div class="container grid-layout" :class="section.layoutClass">
      <div 
        v-for="(card, index) in section.cards" 
        :key="index" 
        class="flex-card"
        :class="[card.className, { 'dark': card.theme === 'Dark' }]"
        :style="card.theme === 'Dark' ? { background: config.theme.primaryColor, color: 'white' } : {}"
      >
        <div v-if="card.icon" class="card-icon">{{ card.icon }}</div>
        <h3 v-if="card.title">{{ card.title }}</h3>
        <p v-if="card.text">{{ card.text }}</p>
        
        <ul v-if="card.list" class="card-list">
          <li v-for="item in card.list" :key="item">
            <span class="check">✔</span> {{ item }}
          </li>
        </ul>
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
.flexible-grid {
  padding: 6rem 0;
  background: #f1f5f9;
}

.grid-layout {
  display: grid;
  grid-template-columns: repeat(12, 1fr);
  gap: 2rem;
}

.flex-card {
  padding: 3rem;
  background: white;
  border-radius: 20px;
  box-shadow: 0 10px 25px -5px rgba(0,0,0,0.05);
  display: flex;
  flex-direction: column;
  justify-content: center;
}

.flex-card.col-8 { grid-column: span 8; }
.flex-card.col-6 { grid-column: span 6; }
.flex-card.col-4 { grid-column: span 4; }
.flex-card.row-2 { grid-row: span 2; }

.flex-card.dark {
  box-shadow: none;
}

.card-icon {
  font-size: 2rem;
  margin-bottom: 1.5rem;
}

h3 {
  font-size: 1.8rem;
  margin-bottom: 1.5rem;
}

p {
  line-height: 1.7;
  color: #64748b;
  font-size: 1.1rem;
}

.dark p {
  color: rgba(255,255,255,0.9);
}

.card-list {
  list-style: none;
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 1.5rem;
  margin-top: 2rem;
}

.card-list li {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  font-weight: 500;
  color: #334155;
}

.check {
  color: var(--primary);
  font-weight: bold;
}

@media (max-width: 968px) {
  .grid-layout {
    grid-template-columns: 1fr;
  }
  .flex-card {
    grid-column: span 1 !important;
  }
  .card-list {
    grid-template-columns: 1fr;
  }
}
</style>
