<template>
  <div class="admin-layout" v-if="isAuthenticated">
    <aside class="sidebar">
      <div class="sidebar-header">
        <div class="logo-mark">⬡</div>
        <div class="site-info">
          <h2>{{ config?.siteName || 'CMS Admin' }}</h2>
          <select v-if="isSuperAdmin" class="tenant-select" v-model="userTenantId" @change="switchTenant">
            <option v-for="t in tenants" :key="t" :value="t">{{ t }}</option>
          </select>
          <span v-else class="tenant-badge">{{ userTenantId }}</span>
        </div>
      </div>

      <nav class="sidebar-nav">
        <NuxtLink to="/admin" class="nav-item" exact-active-class="active">
          <span>🎨</span> Theme & Colors
        </NuxtLink>
        <NuxtLink to="/admin/navigation" class="nav-item" active-class="active">
          <span>🧭</span> Navigation Links
        </NuxtLink>
        <NuxtLink to="/admin/pages" class="nav-item" active-class="active">
          <span>📄</span> Pages & Content
        </NuxtLink>
        <NuxtLink to="/admin/media" class="nav-item" active-class="active">
          <span>🖼️</span> Media Library
        </NuxtLink>
        <NuxtLink v-if="isSuperAdmin" to="/admin/tenants" class="nav-item" active-class="active">
          <span>🏢</span> Tenants
        </NuxtLink>
      </nav>

      <div class="sidebar-footer">
        <div class="user-info">
          <span class="role-badge" :class="userRole?.toLowerCase()">{{ userRole }}</span>
        </div>
        <button class="btn-logout" @click="handleLogout">
          <span>🚪</span> Sign Out
        </button>
      </div>
    </aside>

    <main class="admin-main">
      <header class="topbar">
        <h1 class="page-title">{{ pageTitle }}</h1>
        <div class="topbar-actions">
          <!-- Live Preview Toggle -->
          <div class="preview-toggle-wrapper">
             <span class="preview-label">Live Preview</span>
             <label class="switch">
                <input type="checkbox" v-model="showLivePreview">
                <span class="slider round"></span>
             </label>
          </div>

          <button v-if="!showLivePreview" class="btn-view-site" @click="openExternalPreview">
            <span>👁️</span> Preview Site
          </button>

          <a :href="`/${userTenantId}`" target="_blank" class="btn-view-site">
            <span>🚀</span> View Live
          </a>
          <button class="btn-save" @click="saveChanges" :disabled="isSaving || !hasChanges">
            <span v-if="isSaving" class="spinner-small"></span>
            <span v-else>💾 Save Changes</span>
          </button>
        </div>
      </header>

      <div class="admin-content-wrapper" :class="{ 'with-preview': showLivePreview }">
        <div class="admin-content">
          <div v-if="saveMessage" class="toast fade-out" :class="saveStatus">
            {{ saveMessage }}
          </div>
          <slot :config="draftConfig" :updateConfig="updateDraft" />
        </div>

        <div v-if="showLivePreview" class="preview-pane">
           <div class="preview-toolbar">
              <span class="preview-status">Real-time Mockup</span>
              <div class="preview-controls">
                 <!-- Responsive Toggles -->
                 <button class="control-btn" :class="{ active: previewView === 'desktop' }" @click="previewView = 'desktop'">🖥️</button>
                 <button class="control-btn" :class="{ active: previewView === 'mobile' }" @click="previewView = 'mobile'">📱</button>
              </div>
           </div>
           <div class="iframe-container" :class="previewView">
              <iframe 
                ref="previewIframe"
                src="/admin/preview" 
                class="preview-iframe"
                frameborder="0"
              ></iframe>
           </div>
        </div>
      </div>
    </main>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, watch, onMounted } from 'vue'
const { isAuthenticated, isSuperAdmin, loadFromStorage, logout, userRole, userTenantId, getAuthHeaders } = useAdminAuth()
const { config, loadConfig } = useConfig()
const router = useRouter()
const route = useRoute()

const draftConfig = useState<any>('admin-draft', () => null)
const isSaving = ref(false)
const saveMessage = ref('')
const saveStatus = ref('')
const originalConfigStr = ref('')

const showLivePreview = ref(false)
const previewView = ref('desktop') // 'desktop' | 'mobile'
const previewIframe = ref<HTMLIFrameElement | null>(null)

// Syncing Logic
const sendConfigToPreview = () => {
  if (!previewIframe.value || !previewIframe.value.contentWindow || !draftConfig.value) return
  
  previewIframe.value.contentWindow.postMessage({
    type: 'site-config-preview',
    config: JSON.parse(JSON.stringify(draftConfig.value)),
    tenantId: userTenantId.value,
    pagePath: 'index' // Default for now
  }, '*')
}

watch(draftConfig, () => {
  if (showLivePreview.value) {
    sendConfigToPreview()
  }
}, { deep: true })

const openExternalPreview = () => {
  const win = window.open('/admin/preview', '_blank')
  if (!win) return

  // We need to wait for the new window to be ready
  window.addEventListener('message', (event) => {
    if (event.data.type === 'preview-ready') {
      win.postMessage({
        type: 'site-config-preview',
        config: JSON.parse(JSON.stringify(draftConfig.value)),
        tenantId: userTenantId.value,
        pagePath: 'index'
      }, '*')
    }
  }, { once: true })
}

const tenants = ref<string[]>([])

// Handle signals from preview (iframe or window)
onMounted(() => {
  window.addEventListener('message', (event) => {
    if (event.data.type === 'preview-ready') {
      sendConfigToPreview()
    }
  })
})

onMounted(async () => {
  loadFromStorage()
  if (!isAuthenticated.value) {
    router.push('/admin/login')
    return
  }

  if (isSuperAdmin.value) {
    try {
      const res = await $fetch<any[]>('http://localhost:5023/api/admin/tenants', {
        headers: getAuthHeaders()
      })
      tenants.value = res.map((t: any) => t.tenantId)

      // If no valid tenant or current tenant not in list, fallback to first
      if (!userTenantId.value || !tenants.value.includes(userTenantId.value as never)) {
        userTenantId.value = tenants.value[0] || 'clientA.com'
        if (import.meta.client) {
          localStorage.setItem('admin_tenant', userTenantId.value as string)
        }
      }
    } catch (e) {
      console.error('Failed to load tenants', e)
    }
  } else if (!userTenantId.value) {
    userTenantId.value = 'clientA.com'
  }

  await loadCurrentTenantConfig()
})

const loadCurrentTenantConfig = async () => {
  if (!userTenantId.value) return
  await loadConfig(userTenantId.value)
  if (config.value) {
    // Deep clone for drafting
    draftConfig.value = JSON.parse(JSON.stringify(config.value))
    originalConfigStr.value = JSON.stringify(config.value)
  }
}

const switchTenant = async () => {
  if (import.meta.client && userTenantId.value) {
    localStorage.setItem('admin_tenant', userTenantId.value)
  }
  await loadCurrentTenantConfig()
}

const hasChanges = computed(() => {
  if (!draftConfig.value) return false
  return JSON.stringify(draftConfig.value) !== originalConfigStr.value
})

const pageTitle = computed(() => {
  if (route.path === '/admin') return 'Theme & Settings'
  if (route.path.includes('navigation')) return 'Navigation Menu'
  if (route.path.includes('pages')) return 'Page Content'
  if (route.path.includes('media')) return 'Media Library'
  return 'Admin Dashboard'
})

const updateDraft = (newConfig: any) => {
  draftConfig.value = newConfig
}

const handleLogout = () => {
  logout()
  router.push('/admin/login')
}

const saveChanges = async () => {
  if (!draftConfig.value) return
  isSaving.value = true
  saveMessage.value = ''

  try {
    const res = await $fetch('http://localhost:5023/api/admin/site-config', {
      method: 'PUT',
      headers: getAuthHeaders(userTenantId.value as string),
      body: draftConfig.value
    })

    saveMessage.value = 'Changes saved successfully!'
    saveStatus.value = 'success'
    originalConfigStr.value = JSON.stringify(draftConfig.value)

    // Refresh the public config state too
    if (userTenantId.value) {
      await loadConfig(userTenantId.value)
    }

  } catch (err) {
    console.error('Save failed:', err)
    saveMessage.value = 'Failed to save changes. Please try again.'
    saveStatus.value = 'error'
  } finally {
    isSaving.value = false
    setTimeout(() => { saveMessage.value = '' }, 4000)
  }
}
</script>

<style>
/* Admin Global Styles - scoped to this layout */
.admin-layout {
  display: flex;
  min-height: 100vh;
  background: #f8fafc;
  font-family: 'Inter', sans-serif;
  color: #0f172a;
}

/* Sidebar */
.sidebar {
  width: 280px;
  background: #0f1117;
  color: white;
  display: flex;
  flex-direction: column;
  border-right: 1px solid #1e293b;
}

.sidebar-header {
  padding: 2rem 1.5rem;
  display: flex;
  align-items: center;
  gap: 1rem;
  border-bottom: 1px solid #1e293b;
}

.logo-mark {
  font-size: 2rem;
  color: #6366f1;
}

.site-info h2 {
  font-size: 1rem;
  font-weight: 700;
  margin: 0 0 0.25rem 0;
}

.tenant-badge {
  font-size: 0.7rem;
  background: #1e293b;
  padding: 0.1rem 0.5rem;
  border-radius: 4px;
  color: #94a3b8;
  font-family: monospace;
}

.tenant-select {
  font-size: 0.75rem;
  background: #1a2234;
  color: #cbd5e1;
  border: 1px solid #334155;
  border-radius: 4px;
  padding: 0.2rem 0.5rem;
  font-family: inherit;
  outline: none;
  cursor: pointer;
  width: 100%;
  max-width: 180px;
  transition: all 0.2s;
}

.tenant-select:hover,
.tenant-select:focus {
  border-color: #6366f1;
  background: #1e293b;
}

.tenant-select option {
  background: #0f1117;
}

.sidebar-nav {
  padding: 1.5rem 1rem;
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
  flex: 1;
}

.nav-item {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  padding: 0.875rem 1rem;
  color: #94a3b8;
  text-decoration: none;
  font-weight: 500;
  font-size: 0.95rem;
  border-radius: 8px;
  transition: all 0.2s;
}

.nav-item:hover {
  background: #1e293b;
  color: white;
}

.nav-item.active {
  background: rgba(99, 102, 241, 0.15);
  color: #818cf8;
  border: 1px solid rgba(99, 102, 241, 0.2);
}

.sidebar-footer {
  padding: 1.5rem;
  border-top: 1px solid #1e293b;
}

.user-info {
  margin-bottom: 1rem;
}

.role-badge {
  font-size: 0.7rem;
  text-transform: uppercase;
  letter-spacing: 0.05em;
  font-weight: 700;
  padding: 0.25rem 0.5rem;
  border-radius: 4px;
  background: #334155;
  color: #f8fafc;
}

.role-badge.superadmin {
  background: #fee2e2;
  color: #991b1b;
}

.role-badge.tenantadmin {
  background: #e0e7ff;
  color: #3730a3;
}

.btn-logout {
  width: 100%;
  display: flex;
  align-items: center;
  gap: 0.5rem;
  background: none;
  border: 1px solid #334155;
  color: #cbd5e1;
  padding: 0.75rem;
  border-radius: 6px;
  cursor: pointer;
  font-weight: 500;
  transition: all 0.2s;
}

.btn-logout:hover {
  background: #1e293b;
  color: white;
}

/* Main Content Area */
.admin-main {
  flex: 1;
  display: flex;
  flex-direction: column;
  overflow-y: auto;
}

.topbar {
  background: white;
  padding: 1.5rem 2.5rem;
  border-bottom: 1px solid #e2e8f0;
  display: flex;
  justify-content: space-between;
  align-items: center;
  position: sticky;
  top: 0;
  z-index: 10;
}

.page-title {
  font-size: 1.5rem;
  font-weight: 800;
  color: #0f172a;
  margin: 0;
}

.topbar-actions {
  display: flex;
  gap: 1rem;
}

.btn-view-site {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  background: white;
  border: 1px solid #cbd5e1;
  color: #475569;
  padding: 0.5rem 1rem;
  border-radius: 6px;
  text-decoration: none;
  font-weight: 500;
  font-size: 0.9rem;
  transition: all 0.2s;
}

.btn-view-site:hover {
  background: #f8fafc;
  border-color: #94a3b8;
  color: #0f172a;
}

.btn-save {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  background: #4f46e5;
  color: white;
  border: none;
  padding: 0.5rem 1.5rem;
  border-radius: 6px;
  font-weight: 600;
  font-size: 0.9rem;
  cursor: pointer;
  transition: all 0.2s;
  min-width: 140px;
  justify-content: center;
}

.btn-save:hover:not(:disabled) {
  background: #4338ca;
  box-shadow: 0 4px 6px -1px rgba(79, 70, 229, 0.2);
}

.btn-save:disabled {
  opacity: 0.5;
  cursor: not-allowed;
}

.admin-content-wrapper {
  display: flex;
  flex: 1;
  overflow: hidden;
}

.admin-content {
  flex: 1;
  padding: 2.5rem;
  max-width: 1200px;
  width: 100%;
  margin: 0 auto;
  position: relative;
  overflow-y: auto;
  transition: all 0.3s ease;
}

.with-preview .admin-content {
  max-width: none;
  margin: 0;
  padding: 1.5rem;
  border-right: 1px solid #e2e8f0;
}

/* Preview Pane */
.preview-pane {
  width: 45%;
  background: #f1f5f9;
  display: flex;
  flex-direction: column;
  overflow: hidden;
  border-left: 1px solid #e2e8f0;
}

.preview-toolbar {
  background: white;
  padding: 0.75rem 1.5rem;
  display: flex;
  justify-content: space-between;
  align-items: center;
  border-bottom: 1px solid #e2e8f0;
}

.preview-status {
  font-size: 0.75rem;
  font-weight: 700;
  color: #64748b;
  text-transform: uppercase;
  letter-spacing: 0.05em;
  display: flex;
  align-items: center;
  gap: 0.5rem;
}

.preview-status::before {
  content: '';
  width: 8px;
  height: 8px;
  background: #10b981;
  border-radius: 50%;
  animation: pulse 2s infinite;
}

@keyframes pulse {
  0% { opacity: 0.5; }
  50% { opacity: 1; }
  100% { opacity: 0.5; }
}

.preview-controls {
  display: flex;
  gap: 0.5rem;
}

.control-btn {
  background: #f8fafc;
  border: 1px solid #cbd5e1;
  padding: 0.25rem 0.5rem;
  border-radius: 4px;
  font-size: 1rem;
  cursor: pointer;
  transition: all 0.2s;
}

.control-btn.active {
  background: #6366f1;
  color: white;
  border-color: #4f46e5;
}

.iframe-container {
  flex: 1;
  display: flex;
  justify-content: center;
  padding: 2rem;
  overflow-y: auto;
}

.preview-iframe {
  background: white;
  box-shadow: 0 10px 15px -3px rgba(0, 0, 0, 0.1);
  border-radius: 4px;
  width: 100%;
  height: 100%;
}

.iframe-container.mobile {
  padding: 2rem;
}

.iframe-container.mobile .preview-iframe {
  width: 375px;
  max-width: 100%;
  height: 667px;
  margin: 0 auto;
  border: 12px solid #0f172a;
  border-radius: 32px;
}

/* Preview Toggle Switch */
.preview-toggle-wrapper {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  margin-right: 1.5rem;
  padding-right: 1.5rem;
  border-right: 1px solid #e2e8f0;
}

.preview-label {
  font-size: 0.8rem;
  font-weight: 600;
  color: #64748b;
}

.switch {
  position: relative;
  display: inline-block;
  width: 36px;
  height: 20px;
}

.switch input { 
  opacity: 0;
  width: 0;
  height: 0;
}

.slider {
  position: absolute;
  cursor: pointer;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  background-color: #cbd5e1;
  transition: .4s;
}

.slider:before {
  position: absolute;
  content: "";
  height: 14px;
  width: 14px;
  left: 3px;
  bottom: 3px;
  background-color: white;
  transition: .4s;
}

input:checked + .slider {
  background-color: #6366f1;
}

input:focus + .slider {
  box-shadow: 0 0 1px #6366f1;
}

input:checked + .slider:before {
  transform: translateX(16px);
}

.slider.round {
  border-radius: 34px;
}

.slider.round:before {
  border-radius: 50%;
}

/* Toast */
.toast {
  position: absolute;
  top: 1rem;
  right: 2.5rem;
  padding: 1rem 1.5rem;
  border-radius: 8px;
  font-weight: 500;
  font-size: 0.95rem;
  z-index: 50;
  box-shadow: 0 10px 15px -3px rgba(0, 0, 0, 0.1);
  animation: slideIn 0.3s ease-out;
}

.toast.success {
  background: #ecfdf5;
  color: #065f46;
  border: 1px solid #6ee7b7;
  border-left: 4px solid #10b981;
}

.toast.error {
  background: #fef2f2;
  color: #991b1b;
  border: 1px solid #fca5a5;
  border-left: 4px solid #ef4444;
}

@keyframes slideIn {
  from {
    transform: translateY(-1rem);
    opacity: 0;
  }

  to {
    transform: translateY(0);
    opacity: 1;
  }
}

.spinner-small {
  width: 14px;
  height: 14px;
  border: 2px solid rgba(255, 255, 255, 0.3);
  border-top-color: white;
  border-radius: 50%;
  animation: spin 0.7s linear infinite;
}

/* Form Shared Styles used across admin pages */
.admin-card {
  background: white;
  border: 1px solid #e2e8f0;
  border-radius: 12px;
  padding: 2rem;
  margin-bottom: 2rem;
  box-shadow: 0 4px 6px -1px rgba(0, 0, 0, 0.02);
}

.admin-card-title {
  font-size: 1.1rem;
  font-weight: 600;
  color: #1e293b;
  margin: 0 0 1.5rem 0;
  padding-bottom: 1rem;
  border-bottom: 1px solid #f1f5f9;
}

.form-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
  gap: 1.5rem;
}

.form-group {
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
}

.form-group label {
  font-size: 0.85rem;
  font-weight: 600;
  color: #475569;
}

.form-group input[type="text"],
.form-group select,
.form-group textarea {
  padding: 0.75rem 1rem;
  border: 1px solid #cbd5e1;
  border-radius: 6px;
  font-size: 0.95rem;
  font-family: inherit;
  outline: none;
  transition: border-color 0.2s;
  background: #f8fafc;
}

.form-group input:focus,
.form-group select:focus,
.form-group textarea:focus {
  border-color: #6366f1;
  background: white;
  box-shadow: 0 0 0 3px rgba(99, 102, 241, 0.1);
}

/* Custom Color Pill Input */
.color-input-wrapper {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  padding: 0.5rem;
  border: 1px solid #cbd5e1;
  border-radius: 6px;
  background: #f8fafc;
}

.color-input-wrapper input[type="color"] {
  width: 36px;
  height: 36px;
  padding: 0;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  background: none;
}

.color-input-wrapper input[type="text"] {
  border: none;
  background: none;
  padding: 0;
  font-family: monospace;
  font-size: 1rem;
  flex: 1;
  outline: none;
}
</style>
