<template>
  <div>
    <div v-for="(section, index) in sections" :key="index">
      <component :is="getComponent(section.type)" :section="section" />
    </div>
  </div>
</template>

<script setup>
import Hero from '~/components/sections/Hero.vue'
import ProfileBlock from '~/components/sections/ProfileBlock.vue'
import InfoGrid from '~/components/sections/InfoGrid.vue'
import BackendProducts from '~/components/sections/BackendProducts.vue'
import GoogleReviews from '~/components/sections/GoogleReviews.vue'
import QuickContact from '~/components/sections/QuickContact.vue'
import VideoWelcome from '~/components/sections/VideoWelcome.vue'
import FlexibleGrid from '~/components/sections/FlexibleGrid.vue'
import HeroText from '~/components/sections/HeroText.vue'
import HeroImage from '~/components/sections/HeroImage.vue'
import ExpertiseGrid from '~/components/sections/ExpertiseGrid.vue'
import FeaturedProjects from '~/components/sections/FeaturedProjects.vue'
import TestimonialStruct from '~/components/sections/TestimonialStruct.vue'
import Contact from '~/components/sections/Contact.vue'
import HistorySection from '~/components/sections/HistorySection.vue'
import ValuesGrid from '~/components/sections/ValuesGrid.vue'
import LeadershipGrid from '~/components/sections/LeadershipGrid.vue'
import CTABanner from '~/components/sections/CTABanner.vue'
import HeroPortfolio from '~/components/sections/HeroPortfolio.vue'
import PortfolioGrid from '~/components/sections/PortfolioGrid.vue'
import PortfolioCTA from '~/components/sections/PortfolioCTA.vue'
import ServicesHero from '~/components/sections/ServicesHero.vue'
import SectorGrid from '~/components/sections/SectorGrid.vue'
import MethodologySection from '~/components/sections/MethodologySection.vue'
import CtaGroup from '~/components/sections/CtaGroup.vue'
import TextBlock from '~/components/sections/TextBlock.vue'
import CarouselSection from '~/components/sections/CarouselSection.vue'
import ImageTextContent from '~/components/sections/ImageTextContent.vue'

defineProps({
  sections: Array
})

const componentMap = {
  Hero,
  ProfileBlock,
  InfoGrid,
  BackendProducts,
  GoogleReviews,
  QuickContact,
  VideoWelcome,
  FlexibleGrid,
  HeroText,
  HeroImage,
  ExpertiseGrid,
  FeaturedProjects,
  TestimonialStruct,
  Contact,
  HistorySection,
  ValuesGrid,
  LeadershipGrid,
  CTABanner,
  HeroPortfolio,
  PortfolioGrid,
  PortfolioCTA,
  ServicesHero,
  SectorGrid,
  MethodologySection,
  CtaGroup,
  TextBlock,
  CarouselSection
}

const getComponent = (type) => {
  return componentMap[type] || null
}
</script>
