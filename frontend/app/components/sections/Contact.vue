<template>
  <section class="contact-struct fade-in">
    <div class="container grid-container">
      <div class="contact-info">
        <h2 class="title">{{ section.title }}</h2>
        <p class="subtitle">{{ section.subtitle }}</p>

        <div class="contact-details">
          <div class="detail-item">
            <div class="icon-circle" :style="{ backgroundColor: config.theme.secondaryColor }">
              <MapPin :style="{ color: config.theme.primaryColor }" :size="20" />
            </div>
            <div class="detail-text">
              <span class="label">OUR STUDIO</span>
              <p>{{ section.office.address }}</p>
            </div>
          </div>

          <div class="detail-item">
            <div class="icon-circle" :style="{ backgroundColor: config.theme.secondaryColor }">
              <Phone :style="{ color: config.theme.primaryColor }" :size="20" />
            </div>
            <div class="detail-text">
              <span class="label">DIRECT LINE</span>
              <a :href="'tel:' + section.office.phone">{{ section.office.phone }}</a>
            </div>
          </div>

          <div class="detail-item">
            <div class="icon-circle" :style="{ backgroundColor: config.theme.secondaryColor }">
              <Mail :style="{ color: config.theme.primaryColor }" :size="20" />
            </div>
            <div class="detail-text">
              <span class="label">EMAIL</span>
              <a :href="'mailto:' + section.office.email">{{ section.office.email }}</a>
            </div>
          </div>
        </div>
      </div>

      <div class="contact-form-wrapper" :style="{ backgroundColor: config.theme.secondaryColor }">
        <form class="contact-form" @submit.prevent="handleSubmit">
          <div class="form-row">
            <div class="form-group">
              <label>FULL NAME</label>
              <input v-model="form.name" type="text" placeholder="John Doe" required />
            </div>
            <div class="form-group">
              <label>EMAIL ADDRESS</label>
              <input v-model="form.email" type="email" placeholder="john@example.com" required />
            </div>
          </div>

          <!-- Optional dropdown -->
          <div v-if="section.form?.showDropdown" class="form-group">
            <label>{{ section.form.dropdownLabel || 'SELECT AN OPTION' }}</label>
            <select v-model="form.dropdown">
              <option value="" disabled>— Please select —</option>
              <option v-for="(opt, i) in section.form.dropdownOptions" :key="i" :value="opt.value || opt">{{ opt.label
                || opt }}</option>
            </select>
          </div>

          <div class="form-group">
            <label>MESSAGE</label>
            <textarea v-model="form.message" rows="4" placeholder="Tell us about your next project..."></textarea>
          </div>

          <!-- Consent checkbox -->
          <div class="form-group consent-group">
            <label class="consent-label">
              <input type="checkbox" v-model="form.consent" class="consent-checkbox" />
              <span>{{ section.form?.consentText || `By submitting this form you authorise us to process your data
                inline with your request.` }}</span>
            </label>
          </div>

          <button type="submit" class="btn-submit" :style="{ backgroundColor: config.theme.primaryColor }"
            :disabled="!form.consent" :class="{ 'btn-disabled': !form.consent }">
            SEND INQUIRY
          </button>
        </form>
      </div>
    </div>
  </section>
</template>

<script setup>
import { MapPin, Phone, Mail } from 'lucide-vue-next'
import { reactive } from 'vue'

const { config } = useConfig()
defineProps({
  section: Object
})

const form = reactive({
  name: '',
  email: '',
  dropdown: '',
  message: '',
  consent: false
})

const handleSubmit = () => {
  if (!form.consent) return
  alert('Inquiry sent successfully!')
  // Reset form
  Object.assign(form, { name: '', email: '', dropdown: '', message: '', consent: false })
}
</script>

<style scoped>
.contact-struct {
  padding: 8rem 0;
  background: white;
}

.grid-container {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 6rem;
  align-items: center;
}

.title {
  font-size: 5rem;
  font-weight: 1000;
  line-height: 1;
  margin-bottom: 2rem;
  font-family: 'Outfit', sans-serif;
  color: #0f172a;
}

.subtitle {
  font-size: 1.25rem;
  color: #64748b;
  margin-bottom: 4rem;
  max-width: 500px;
}

.contact-details {
  display: flex;
  flex-direction: column;
  gap: 2.5rem;
}

.detail-item {
  display: flex;
  gap: 1.5rem;
  align-items: center;
}

.icon-circle {
  width: 50px;
  height: 50px;
  border-radius: 5px;
  display: flex;
  align-items: center;
  justify-content: center;
}

.label {
  display: block;
  font-size: 0.75rem;
  font-weight: 800;
  color: #94a3b8;
  margin-bottom: 0.25rem;
  letter-spacing: 0.05em;
}

.detail-text p {
  font-weight: 700;
  color: #0f172a;
  font-size: 1.1rem;
}

.contact-form-wrapper {
  padding: 4rem;
  border-radius: 4px;
}

.contact-form {
  display: flex;
  flex-direction: column;
  gap: 2rem;
}

.form-row {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 2rem;
}

.form-group {
  display: flex;
  flex-direction: column;
  gap: 0.75rem;
}

.form-group label {
  font-size: 0.7rem;
  font-weight: 800;
  color: #64748b;
  letter-spacing: 0.05em;
}

input,
select,
textarea {
  padding: 1rem 0;
  background: transparent;
  border: none;
  border-bottom: 1px solid rgba(0, 0, 0, 0.1);
  font-size: 1rem;
  color: #0f172a;
  outline: none;
  transition: border-color 0.3s;
}

input:focus,
select:focus,
textarea:focus {
  border-bottom-color: #0f172a;
}

.btn-submit {
  margin-top: 1rem;
  padding: 1.25rem;
  border: none;
  color: white;
  font-weight: 800;
  font-size: 1rem;
  text-transform: uppercase;
  letter-spacing: 0.1em;
  cursor: pointer;
  transition: all 0.3s ease;
  box-shadow: 0 10px 15px -3px rgba(178, 59, 0, 0.3);
}

.btn-submit:hover:not(:disabled) {
  transform: translateY(-3px);
  filter: brightness(1.1);
  box-shadow: 0 20px 25px -5px rgba(178, 59, 0, 0.4);
}

.btn-disabled {
  opacity: 0.45;
  cursor: not-allowed !important;
  box-shadow: none !important;
}

/* Consent checkbox row */
.consent-group {
  margin-top: 0.5rem;
}

.consent-label {
  display: flex;
  align-items: flex-start;
  gap: 0.75rem;
  cursor: pointer;
  font-size: 0.8rem;
  color: #475569;
  line-height: 1.5;
  font-weight: 500;
  letter-spacing: 0;
  text-transform: none;
}

.consent-checkbox {
  flex-shrink: 0;
  width: 18px;
  height: 18px;
  margin-top: 2px;
  accent-color: #0f172a;
  cursor: pointer;
  padding: 0;
  border: none;
  border-bottom: none;
}

@media (max-width: 1024px) {
  .grid-container {
    grid-template-columns: 1fr;
    gap: 4rem;
  }
}

@media (max-width: 768px) {
  .title {
    font-size: 3rem;
  }

  .form-row {
    grid-template-columns: 1fr;
  }

  .contact-form-wrapper {
    padding: 2rem;
  }
}
</style>
