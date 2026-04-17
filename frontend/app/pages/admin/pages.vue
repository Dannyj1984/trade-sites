<template>
  <div class="admin-page" v-if="config">
    
    <div class="admin-card">
      <div class="flex-between">
        <h3 class="admin-card-title m-0 border-0 pb-0">Pages & Content</h3>
        <button class="btn-add" @click="addNewPage">
          <span>+</span> New Page
        </button>
      </div>
      <p class="text-xs text-gray-500 mt-2 mb-6 border-b border-gray-100 pb-4">
        Manage the layout and content of your site's pages.
      </p>

      <div class="pages-accordion">
        <div 
          v-for="(pageData, pageSlug) in config.pages" 
          :key="pageSlug"
          class="page-panel"
        >
          <div class="panel-header" @click="togglePanel(pageSlug)">
            <div class="header-left">
              <span class="chevron" :class="{ open: openPanels.includes(pageSlug) }">▶</span>
              <span class="page-name">/{{ pageSlug === 'index' ? '' : pageSlug }}</span>
            </div>
            <button class="btn-delete-page" @click.stop="deletePage(pageSlug)">Delete Page</button>
          </div>
          
          <div class="panel-content" v-show="openPanels.includes(pageSlug)">
            
            <!-- SEO Settings -->
            <div class="seo-settings">
              <div class="seo-header" @click="toggleSeo(pageSlug)">
                <span class="seo-title">🔍 Page SEO Settings</span>
                <span class="chevron" :class="{ open: openSeoPanels.includes(pageSlug) }">▶</span>
              </div>
              <div v-if="openSeoPanels.includes(pageSlug)" class="seo-body form-grid">
                <div class="form-group">
                  <label>Meta Title</label>
                  <input type="text" :value="pageData.seo?.title || ''" @input="(e) => updateSeo(pageSlug, 'title', e.target.value)" placeholder="Page Title (e.g. Services - Struct)" />
                </div>
                <div class="form-group" style="grid-column: 1 / -1;">
                  <label>Meta Description</label>
                  <textarea :value="pageData.seo?.description || ''" @input="(e) => updateSeo(pageSlug, 'description', e.target.value)" rows="2" placeholder="Brief page description for search engines..."></textarea>
                </div>
              </div>
            </div>

            <div class="sections-list">
              <div v-for="(section, index) in pageData.sections" :key="index" class="section-item-wrapper">
                
                <!-- Section Summary / Header -->
                <div class="section-item-header" @click="toggleSection(pageSlug, index)">
                   <div class="header-main">
                      <span class="drag-handle">⠿</span>
                      <span class="section-type-badge">{{ section.type }}</span>
                      <span class="section-preview-text">{{ getSectionPreview(section) }}</span>
                   </div>
                   <div class="header-actions">
                      <button class="action-icon" @click.stop="moveSection(pageSlug, index, -1)" :disabled="index === 0">↑</button>
                      <button class="action-icon" @click.stop="moveSection(pageSlug, index, 1)" :disabled="index === pageData.sections.length - 1">↓</button>
                      <button class="action-icon delete" @click.stop="removeSection(pageSlug, index)">×</button>
                   </div>
                </div>

                <!-- Section Editor (Nested) -->
                <div v-if="isSectionOpen(pageSlug, index)" class="section-item-body">
                   <SectionEditor 
                     :modelValue="section" 
                     @update:modelValue="(newVal) => updateSection(pageSlug, index, newVal)" 
                   />
                </div>
              </div>

              <!-- Add Section Button -->
              <button class="btn-add-section" @click="openPicker(pageSlug)">
                <span>+</span> Add Section
              </button>
            </div>

          </div>
        </div>
      </div>
    </div>

    <!-- Section Picker Modal -->
    <SectionPicker 
      :show="showPicker" 
      @close="showPicker = false" 
      @select="addSectionToPage"
    />

  </div>
</template>

<script setup>
import SectionEditor from '~/components/admin/SectionEditor.vue'
import SectionPicker from '~/components/admin/SectionPicker.vue'

definePageMeta({ layout: 'admin' })

const config = useState('admin-draft')
const openPanels = ref(['index'])
const openSeoPanels = ref([]) 
const openSections = ref({}) // Format: { pageSlug: [openIndices] }
const showPicker = ref(false)
const activePageForPicker = ref(null)

const emitUpdate = () => {
  config.value = { ...config.value }
}

const togglePanel = (slug) => {
  if (openPanels.value.includes(slug)) {
    openPanels.value = openPanels.value.filter(s => s !== slug)
  } else {
    openPanels.value.push(slug)
  }
}

const toggleSeo = (slug) => {
  if (openSeoPanels.value.includes(slug)) {
    openSeoPanels.value = openSeoPanels.value.filter(s => s !== slug)
  } else {
    openSeoPanels.value.push(slug)
  }
}

const updateSeo = (pageSlug, key, value) => {
  if (!config.value.pages[pageSlug].seo) {
    config.value.pages[pageSlug].seo = {}
  }
  config.value.pages[pageSlug].seo[key] = value
  emitUpdate()
}

const toggleSection = (pageSlug, index) => {
  if (!openSections.value[pageSlug]) openSections.value[pageSlug] = []
  
  if (openSections.value[pageSlug].includes(index)) {
    openSections.value[pageSlug] = openSections.value[pageSlug].filter(i => i !== index)
  } else {
    openSections.value[pageSlug].push(index)
  }
}

const isSectionOpen = (pageSlug, index) => {
  return openSections.value[pageSlug]?.includes(index)
}

const getSectionPreview = (section) => {
  return section.title || section.text || section.badge || 'No title'
}

// Section Actions
const updateSection = (pageSlug, index, newVal) => {
  config.value.pages[pageSlug].sections[index] = newVal
  emitUpdate()
}

const removeSection = (pageSlug, index) => {
  if (!confirm('Remove this section?')) return
  config.value.pages[pageSlug].sections.splice(index, 1)
  emitUpdate()
}

const moveSection = (pageSlug, index, direction) => {
  const sections = config.value.pages[pageSlug].sections
  const newIndex = index + direction
  if (newIndex < 0 || newIndex >= sections.length) return
  
  const element = sections.splice(index, 1)[0]
  sections.splice(newIndex, 0, element)
  
  // Update open sections indices to maintain focus
  if (isSectionOpen(pageSlug, index)) {
    toggleSection(pageSlug, index)
    toggleSection(pageSlug, newIndex)
  }
  
  emitUpdate()
}

// Page Actions
const addNewPage = () => {
  const newSlug = prompt("Enter the new page route (e.g., 'about', 'contact'):")
  if (!newSlug) return
  
  const formattedSlug = newSlug.replace(/^\//, '').toLowerCase() || 'index'
  if (config.value.pages[formattedSlug]) {
    alert("Page already exists!")
    return
  }

  config.value.pages[formattedSlug] = {
    sections: [
      { type: "Hero", title: "New Page", subtitle: "Welcome to your new page" }
    ]
  }
  
  openPanels.value.push(formattedSlug)
  emitUpdate()
}

const deletePage = (pageSlug) => {
  if (pageSlug === 'index') {
    alert("Cannot delete the home (index) page.")
    return
  }
  if (!confirm(`Are you sure you want to delete /${pageSlug}?`)) return
  
  delete config.value.pages[pageSlug]
  emitUpdate()
}

// Picker Logic
const openPicker = (pageSlug) => {
  activePageForPicker.value = pageSlug
  showPicker.value = true
}

const addSectionToPage = (blueprint) => {
  if (!activePageForPicker.value) return
  config.value.pages[activePageForPicker.value].sections.push(blueprint)
  
  // Pre-open the new section for editing
  const newIndex = config.value.pages[activePageForPicker.value].sections.length - 1
  toggleSection(activePageForPicker.value, newIndex)
  
  emitUpdate()
}
</script>

<style scoped>
.flex-between { display: flex; justify-content: space-between; align-items: center; }
.m-0 { margin: 0; }
.pb-0 { padding-bottom: 0; }
.border-0 { border: none; }
.text-xs { font-size: 0.8rem; }
.text-gray-500 { color: #64748b; }
.mt-2 { margin-top: 0.5rem; }
.mb-6 { margin-bottom: 1.5rem; }
.pb-4 { padding-bottom: 1rem; }
.border-b { border-bottom: 1px solid #f1f5f9; }

.btn-add {
  display: flex; align-items: center; gap: 0.5rem;
  background: white; border: 1px solid #cbd5e1;
  color: #0f172a; padding: 0.4rem 1rem;
  border-radius: 6px; font-weight: 600; font-size: 0.85rem;
  cursor: pointer; transition: all 0.2s;
}
.btn-add:hover { background: #f8fafc; border-color: #94a3b8; }
.btn-add span { font-size: 1.2rem; font-weight: bold; color: #4f46e5; }

.pages-accordion {
  display: flex; flex-direction: column; gap: 1rem;
}

.page-panel {
  border: 1px solid #e2e8f0;
  border-radius: 8px;
  background: white;
  overflow: hidden;
}

.panel-header {
  display: flex; justify-content: space-between; align-items: center;
  padding: 1rem 1.5rem;
  background: #f8fafc; cursor: pointer;
  transition: background 0.2s;
}
.panel-header:hover { background: #f1f5f9; }

.header-left { display: flex; align-items: center; gap: 1rem; }
.chevron { font-size: 0.7rem; color: #94a3b8; transition: transform 0.2s; }
.chevron.open { transform: rotate(90deg); }
.page-name { font-weight: 600; color: #1e293b; font-family: monospace; font-size: 1rem; }

.btn-delete-page {
  background: none; border: none; color: #ef4444; font-size: 0.8rem;
  cursor: pointer; opacity: 0; transition: opacity 0.2s;
  padding: 0.2rem 0.5rem; border-radius: 4px; border: 1px solid transparent;
}
.panel-header:hover .btn-delete-page { opacity: 1; }
.btn-delete-page:hover { background: #fee2e2; border-color: #fca5a5; }

.panel-content {
  padding: 1.5rem; border-top: 1px solid #e2e8f0;
  background: #fdfdfe;
}

/* Sections List */
.sections-list {
  display: flex; flex-direction: column; gap: 0.5rem;
}

.section-item-wrapper {
  background: white;
  border: 1px solid #e2e8f0;
  border-radius: 6px;
  overflow: hidden;
}

.section-item-header {
  padding: 0.75rem 1rem;
  display: flex; justify-content: space-between; align-items: center;
  cursor: pointer;
  background: white;
  transition: background 0.2s;
}
.section-item-header:hover { background: #f8fafc; }

.header-main { display: flex; align-items: center; gap: 1rem; }
.drag-handle { color: #94a3b8; cursor: grab; }
.section-type-badge {
  background: #6366f1; color: white;
  font-size: 0.7rem; font-weight: 700;
  padding: 0.1rem 0.5rem; border-radius: 4px;
  text-transform: uppercase;
}
.section-preview-text {
  font-size: 0.9rem; color: #475569;
  white-space: nowrap; overflow: hidden; text-overflow: ellipsis;
  max-width: 300px;
}

.header-actions { display: flex; gap: 0.25rem; }
.action-icon {
  background: #f1f5f9; border: 1px solid #e2e8f0;
  width: 24px; height: 24px; display: flex; align-items: center; justify-content: center;
  border-radius: 4px; cursor: pointer; font-size: 0.8rem; color: #64748b;
  transition: all 0.2s;
}
.action-icon:hover:not(:disabled) { background: #e2e8f0; color: #0f172a; }
.action-icon:disabled { opacity: 0.3; cursor: not-allowed; }
.action-icon.delete { color: #ef4444; }
.action-icon.delete:hover { background: #fee2e2; border-color: #fca5a5; }

.section-item-body {
  padding: 1.5rem;
  border-top: 1px solid #f1f5f9;
  background: #fff;
}

.btn-add-section {
  margin-top: 1rem;
  width: 100%;
  padding: 1rem;
  border: 2px dashed #e2e8f0;
  border-radius: 8px;
  background: none;
  color: #64748b;
  font-weight: 600;
  cursor: pointer;
  transition: all 0.2s;
  display: flex; align-items: center; justify-content: center; gap: 0.5rem;
}
.btn-add-section:hover {
  background: #f8fafc;
  border-color: #6366f1;
  color: #6366f1;
}
.btn-add-section span { font-size: 1.5rem; }

/* SEO Settings Styles */
.seo-settings {
  background: white;
  border-bottom: 1px solid #e2e8f0;
  margin-bottom: 0px;
}

.seo-header {
  padding: 1rem 1.5rem;
  background: #f8fafc;
  display: flex;
  justify-content: space-between;
  align-items: center;
  cursor: pointer;
  border-bottom: 1px dashed #e2e8f0;
  transition: background 0.2s;
}

.seo-header:hover {
  background: #f1f5f9;
}

.seo-title {
  font-size: 0.85rem;
  font-weight: 700;
  color: #475569;
}

.seo-body {
  padding: 1.5rem;
  background: #fdfdfd;
  border-bottom: 1px solid #e2e8f0;
}
</style>
