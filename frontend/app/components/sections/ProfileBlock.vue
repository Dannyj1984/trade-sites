<template>
  <section class="profile-block fade-in">
    <div class="container">
      <div class="content-wrapper">
        <h2 :style="{ color: config.theme.primaryColor }">{{ section.name }}</h2>
        <div class="divider" :style="{ background: config.theme.primaryColor }"></div>
        <p class="bio">{{ section.bio }}</p>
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
.profile-block { padding: 8rem 0; background: white; }
.container { max-width: 900px; margin: 0 auto; padding: 0 2rem; text-align: center; }
h2 { font-size: 3.5rem; margin-bottom: 2rem; }
.divider { width: 80px; height: 4px; border-radius: 2px; margin: 0 auto 3rem; opacity: 0.3; }
.bio { font-size: 1.5rem; line-height: 1.8; color: #475569; font-weight: 400; }
</style>
