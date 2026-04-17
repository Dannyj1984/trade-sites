<template>
  <section class="video-welcome fade-in">
    <div class="container welcome-card glass-card">
      <div class="welcome-content">
        <h2 v-if="section.title" :style="{ color: config.theme.primaryColor }">
          {{ section.title.split(' ').slice(0, -2).join(' ') }} 
          <span class="accent">{{ section.title.split(' ').slice(-2).join(' ') }}</span>
        </h2>
        <p v-if="section.subtitle" class="subtitle">{{ section.subtitle }}</p>
      </div>
      <div class="video-container">
        <div v-if="!isPlaying" class="video-placeholder" 
             @click="isPlaying = true"
             :style="{ backgroundImage: `url(${section.videoThumbnail || 'https://images.unsplash.com/photo-1576091160550-217359f4ecf8?auto=format&fit=crop&q=80&w=800'})` }">
          <div class="play-button" :style="{ background: config.theme.primaryColor }">
            <span class="icon">▶</span>
          </div>
        </div>
        <div v-else class="video-player">
          <iframe v-if="section.youtubeId" 
                  :src="`https://www.youtube.com/embed/${section.youtubeId}?autoplay=1`" 
                  frameborder="0" allow="autoplay; encrypted-media" allowfullscreen></iframe>
          <iframe v-else-if="section.vimeoId" 
                  :src="`https://player.vimeo.com/video/${section.vimeoId}?autoplay=1`" 
                  frameborder="0" allow="autoplay; fullscreen" allowfullscreen></iframe>
          <video v-else-if="section.videoUrl" :src="section.videoUrl" controls autoplay></video>
        </div>
      </div>
    </div>
  </section>
</template>

<script setup>
const { config } = useConfig()
const isPlaying = ref(false)
defineProps({
  section: Object
})
</script>

<style scoped>
.video-welcome {
  padding: 6rem 0;
  background: #f8fafc;
}

.welcome-card {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 4rem;
  align-items: center;
  padding: 4rem;
  background: white;
  border-radius: 24px;
  box-shadow: 0 20px 50px -10px rgba(0,0,0,0.05);
}
/* ... existing styles ... */
.video-player { width: 100%; height: 100%; position: absolute; top: 0; left: 0; }
.video-player iframe, .video-player video { width: 100%; height: 100%; object-fit: cover; }

.welcome-content h2 {
  font-size: 2.8rem;
  line-height: 1.2;
  margin-bottom: 2rem;
  color: #0f172a;
}

.welcome-content h2 .accent {
  color: #92400e; /* Fallback accent color */
}

.subtitle {
  font-size: 1.2rem;
  color: #64748b;
  line-height: 1.7;
}

.video-container {
  position: relative;
  aspect-ratio: 16 / 10;
  border-radius: 16px;
  overflow: hidden;
  box-shadow: 0 10px 30px rgba(0,0,0,0.1);
}

.video-placeholder {
  width: 100%;
  height: 100%;
  background-size: cover;
  background-position: center;
  display: flex;
  align-items: center;
  justify-content: center;
}

.play-button {
  width: 80px;
  height: 80px;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  color: white;
  font-size: 2rem;
  cursor: pointer;
  transition: transform 0.3s ease;
  backdrop-filter: blur(4px);
  background: rgba(var(--primary-rgb), 0.9);
}

.play-button:hover {
  transform: scale(1.1);
}

@media (max-width: 968px) {
  .welcome-card {
    grid-template-columns: 1fr;
    gap: 3rem;
    padding: 2.5rem;
  }
}
</style>
