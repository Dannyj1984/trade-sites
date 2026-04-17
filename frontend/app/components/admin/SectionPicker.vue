<template>
  <div v-if="show" class="modal-overlay" @click.self="$emit('close')">
    <div class="modal-container">
      <div class="modal-header">
        <h3>Add New Section</h3>
        <button class="btn-close" @click="$emit('close')">×</button>
      </div>

      <div class="section-grid">
        <div v-for="section in availableSections" :key="section.type" class="section-card"
          @click="selectSection(section)">
          <div class="section-icon">{{ section.icon }}</div>
          <div class="section-info">
            <span class="section-name">{{ section.name }}</span>
            <span class="section-desc">{{ section.description }}</span>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
defineProps({
  show: Boolean
})

const emit = defineEmits(['select', 'close'])

const availableSections = [
  {
    type: 'Hero',
    name: 'Hero Banner',
    description: 'Main landing section with title, subtitle, and image.',
    icon: '🖼️',
    blueprint: {
      type: 'Hero',
      theme: 'Light',
      badge: 'NEW ARRIVAL',
      title: 'Structural Integrity by Design',
      subtitle: 'Building the foundations of the future with precision engineering and sustainable materials.',
      cta: 'GET STARTED',
      image: 'https://images.unsplash.com/photo-1486406146926-c627a92ad1ab?q=80&w=2070&auto=format&fit=crop'
    }
  },
  {
    type: 'HeroImage',
    name: 'Hero Image',
    description: 'A dedicated image hero section with configurable dimensions.',
    icon: '🖼️',
    blueprint: {
      type: 'HeroImage',
      image: '',
      imageWidth: '80%',
      height: 'auto',
      imageFit: 'cover',
      backgroundColor: 'transparent'
    }
  },
  {
    type: 'HeroText',
    name: 'Hero Text',
    description: 'Main landing section with title, subtitle, and image.',
    icon: '🖼️',
    blueprint: {
      type: 'HeroText',
      theme: 'Light',
      badge: 'NEW ARRIVAL',
      title: 'Structural Integrity by Design',
      subtitle: 'Building the foundations of the future with precision engineering and sustainable materials.',
      cta: 'GET STARTED',
      image: ''
    }
  },
  {
    type: 'ExpertiseGrid',
    name: 'Expertise Grid',
    description: '3-column grid showing your core services or skills.',
    icon: '🏗️',
    blueprint: {
      type: 'ExpertiseGrid',
      title: 'Our Expertise',
      items: [
        { icon: 'Compass', title: 'Consultation', description: 'Expert advice on structural engineering challenges and planning.' },
        { icon: 'Home', title: 'Residential', description: 'High-end residential structural design and optimization.' },
        { icon: 'Wrench', title: 'Renovation', description: 'Structural integrity assessments and renovation planning.' }
      ]
    }
  },
  {
    type: 'CTABanner',
    name: 'Call to Action',
    description: 'A focused section to drive conversions.',
    icon: '⚡',
    blueprint: {
      type: 'CTABanner',
      title: 'Ready to build something great?',
      subtitle: 'Get in touch with our team of lead engineers today.',
      ctaText: 'CONTACT US',
      ctaLink: '/contact'
    }
  },
  {
    type: 'ContactStruct',
    name: 'Contact Details',
    description: 'Full width contact section with address and details.',
    icon: '📧',
    blueprint: {
      type: 'ContactStruct',
      title: 'Talk to an Engineer',
      subtitle: 'We are here to help with your next project.',
      office: {
        address: '123 Foundation St, Engineering Hub, NY 10001',
        phone: '+1 (555) 000-1234',
        email: 'info@engineering-firm.com'
      }
    }
  },
  {
    type: 'PortfolioGrid',
    name: 'Portfolio',
    description: 'A grid of your latest projects or works.',
    icon: '📁',
    blueprint: {
      type: 'PortfolioGrid',
      title: 'Recent Projects',
      items: [
        { title: 'Skyline Hub', category: 'Commercial', image: 'https://images.unsplash.com/photo-1486406146926-c627a92ad1ab?q=80&w=2070&auto=format&fit=crop' },
        { title: 'Riverside Villas', category: 'Residential', image: 'https://images.unsplash.com/photo-1545324418-cc1a3fa10c00?q=80&w=1000&auto=format&fit=crop' }
      ]
    }
  },
  {
    type: 'CtaGroup',
    name: 'CTA Buttons',
    description: 'A dedicated block for listing multiple Call to Action buttons.',
    icon: '🔘',
    blueprint: {
      type: 'CtaGroup',
      buttons: [
        { label: 'GET STARTED', link: '/contact', variant: 'Primary', shape: 'Rounded' },
        { label: 'LEARN MORE', link: '/about', variant: 'Outline', shape: 'Rounded' }
      ]
    }
  },
  {
    type: 'TextBlock',
    name: 'Text Block',
    description: 'A dedicated paragraph section for brand messaging or important statements.',
    icon: '📝',
    blueprint: {
      type: 'TextBlock',
      content: 'Your text here',
      alignment: 'Center',
      fontSize: 'Large',
      backgroundColor: 'transparent',
      textColor: '#1e293b'
    }
  },
  {
    type: 'CarouselSection',
    name: 'Image Carousel',
    description: 'A centered image carousel showing current, next, and previous slides.',
    icon: '🎠',
    blueprint: {
      type: 'CarouselSection',
      title: 'Our Gallery',
      subtitle: 'Browse through our latest projects and architectural masterpieces.',
      items: [
        { image: 'https://images.unsplash.com/photo-1486406146926-c627a92ad1ab?q=80&w=2070&auto=format&fit=crop' },
        { image: 'https://images.unsplash.com/photo-1545324418-cc1a3fa10c00?q=80&w=1000&auto=format&fit=crop' },
        { image: 'https://images.unsplash.com/photo-1504307651254-35680f356dfd?q=80&w=2070&auto=format&fit=crop' }
      ]
    }
  },
  {
    type: 'ImageTextContent',
    name: 'Image and Text',
    description: 'A versatile section with text on one side and an image on the other.',
    icon: '🌓',
    blueprint: {
      type: 'ImageTextContent',
      title: 'A little bit about us...',
      content: 'Hey there! We are The Bridge Creative - a small but mighty graphic design company based in Stalybridge, Greater Manchester.\n\nFrom logos, flyers and posters to full-on brand identities, we love working with passionate people to create work that looks great and gets results.',
      ctaLabel: "Let's Start a Project",
      ctaLink: '/contact',
      image: '',
      layout: 'Image Right'
    }
  }
]

const selectSection = (section) => {
  emit('select', JSON.parse(JSON.stringify(section.blueprint)))
  emit('close')
}
</script>

<style scoped>
.modal-overlay {
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  background: rgba(15, 23, 42, 0.6);
  backdrop-filter: blur(4px);
  display: flex;
  align-items: center;
  justify-content: center;
  z-index: 1000;
  padding: 2rem;
}

.modal-container {
  background: white;
  width: 100%;
  max-width: 800px;
  max-height: 80vh;
  border-radius: 12px;
  box-shadow: 0 25px 50px -12px rgba(0, 0, 0, 0.25);
  display: flex;
  flex-direction: column;
  overflow: hidden;
}

.modal-header {
  padding: 1.5rem 2rem;
  border-bottom: 1px solid #f1f5f9;
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.modal-header h3 {
  margin: 0;
  font-size: 1.25rem;
  font-weight: 700;
  color: #1e293b;
}

.btn-close {
  background: none;
  border: none;
  font-size: 1.5rem;
  color: #94a3b8;
  cursor: pointer;
  transition: color 0.2s;
}

.btn-close:hover {
  color: #f43f5e;
}

.section-grid {
  padding: 2rem;
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(220px, 1fr));
  gap: 1.5rem;
  overflow-y: auto;
}

.section-card {
  border: 1px solid #e2e8f0;
  border-radius: 8px;
  padding: 1.5rem;
  cursor: pointer;
  transition: all 0.2s;
  display: flex;
  flex-direction: column;
  gap: 1rem;
}

.section-card:hover {
  border-color: #6366f1;
  background: #f8fafc;
  transform: translateY(-2px);
  box-shadow: 0 4px 6px -1px rgba(0, 0, 0, 0.1);
}

.section-icon {
  font-size: 2rem;
}

.section-info {
  display: flex;
  flex-direction: column;
  gap: 0.25rem;
}

.section-name {
  font-weight: 700;
  color: #0f172a;
  font-size: 1rem;
}

.section-desc {
  font-size: 0.8rem;
  color: #64748b;
  line-height: 1.4;
}
</style>
