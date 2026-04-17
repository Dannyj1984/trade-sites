<template>
  <Teleport to="body">
    <div v-if="show" class="picker-backdrop" @click.self="$emit('close')">
      <div class="picker-modal">

        <!-- Header -->
        <div class="picker-header">
          <h3 class="picker-title">Choose Image</h3>
          <div class="picker-header-right">
            <input
              v-model="search"
              class="picker-search"
              placeholder="Search by filename or alt text..."
            />
            <button class="picker-close" @click="$emit('close')">&times;</button>
          </div>
        </div>

        <!-- Upload strip -->
        <div class="picker-upload-bar">
          <label class="upload-inline-btn" :class="{ uploading: isUploading }">
            <input type="file" accept="image/*" @change="handleUpload" :disabled="isUploading" hidden />
            <span v-if="isUploading"><span class="inline-spinner"></span> Uploading...</span>
            <span v-else>+ Upload new image</span>
          </label>
          <input
            v-model="pendingAlt"
            class="alt-inline-input"
            placeholder="Alt text for new upload (optional)"
            :disabled="isUploading"
          />
          <div class="width-chip-row">
            <button
              v-for="p in pickerWidthPresets"
              :key="p.value ?? 'orig'"
              class="width-chip"
              :class="{ active: pickerMaxWidth === p.value }"
              @click="pickerMaxWidth = p.value"
              :title="p.label"
            >{{ p.label }}</button>
          </div>
        </div>

        <!-- Grid -->
        <div class="picker-grid">
          <div
            v-for="item in filtered"
            :key="item.id"
            class="picker-item"
            :class="{ selected: isSelected(item) }"
            @click="toggleSelection(item)"
          >
            <img :src="item.url" :alt="item.altText" class="picker-thumb" />
            <div class="picker-item-info">
              <span class="picker-filename">{{ item.fileName }}</span>
              <span class="picker-alt">{{ item.altText || '—' }}</span>
            </div>
            <div v-if="isSelected(item)" class="picker-check">✓</div>
          </div>

          <div v-if="filtered.length === 0 && !loading" class="picker-empty">
            {{ search ? 'No results.' : 'No images uploaded yet. Use the button above to upload your first image.' }}
          </div>
          <div v-if="loading" class="picker-empty">Loading...</div>
        </div>

        <!-- Footer -->
        <div class="picker-footer">
          <button class="btn-cancel" @click="$emit('close')">Cancel</button>
          <button
            class="btn-select"
            :disabled="!hasSelection"
            @click="confirm"
          >Select {{ props.multiple ? (selectionCount > 0 ? `(${selectionCount})` : '') : 'Image' }}</button>
        </div>

      </div>
    </div>
  </Teleport>
</template>

<script setup>
import { ref, computed, watch } from 'vue'

const props = defineProps({
  show: { type: Boolean, default: false },
  multiple: { type: Boolean, default: false }
})

const emit = defineEmits(['close', 'select'])

const { fetchMedia, uploadMedia } = useMedia()

const selectedItems = ref([])

const isSelected = (item) => selectedItems.value.some(i => i.id === item.id)
const hasSelection = computed(() => selectedItems.value.length > 0)
const selectionCount = computed(() => selectedItems.value.length)

const items     = ref([])
const loading   = ref(false)
const search    = ref('')
const pendingAlt    = ref('')
const isUploading   = ref(false)
const pickerMaxWidth = ref(1920)

const pickerWidthPresets = [
  { label: '800',  value: 800  },
  { label: '1200', value: 1200 },
  { label: '1920', value: 1920 },
  { label: 'Orig', value: null },
]

const filtered = computed(() => {
  if (!search.value) return items.value || []
  const q = search.value.toLowerCase()
  return (items.value || []).filter(i =>
    i.fileName.toLowerCase().includes(q) ||
    (i.altText || '').toLowerCase().includes(q)
  )
})

const load = async () => {
  loading.value = true
  try {
    items.value = await fetchMedia()
  } finally {
    loading.value = false
  }
}

const handleUpload = async (e) => {
  const file = e.target.files?.[0]
  if (!file) return
  isUploading.value = true
  try {
    const saved = await uploadMedia(file, pendingAlt.value, pickerMaxWidth.value ?? undefined)
    items.value.unshift(saved)
    pendingAlt.value = ''
    toggleSelection(saved)
  } catch (err) {
    alert('Upload failed — check console.')
    console.error(err)
  } finally {
    isUploading.value = false
    e.target.value = ''
  }
}

const toggleSelection = (item) => {
  if (!props.multiple) {
    selectedItems.value = [item]
    return
  }
  
  const idx = selectedItems.value.findIndex(i => i.id === item.id)
  if (idx > -1) {
    selectedItems.value.splice(idx, 1)
  } else {
    selectedItems.value.push(item)
  }
}

const confirm = () => {
  if (selectedItems.value.length === 0) return
  // Emit array if multiple, or single item if not
  emit('select', props.multiple ? [...selectedItems.value] : selectedItems.value[0])
  emit('close')
}

// Load media when modal opens; reset state on close
watch(() => props.show, (val) => {
  if (val) {
    load()
    selectedItems.value = []
    search.value = ''
  }
})
</script>

<style scoped>
.picker-backdrop {
  position: fixed;
  inset: 0;
  background: rgba(0, 0, 0, 0.5);
  backdrop-filter: blur(4px);
  z-index: 1000;
  display: flex;
  align-items: center;
  justify-content: center;
}

.picker-modal {
  background: white;
  border-radius: 12px;
  width: 860px;
  max-width: 95vw;
  max-height: 85vh;
  display: flex;
  flex-direction: column;
  box-shadow: 0 25px 50px rgba(0,0,0,0.2);
  overflow: hidden;
}

/* Header */
.picker-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 1.25rem 1.5rem;
  border-bottom: 1px solid #e2e8f0;
  gap: 1rem;
  flex-shrink: 0;
}

.picker-title {
  font-size: 1.1rem;
  font-weight: 700;
  color: #0f172a;
  margin: 0;
  white-space: nowrap;
}

.picker-header-right {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  flex: 1;
  justify-content: flex-end;
}

.picker-search {
  padding: 0.45rem 0.8rem;
  border: 1px solid #e2e8f0;
  border-radius: 6px;
  font-size: 0.875rem;
  width: 220px;
  outline: none;
  transition: all 0.2s;
}
.picker-search:focus {
  border-color: #6366f1;
  box-shadow: 0 0 0 3px rgba(99,102,241,0.1);
}

.picker-close {
  background: none;
  border: none;
  font-size: 1.5rem;
  color: #94a3b8;
  cursor: pointer;
  line-height: 1;
  padding: 0 0.25rem;
  transition: color 0.15s;
}
.picker-close:hover { color: #0f172a; }

/* Upload bar */
.picker-upload-bar {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  padding: 0.75rem 1.5rem;
  background: #f8fafc;
  border-bottom: 1px solid #e2e8f0;
  flex-shrink: 0;
}

.upload-inline-btn {
  display: inline-flex;
  align-items: center;
  gap: 0.4rem;
  padding: 0.45rem 1rem;
  background: #6366f1;
  color: white;
  border-radius: 6px;
  font-size: 0.82rem;
  font-weight: 600;
  cursor: pointer;
  transition: background 0.2s;
  white-space: nowrap;
  user-select: none;
}
.upload-inline-btn:hover:not(.uploading) { background: #4f46e5; }
.uploading { opacity: 0.7; cursor: not-allowed; }

.inline-spinner {
  display: inline-block;
  width: 12px;
  height: 12px;
  border: 2px solid rgba(255,255,255,0.4);
  border-top-color: white;
  border-radius: 50%;
  animation: spin 0.6s linear infinite;
}

@keyframes spin { to { transform: rotate(360deg); } }

.alt-inline-input {
  flex: 1;
  padding: 0.45rem 0.8rem;
  border: 1px solid #e2e8f0;
  border-radius: 6px;
  font-size: 0.85rem;
  outline: none;
  transition: all 0.2s;
}
.alt-inline-input:focus {
  border-color: #6366f1;
  box-shadow: 0 0 0 3px rgba(99,102,241,0.1);
}

.width-chip-row {
  display: flex;
  gap: 0.3rem;
  align-items: center;
  flex-shrink: 0;
}

.width-chip {
  padding: 0.25rem 0.55rem;
  border: 1px solid #e2e8f0;
  border-radius: 5px;
  background: #f8fafc;
  font-size: 0.72rem;
  font-weight: 700;
  color: #64748b;
  cursor: pointer;
  transition: all 0.15s;
  white-space: nowrap;
}
.width-chip:hover { border-color: #6366f1; color: #6366f1; }
.width-chip.active { background: #6366f1; color: white; border-color: #6366f1; }

/* Grid */
.picker-grid {
  flex: 1;
  overflow-y: auto;
  padding: 1.25rem 1.5rem;
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(160px, 1fr));
  gap: 1rem;
  align-content: start;
}

.picker-item {
  border: 2px solid #e2e8f0;
  border-radius: 8px;
  overflow: hidden;
  cursor: pointer;
  transition: all 0.15s;
  position: relative;
  background: #f8fafc;
}
.picker-item:hover { border-color: #a5b4fc; }
.picker-item.selected { border-color: #6366f1; box-shadow: 0 0 0 3px rgba(99,102,241,0.2); }

.picker-thumb {
  width: 100%;
  height: 110px;
  object-fit: cover;
  display: block;
  background: #e2e8f0;
}

.picker-item-info {
  padding: 0.5rem 0.6rem;
  display: flex;
  flex-direction: column;
  gap: 0.15rem;
}

.picker-filename {
  font-size: 0.72rem;
  font-weight: 600;
  color: #334155;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
}

.picker-alt {
  font-size: 0.68rem;
  color: #94a3b8;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
}

.picker-check {
  position: absolute;
  top: 6px;
  right: 6px;
  width: 22px;
  height: 22px;
  background: #6366f1;
  color: white;
  border-radius: 50%;
  font-size: 0.75rem;
  font-weight: 800;
  display: flex;
  align-items: center;
  justify-content: center;
}

.picker-empty {
  grid-column: 1 / -1;
  text-align: center;
  color: #94a3b8;
  font-size: 0.9rem;
  padding: 3rem 1rem;
}

/* Footer */
.picker-footer {
  display: flex;
  justify-content: flex-end;
  gap: 0.75rem;
  padding: 1rem 1.5rem;
  border-top: 1px solid #e2e8f0;
  flex-shrink: 0;
}

.btn-cancel {
  padding: 0.55rem 1.25rem;
  background: #f1f5f9;
  border: 1px solid #e2e8f0;
  border-radius: 6px;
  font-weight: 600;
  font-size: 0.875rem;
  cursor: pointer;
  color: #475569;
  transition: all 0.2s;
}
.btn-cancel:hover { background: #e2e8f0; }

.btn-select {
  padding: 0.55rem 1.5rem;
  background: #6366f1;
  border: none;
  border-radius: 6px;
  font-weight: 700;
  font-size: 0.875rem;
  cursor: pointer;
  color: white;
  transition: all 0.2s;
}
.btn-select:hover:not(:disabled) { background: #4f46e5; }
.btn-select:disabled { opacity: 0.4; cursor: not-allowed; }
</style>
