<template>
  <div class="admin-page" v-if="config">
    
    <div class="admin-card">
      <div class="flex-between">
        <h3 class="admin-card-title m-0 border-0 pb-0">Main Navigation</h3>
        <button class="btn-add" @click="addLink">
          <span>+</span> Add Link
        </button>
      </div>
      <p class="text-xs text-gray-500 mt-2 mb-6 border-b border-gray-100 pb-4">
        Items appear in the header and footer in this order.
      </p>

      <div class="nav-list" ref="listEl">
        <div 
          class="nav-item-edit slide-in" 
          v-for="(link, idx) in config.navigation" 
          :key="idx"
        >
          <div class="drag-handle">≡</div>
          <div class="form-group flex-1">
            <label>Label</label>
            <input type="text" v-model="link.label" @input="emitUpdate"/>
          </div>
          <div class="form-group flex-1">
            <label>Path</label>
            <input type="text" v-model="link.path" @input="emitUpdate"/>
          </div>
          <button class="btn-remove" @click="removeLink(idx)" title="Remove item">
            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" class="w-5 h-5"><path stroke-linecap="round" stroke-linejoin="round" d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16" /></svg>
          </button>
        </div>
      </div>
      
      <div v-if="config.navigation.length === 0" class="empty-state">
        No navigation links configured. Add one above.
      </div>
    </div>

  </div>
</template>

<script setup>
definePageMeta({ layout: 'admin' })

const config = useState('admin-draft')

const emitUpdate = () => {
  config.value = { ...config.value }
}

const addLink = () => {
  if (!config.value.navigation) config.value.navigation = []
  config.value.navigation.push({ label: 'New Page', path: '/new-page' })
  emitUpdate()
}

const removeLink = (idx) => {
  config.value.navigation.splice(idx, 1)
  emitUpdate()
}
</script>

<style scoped>
.flex-between { display: flex; justify-content: space-between; align-items: center; }
.m-0 { margin: 0; }
.pb-0 { padding-bottom: 0; }
.border-0 { border: none; }
.text-xs { font-size: 0.75rem; }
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

.nav-list { display: flex; flex-direction: column; gap: 1rem; }

.nav-item-edit {
  display: flex; align-items: center; gap: 1.5rem;
  background: #f8fafc; padding: 1.5rem;
  border: 1px solid #e2e8f0; border-radius: 8px;
  position: relative;
  transition: border-color 0.2s, box-shadow 0.2s;
}
.nav-item-edit:hover { border-color: #cbd5e1; box-shadow: 0 4px 6px -1px rgba(0,0,0,0.05); }

.drag-handle {
  color: #94a3b8; font-size: 1.5rem; cursor: grab;
  padding-right: 0.5rem; user-select: none;
}
.drag-handle:active { cursor: grabbing; }

.flex-1 { flex: 1; }

.btn-remove {
  background: none; border: none; color: #94a3b8;
  cursor: pointer; padding: 0.5rem; margin-top: 1.25rem;
  border-radius: 6px; transition: all 0.2s;
}
.btn-remove:hover { color: #ef4444; background: #fee2e2; }
.w-5 { width: 1.25rem; }
.h-5 { height: 1.25rem; }

.empty-state {
  text-align: center; padding: 3rem 1rem;
  color: #64748b; background: #f8fafc;
  border: 1px dashed #cbd5e1; border-radius: 8px;
  margin-top: 1rem;
}

@keyframes slideIn { from { opacity: 0; transform: translateY(-10px); } to { opacity: 1; transform: translateY(0); } }
.slide-in { animation: slideIn 0.3s ease-out forwards; }
</style>
