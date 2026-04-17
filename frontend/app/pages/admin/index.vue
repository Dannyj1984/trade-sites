<template>
  <div class="admin-page" v-if="config">
    
    <div class="admin-card">
      <h3 class="admin-card-title">Brand Basics</h3>
      <div class="form-grid">
        <div class="form-group">
          <label>Site Name</label>
          <input type="text" v-model="config.siteName" @input="emitUpdate" placeholder="e.g. Acme Corp" />
        </div>
      </div>
    </div>

    <div class="admin-card">
      <h3 class="admin-card-title">Theme Settings</h3>
      
      <div class="form-grid mb-6">
        <div class="form-group">
          <label>Primary Color</label>
          <div class="color-input-wrapper">
            <input type="color" v-model="config.theme.primaryColor" @input="emitUpdate" />
            <input type="text" v-model="config.theme.primaryColor" @input="emitUpdate" />
          </div>
        </div>
        
        <div class="form-group">
          <label>Secondary / Background Color</label>
          <div class="color-input-wrapper">
            <input type="color" v-model="config.theme.secondaryColor" @input="emitUpdate" />
            <input type="text" v-model="config.theme.secondaryColor" @input="emitUpdate" />
          </div>
        </div>
      </div>

      <div class="form-grid">
        <div class="form-group">
          <label>Navbar Style</label>
          <select v-model="config.theme.navbarType" @change="emitUpdate">
            <option value="Standard">Standard (Logo left, Links right)</option>
            <option value="Centered">Centered (Logo center)</option>
            <option value="Floating">Floating (Pill style)</option>
          </select>
        </div>
        
        <div class="form-group">
          <label>Footer Style</label>
          <select v-model="config.theme.footerType" @change="emitUpdate">
            <option value="Light">Light (White background)</option>
            <option value="Dark">Dark (Dark background)</option>
          </select>
        </div>
      </div>
    </div>

    <div class="admin-card">
      <h3 class="admin-card-title">Footer Content</h3>
      <div class="form-group">
        <label>Footer Description</label>
        <textarea v-model="config.theme.footerDescription" @input="emitUpdate" rows="3" placeholder="A short blurb about your company for the footer..."></textarea>
      </div>
    </div>

  </div>
</template>

<script setup>
definePageMeta({ layout: 'admin' })

const config = useState('admin-draft')

// Function to trigger reactivity in the layout's draftConfig
const emitUpdate = () => {
  config.value = { ...config.value }
}
</script>
