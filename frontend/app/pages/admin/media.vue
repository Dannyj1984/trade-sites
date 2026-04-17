<template>
  <div class="media-page">

    <!-- Toolbar -->
    <div class="media-toolbar">
      <h3 class="section-title">Your Images</h3>
      <button class="btn-upload" @click="showUploadModal = true">
        + Upload Image
      </button>
    </div>

    <!-- Empty state -->
    <div v-if="!loading && items.length === 0" class="empty-state">
      <div class="empty-icon">🖼️</div>
      <p>No images yet. Upload your first image above.</p>
    </div>

    <!-- Loading -->
    <div v-if="loading" class="grid-loading">Loading library...</div>

    <!-- Grid -->
    <div v-if="!loading && items.length" class="media-grid">
      <div v-for="item in items" :key="item.id" class="media-card">
        <div class="media-thumb-wrap">
          <img :src="item.url" :alt="item.altText" class="media-thumb" />
          <div class="media-overlay">
            <button class="overlay-btn" @click="copyUrl(item.url)" title="Copy URL">📋</button>
            <button class="overlay-btn delete" @click="confirmDelete(item)" title="Delete">🗑</button>
          </div>
        </div>

        <!-- Alt text — click to edit -->
        <div class="media-info">
          <div v-if="editingId === item.id" class="alt-edit-row">
            <input
              v-model="editAlt"
              class="alt-input"
              placeholder="Alt text..."
              @keyup.enter="saveAlt(item)"
              @keyup.escape="cancelEdit"
              ref="altInputRef"
            />
            <button class="btn-save-alt" @click="saveAlt(item)">✓</button>
            <button class="btn-cancel-alt" @click="cancelEdit">✕</button>
          </div>
          <div v-else class="alt-display" @click="startEdit(item)">
            <span class="alt-text">{{ item.altText || 'Add alt text…' }}</span>
            <span class="edit-hint">✏️</span>
          </div>
          <span class="file-meta">{{ formatSize(item.fileSize) }} · {{ item.contentType.split('/')[1]?.toUpperCase() }}</span>
        </div>
      </div>
    </div>

    <!-- Copy toast -->
    <div v-if="copyToast" class="copy-toast">✓ URL copied to clipboard</div>

    <!-- Upload modal -->
    <Teleport to="body">
      <div v-if="showUploadModal" class="modal-backdrop" @click.self="showUploadModal = false">
        <div class="upload-modal">
          <div class="modal-header">
            <h3>Upload Image</h3>
            <button class="modal-close" @click="showUploadModal = false">&times;</button>
          </div>

          <label
            class="drop-zone"
            :class="{ dragging: isDragging, 'has-file': pendingFile }"
            @dragover.prevent="isDragging = true"
            @dragleave.prevent="isDragging = false"
            @drop.prevent="onDrop"
          >
            <input type="file" accept="image/*" @change="onFileSelect" hidden />
            <div v-if="pendingFile" class="file-preview">
              <img :src="previewUrl" class="preview-img" />
              <span class="file-name">{{ pendingFile.name }}</span>
            </div>
            <div v-else class="drop-hint">
              <span class="drop-icon">📁</span>
              <strong>Click to choose</strong> or drag & drop an image here<br />
              <small>PNG, JPG, WebP, GIF — max 30 MB · saved as WebP</small>
            </div>
          </label>

          <div class="modal-field">
            <label class="field-label">Alt Text <span class="optional">(recommended)</span></label>
            <input v-model="pendingAlt" class="modal-input" placeholder="Describe the image for accessibility..." />
          </div>

          <div class="modal-field">
            <label class="field-label">Max Width <span class="optional">(default: 1920px — applied on save)</span></label>
            <div class="width-presets">
              <button
                v-for="preset in widthPresets"
                :key="preset.value ?? 'orig'"
                class="preset-btn"
                :class="{ active: pendingMaxWidth === preset.value }"
                @click="pendingMaxWidth = preset.value"
              >
                {{ preset.label }}
              </button>
            </div>
            <div v-if="pendingMaxWidth !== null" class="custom-width-row">
              <input
                type="number"
                class="modal-input"
                v-model.number="pendingMaxWidth"
                min="100"
                max="8000"
                step="100"
                placeholder="e.g. 1200"
              />
              <span class="width-unit">px</span>
            </div>
          </div>

          <div class="modal-footer">
            <button class="btn-cancel" @click="showUploadModal = false">Cancel</button>
            <button class="btn-do-upload" :disabled="!pendingFile || isUploading" @click="doUpload">
              <span v-if="isUploading"><span class="upload-spin"></span> Uploading...</span>
              <span v-else>Upload</span>
            </button>
          </div>
        </div>
      </div>
    </Teleport>

  </div>
</template>

<script setup>
import { ref, nextTick } from 'vue'
definePageMeta({ layout: 'admin' })

const { fetchMedia, uploadMedia, updateAltText, deleteMedia } = useMedia()

const items        = ref([])
const loading      = ref(true)
const copyToast    = ref(false)

// Upload modal state
const showUploadModal = ref(false)
const pendingFile     = ref(null)
const pendingAlt      = ref('')
const pendingMaxWidth = ref(1920) // null = original size, number = resize to this width
const previewUrl      = ref('')
const isDragging      = ref(false)
const isUploading     = ref(false)

const widthPresets = [
  { label: '800px',     value: 800  },
  { label: '1200px',    value: 1200 },
  { label: '1920px',    value: 1920 },
  { label: 'Original',  value: null },
]

// Alt text editing
const editingId   = ref(null)
const editAlt     = ref('')
const altInputRef = ref(null)

const load = async () => {
  loading.value = true
  try { items.value = await fetchMedia() }
  finally { loading.value = false }
}

await load()

// ─── Upload ──────────────────
const setFile = (file) => {
  pendingFile.value = file
  previewUrl.value = URL.createObjectURL(file)
}

const onFileSelect = (e) => {
  const f = e.target.files?.[0]
  if (f) setFile(f)
}

const onDrop = (e) => {
  isDragging.value = false
  const f = e.dataTransfer?.files?.[0]
  if (f) setFile(f)
}

const doUpload = async () => {
  if (!pendingFile.value) return
  isUploading.value = true
  try {
    const saved = await uploadMedia(pendingFile.value, pendingAlt.value, pendingMaxWidth.value ?? undefined)
    items.value.unshift(saved)
    showUploadModal.value = false
    pendingFile.value = null
    pendingAlt.value = ''
    pendingMaxWidth.value = 1920
    previewUrl.value = ''
  } catch (e) {
    alert('Upload failed — check the console.')
    console.error(e)
  } finally {
    isUploading.value = false
  }
}

// ─── Alt text editing ─────────
const startEdit = async (item) => {
  editingId.value = item.id
  editAlt.value = item.altText || ''
  await nextTick()
  altInputRef.value?.focus()
}

const cancelEdit = () => { editingId.value = null }

const saveAlt = async (item) => {
  try {
    await updateAltText(item.id, editAlt.value)
    item.altText = editAlt.value
  } catch (e) { console.error(e) }
  finally { editingId.value = null }
}

// ─── Delete ───────────────────
const confirmDelete = async (item) => {
  if (!confirm(`Delete "${item.fileName}"? This cannot be undone.`)) return
  try {
    await deleteMedia(item.id)
    items.value = items.value.filter(i => i.id !== item.id)
  } catch (e) { alert('Delete failed.'); console.error(e) }
}

// ─── Copy URL ─────────────────
const copyUrl = async (url) => {
  await navigator.clipboard.writeText(url)
  copyToast.value = true
  setTimeout(() => { copyToast.value = false }, 2000)
}

// ─── Helpers ──────────────────
const formatSize = (bytes) => {
  if (!bytes) return ''
  if (bytes < 1024) return `${bytes} B`
  if (bytes < 1024 * 1024) return `${(bytes / 1024).toFixed(1)} KB`
  return `${(bytes / (1024 * 1024)).toFixed(1)} MB`
}
</script>

<style scoped>
.media-page { padding: 0; }

/* Toolbar */
.media-toolbar {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 1.5rem;
}

.section-title {
  font-size: 1rem;
  font-weight: 700;
  color: #1e293b;
  margin: 0;
}

.btn-upload {
  padding: 0.55rem 1.25rem;
  background: #6366f1;
  color: white;
  border: none;
  border-radius: 6px;
  font-weight: 700;
  font-size: 0.875rem;
  cursor: pointer;
  transition: background 0.2s;
}
.btn-upload:hover { background: #4f46e5; }

/* Grid */
.media-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(190px, 1fr));
  gap: 1rem;
}

.media-card {
  background: white;
  border: 1px solid #e2e8f0;
  border-radius: 10px;
  overflow: hidden;
  transition: box-shadow 0.2s;
}
.media-card:hover { box-shadow: 0 4px 12px rgba(0,0,0,0.08); }

.media-thumb-wrap {
  position: relative;
  aspect-ratio: 4/3;
  background: #f1f5f9;
  overflow: hidden;
}

.media-thumb {
  width: 100%;
  height: 100%;
  object-fit: cover;
  display: block;
  transition: transform 0.2s;
}
.media-card:hover .media-thumb { transform: scale(1.03); }

.media-overlay {
  position: absolute;
  inset: 0;
  background: rgba(0,0,0,0.45);
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 0.75rem;
  opacity: 0;
  transition: opacity 0.2s;
}
.media-thumb-wrap:hover .media-overlay { opacity: 1; }

.overlay-btn {
  background: white;
  border: none;
  border-radius: 6px;
  padding: 0.4rem 0.6rem;
  font-size: 1rem;
  cursor: pointer;
  transition: transform 0.15s;
}
.overlay-btn:hover { transform: scale(1.1); }
.overlay-btn.delete { background: #fee2e2; }

/* Info row */
.media-info {
  padding: 0.75rem;
  display: flex;
  flex-direction: column;
  gap: 0.25rem;
}

.alt-display {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 0.4rem;
  cursor: pointer;
  border-radius: 4px;
  padding: 0.2rem 0.4rem;
  transition: background 0.15s;
}
.alt-display:hover { background: #f1f5f9; }

.alt-text {
  font-size: 0.8rem;
  color: #334155;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
  flex: 1;
}

.edit-hint { font-size: 0.7rem; color: #94a3b8; }

.alt-edit-row {
  display: flex;
  gap: 0.3rem;
  align-items: center;
}

.alt-input {
  flex: 1;
  padding: 0.3rem 0.5rem;
  border: 1px solid #6366f1;
  border-radius: 4px;
  font-size: 0.8rem;
  outline: none;
}

.btn-save-alt, .btn-cancel-alt {
  border: none;
  background: none;
  cursor: pointer;
  font-size: 0.9rem;
  padding: 0.2rem;
}
.btn-save-alt { color: #10b981; }
.btn-cancel-alt { color: #ef4444; }

.file-meta {
  font-size: 0.68rem;
  color: #94a3b8;
  padding: 0 0.4rem;
}

/* Empty / loading */
.empty-state {
  text-align: center;
  padding: 5rem 2rem;
  color: #94a3b8;
}
.empty-icon { font-size: 3rem; margin-bottom: 1rem; }
.grid-loading { color: #94a3b8; padding: 2rem; text-align: center; }

/* Copy toast */
.copy-toast {
  position: fixed;
  bottom: 2rem;
  right: 2rem;
  background: #0f172a;
  color: white;
  padding: 0.75rem 1.25rem;
  border-radius: 8px;
  font-size: 0.875rem;
  font-weight: 600;
  z-index: 9999;
  animation: fadeup 0.3s ease;
}
@keyframes fadeup {
  from { opacity: 0; transform: translateY(8px); }
  to   { opacity: 1; transform: translateY(0); }
}

/* Upload modal */
.modal-backdrop {
  position: fixed;
  inset: 0;
  background: rgba(0,0,0,0.5);
  backdrop-filter: blur(4px);
  z-index: 1000;
  display: flex;
  align-items: center;
  justify-content: center;
}

.upload-modal {
  background: white;
  border-radius: 12px;
  width: 520px;
  max-width: 95vw;
  padding: 2rem;
  box-shadow: 0 25px 50px rgba(0,0,0,0.2);
  display: flex;
  flex-direction: column;
  gap: 1.25rem;
}

.modal-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.modal-header h3 {
  font-size: 1.1rem;
  font-weight: 700;
  color: #0f172a;
  margin: 0;
}

.modal-close {
  background: none;
  border: none;
  font-size: 1.5rem;
  color: #94a3b8;
  cursor: pointer;
  line-height: 1;
}
.modal-close:hover { color: #0f172a; }

/* Drop zone */
.drop-zone {
  display: flex;
  align-items: center;
  justify-content: center;
  min-height: 180px;
  border: 2px dashed #cbd5e1;
  border-radius: 8px;
  cursor: pointer;
  text-align: center;
  padding: 1.5rem;
  transition: all 0.2s;
  background: #f8fafc;
  color: #64748b;
  font-size: 0.9rem;
}
.drop-zone:hover, .drop-zone.dragging { border-color: #6366f1; background: #eef2ff; color: #4338ca; }
.drop-zone.has-file { border-color: #10b981; background: #f0fdf4; }

.drop-icon { font-size: 2rem; display: block; margin-bottom: 0.75rem; }
.drop-hint { display: flex; flex-direction: column; align-items: center; gap: 0.4rem; }

.file-preview {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 0.75rem;
}
.preview-img {
  max-height: 120px;
  max-width: 100%;
  border-radius: 6px;
  object-fit: contain;
}
.file-name { font-size: 0.8rem; color: #475569; font-weight: 600; }

.modal-field { display: flex; flex-direction: column; gap: 0.5rem; }

.field-label {
  font-size: 0.8rem;
  font-weight: 700;
  color: #475569;
  text-transform: uppercase;
  letter-spacing: 0.03em;
}
.optional { text-transform: none; font-weight: 400; color: #94a3b8; }

.width-presets {
  display: flex;
  gap: 0.5rem;
  flex-wrap: wrap;
  margin-bottom: 0.5rem;
}

.preset-btn {
  padding: 0.35rem 0.85rem;
  border: 1px solid #e2e8f0;
  border-radius: 6px;
  background: #f8fafc;
  font-size: 0.8rem;
  font-weight: 600;
  color: #475569;
  cursor: pointer;
  transition: all 0.15s;
}
.preset-btn:hover { border-color: #6366f1; color: #6366f1; background: #eef2ff; }
.preset-btn.active { background: #6366f1; color: white; border-color: #6366f1; }

.custom-width-row {
  display: flex;
  align-items: center;
  gap: 0.5rem;
}

.width-unit {
  font-size: 0.85rem;
  color: #64748b;
  font-weight: 600;
  white-space: nowrap;
}

.modal-input {
  padding: 0.65rem 0.9rem;
  border: 1px solid #e2e8f0;
  border-radius: 6px;
  font-size: 0.9rem;
  outline: none;
  transition: all 0.2s;
}
.modal-input:focus { border-color: #6366f1; box-shadow: 0 0 0 3px rgba(99,102,241,0.1); }

.modal-footer {
  display: flex;
  justify-content: flex-end;
  gap: 0.75rem;
  padding-top: 0.5rem;
  border-top: 1px solid #f1f5f9;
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

.btn-do-upload {
  padding: 0.55rem 1.5rem;
  background: #6366f1;
  border: none;
  border-radius: 6px;
  font-weight: 700;
  font-size: 0.875rem;
  cursor: pointer;
  color: white;
  display: flex;
  align-items: center;
  gap: 0.5rem;
  transition: all 0.2s;
}
.btn-do-upload:hover:not(:disabled) { background: #4f46e5; }
.btn-do-upload:disabled { opacity: 0.45; cursor: not-allowed; }

.upload-spin {
  width: 12px;
  height: 12px;
  border: 2px solid rgba(255,255,255,0.4);
  border-top-color: white;
  border-radius: 50%;
  animation: spin 0.6s linear infinite;
  display: inline-block;
}
@keyframes spin { to { transform: rotate(360deg); } }
</style>
