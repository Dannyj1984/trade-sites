<template>
  <section class="testimonial-struct fade-in">
    <div class="container">
      <div class="quote-icon" :style="{ color: config.theme.secondaryColor || '#E2F2FF' }">
        <svg viewBox="0 0 24 24" fill="currentColor">
          <path
            d="M14.017 21v-7.391c0-5.704 3.731-9.57 8.983-10.609l.995 2.151c-2.432.917-3.995 3.638-3.995 5.849h4v10h-9.983zm-14.017 0v-7.391c0-5.704 3.748-9.57 9-10.609l.996 2.151c-2.433.917-3.996 3.638-3.996 5.849h3.983v10h-9.834z" />
        </svg>
      </div>

      <blockquote class="quote-text">
        "{{ section.quote }}"
      </blockquote>

      <div class="author-info">
        <img :src="section.avatar" :alt="section.author" class="author-avatar" />
        <div class="author-details">
          <span class="author-name">{{ section.author }}</span>
          <span class="author-role">{{ section.role }}</span>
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
.testimonial-struct {
  padding: 5rem 0;
  background: #f8fafc;
  text-align: center;
}

.quote-icon {
  width: 60px;
  height: 60px;
  margin: 0 auto 3rem;
  opacity: 0.8;
}

.quote-text {
  font-size: 2.25rem;
  font-weight: 700;
  line-height: 1.4;
  color: #0f172a;
  max-width: 900px;
  margin: 0 auto 4rem;
  font-family: 'Outfit', sans-serif;
  font-style: italic;
  letter-spacing: -0.01em;
}

.author-info {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 1.5rem;
}

.author-avatar {
  width: 60px;
  height: 60px;
  border-radius: 50%;
  object-fit: cover;
}

.author-details {
  text-align: left;
  display: flex;
  flex-direction: column;
}

.author-name {
  font-weight: 800;
  font-size: 1.1rem;
  color: #0f172a;
}

.author-role {
  font-size: 0.9rem;
  color: #64748b;
  font-weight: 600;
  text-transform: uppercase;
  letter-spacing: 0.05em;
}

@media (max-width: 768px) {
  .quote-text {
    font-size: 1.5rem;
  }
}
</style>
