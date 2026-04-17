<template>
  <section class="google-reviews fade-in">
    <div class="container google-reviews-container">
      <div class="header">
        <h2>What Our Clients Say</h2>
        <div class="google-badge">
          <span class="rating">4.9</span>
          <div class="stars">★★★★★</div>
          <span class="source">Google Reviews</span>
        </div>
      </div>

      <div class="reviews-grid" :class="{ 'is-grid': section.layout === 'Grid' }">
        <div v-for="(review, index) in section.reviews" :key="index" class="review-card glass-card">
          <div class="reviewer">
            <div class="avatar" :style="{ background: config.theme.primaryColor }">
              {{ review.author[0] }}
            </div>
            <div>
              <div class="name">{{ review.author }}</div>
              <div class="date">{{ review.relativeTime }}</div>
            </div>
          </div>
          <div class="stars-mini">★★★★★</div>
          <p class="text">"{{ review.text }}"</p>
        </div>
      </div>

      <div class="cta">
        <button class="btn btn-primary">Write a Review</button>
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
.google-reviews {
  padding: 8rem 0;
  background: var(--bg-soft);
}

.header {
  text-align: center;
  margin-bottom: 4rem;
}

h2 {
  font-size: 3rem;
  margin-bottom: 1rem;
}

.google-badge {
  display: inline-flex;
  align-items: center;
  gap: 0.75rem;
  background: white;
  padding: 0.5rem 1.5rem;
  border-radius: 50px;
  box-shadow: var(--shadow);
}

.rating {
  font-weight: 800;
  font-size: 1.25rem;
}

.stars {
  color: #f59e0b;
}

.source {
  font-size: 0.9rem;
  font-weight: 600;
  opacity: 0.7;
}

.reviews-grid {
  display: flex;
  flex-direction: column;
  gap: 2rem;
  max-width: 800px;
  margin: 0 auto;
}

.reviews-grid.is-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(320px, 1fr));
  max-width: 1200px;
}

.review-card {
  padding: 2.5rem;
  transition: transform 0.3s ease;
}

.review-card:hover {
  transform: translateY(-10px);
}

.reviewer {
  display: flex;
  align-items: center;
  gap: 1rem;
  margin-bottom: 1.5rem;
}

.avatar {
  width: 48px;
  height: 48px;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  color: white;
  font-weight: bold;
  font-size: 1.2rem;
}

.name {
  font-weight: 700;
  font-size: 1.1rem;
}

.date {
  font-size: 0.85rem;
  opacity: 0.6;
}

.stars-mini {
  color: #f59e0b;
  margin-bottom: 1rem;
  letter-spacing: 2px;
}

.text {
  font-style: italic;
  color: var(--text-muted);
  line-height: 1.6;
}

.cta {
  text-align: center;
  margin-top: 4rem;
}
</style>
