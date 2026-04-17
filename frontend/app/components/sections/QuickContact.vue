<template>
  <section class="quick-contact fade-in">
    <div class="container">
      <div class="contact-box glass-card" :style="{ borderLeft: `6px solid ${config.theme.primaryColor}` }">
        <div class="content">
          <h3>{{ section.title || "Hurry, let's talk!" }}</h3>
          <p>{{ section.subtitle || 'Get a response within 24 hours.' }}</p>
        </div>
        <form class="quick-form" @submit.prevent="handleSubmit">
          <div class="contact-form">
            <input type="text" placeholder="Name" required />
            <input type="email" placeholder="Email Address" required />
            <button type="submit" class="btn btn-primary">Go</button>
          </div>
        </form>
      </div>
    </div>
  </section>
</template>

<script setup>
const { config } = useConfig()
defineProps({
  section: Object
})
const handleSubmit = () => {
  alert('Quick contact received!')
}
</script>

<style scoped>
.quick-contact {
  padding: 4rem 0;
}

.contact-box {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 3rem;
  background: white;
  gap: 2rem;
  flex-wrap: wrap;
}

.contact-form {
  display: flex;
  flex-direction: column;
  gap: 1rem;
  flex: 1;
  max-width: 500px;
}

h3 {
  font-size: 2rem;
  margin-bottom: 0.5rem;
}

p {
  color: var(--text-muted);
  font-size: 1.1rem;
}

.quick-form {
  display: flex;
  gap: 1rem;
  flex: 1;
  max-width: 500px;
}

input {
  flex: 1;
  padding: 1rem 1.5rem;
  border: 1px solid #e2e8f0;
  border-radius: 10px;
  background: var(--bg-soft);
  font-size: 1rem;
  outline: none;
  transition: border-color 0.3s;
}

input:focus {
  border-color: var(--primary);
}

.btn-primary {
  padding: 0.85rem 2.5rem;
}
</style>
