<template>
  <div class="section-editor-fields" :class="{ 'is-nested': isNested }">
    <div v-for="(value, key) in modelValue" :key="key" class="field-item">
      <!-- Skip the 'type' field as it's the component identifier -->
      <template v-if="key !== 'type'">

        <!-- Case 1: Simple Object (recursive editor) -->
        <div v-if="isObject(value) && !isArray(value)" class="nested-group">
          <label class="field-label nested-label">{{ formatLabel(key) }}</label>
          <SectionEditor :modelValue="value" @update:modelValue="(newVal) => updateNested(key, newVal)"
            :isNested="true" />
        </div>

        <!-- Case 2: Array (list of items, like Features or ExpertiseGrid items) -->
        <div v-else-if="isArray(value)" class="array-group">
          <div class="flex-between mb-2">
            <label class="field-label">{{ formatLabel(key) }}</label>
            <div class="flex gap-2">
              <button v-if="isArrayOfImages(key, value)" class="btn-bulk-add" @click="openBulkPicker(key)">
                📷 Add Multiple
              </button>
              <button class="btn-icon-add" @click="addItem(key)">+ Add Item</button>
            </div>
          </div>

          <div class="array-items">
            <div v-for="(item, index) in value" :key="index" class="array-item-card">
              <div class="array-item-header">
                <div class="flex items-center gap-2">
                  <span class="item-index">#{{ index + 1 }}</span>
                  <img v-if="getItemImage(item)" :src="getItemImage(item)" class="item-thumbnail-mini" />
                </div>
                <button class="btn-delete-small" @click="removeItem(key, index)">Remove</button>
              </div>
              <!-- Primitive items (strings / numbers) get a plain input -->
              <input v-if="isPrimitive(item)" type="text" class="primitive-input" :value="item"
                @input="(e) => updateArrayItem(key, index, e.target.value)" />
              <!-- Object items recurse into the editor as before -->
              <SectionEditor v-else :modelValue="item"
                @update:modelValue="(newVal) => updateArrayItem(key, index, newVal)" :isNested="true" />
            </div>
          </div>
        </div>

        <!-- Case 3: Simple Fields (Text, Textarea, Select) -->
        <div v-else class="form-group">
          <label class="field-label">{{ formatLabel(key) }}</label>

          <!-- Special Case: Theme / Navbar / Footer selectors -->
          <select v-if="isThemeField(key)" :value="value" @change="(e) => updateField(key, e.target.value)">
            <option v-for="opt in themeOptions(key)" :key="opt" :value="opt">{{ opt }}</option>
          </select>

          <!-- Image field — MUST come before isLongText so URLs don't fall through to textarea -->
          <div v-else-if="isImageField(key)" class="image-field">
            <!-- Current image preview -->
            <div v-if="value" class="image-preview-wrap">
              <img :src="value" class="image-preview" alt="Current image" @click="previewImage(value)" />
              <button class="image-clear" @click="updateField(key, '')" title="Remove image">&times;</button>
            </div>

            <!-- Choose button -->
            <button class="choose-btn" @click="openPicker(key)">
              {{ value ? '↺ Change Image' : '+ Choose from Library' }}
            </button>
          </div>

          <!-- Color Picker for color fields -->
          <div v-else-if="key.toLowerCase().includes('color')" class="color-picker-input">
            <input type="color" :value="value" @input="(e) => updateField(key, e.target.value)" />
            <input type="text" :value="value" @input="(e) => updateField(key, e.target.value)" />
          </div>

          <!-- Textarea for long content -->
          <textarea v-else-if="isLongText(key, value)" :value="value" @input="(e) => updateField(key, e.target.value)"
            rows="3"></textarea>

          <!-- Standard Text Input -->
          <input v-else type="text" :value="value" @input="(e) => updateField(key, e.target.value)" />
        </div>

      </template>
    </div>
  </div>

  <!-- Media Picker modal — rendered once per editor instance -->
  <AdminMediaPicker :show="pickerOpen" :multiple="isBulkMode" @close="pickerOpen = false" @select="onMediaSelected" />
</template>

<script setup>
const props = defineProps({
  modelValue: { type: Object, required: true },
  isNested: { type: Boolean, default: false }
})

const emit = defineEmits(['update:modelValue'])

const isObject = (val) => val && typeof val === 'object'
const isArray = (val) => Array.isArray(val)
const isPrimitive = (val) => typeof val === 'string' || typeof val === 'number' || typeof val === 'boolean'

const formatLabel = (str) => {
  // Convert camelCase to Title Case with spaces
  const result = str.replace(/([A-Z])/g, " $1")
  return result.charAt(0).toUpperCase() + result.slice(1)
}

const isLongText = (key, value) => {
  const longKeys = ['subtitle', 'description', 'content', 'text', 'bio', 'summary']
  return longKeys.includes(key.toLowerCase()) || (typeof value === 'string' && value.length > 60)
}

const isThemeField = (key) => ['theme', 'navbarType', 'footerType', 'layout', 'displayClass', 'imageFit', 'shape', 'variant', 'alignment', 'fontSize'].includes(key)
const isImageField = (key) => ['image', 'avatar', 'src', 'thumbnail', 'banner', 'cover', 'photo', 'logo', 'background'].includes(key.toLowerCase())

const themeOptions = (key) => {
  if (key === 'theme') return ['Light', 'Dark', 'Glass']
  if (key === 'navbarType') return ['Standard', 'Centered', 'Floating']
  if (key === 'footerType') return ['Light', 'Dark']
  if (key === 'displayClass') return ['image-text', 'bg-block', 'dark-block', 'image-text-alt']
  if (key === 'imageFit') return ['cover', 'contain', 'fill', 'scale-down']
  if (key === 'shape') return ['Square', 'Rounded', 'Pill']
  if (key === 'variant') return ['Primary', 'Secondary', 'Outline']
  if (key === 'alignment') return ['Left', 'Center', 'Right']
  if (key === 'fontSize') return ['Medium', 'Large', 'XL']
  if (key === 'layout') return ['Image Right', 'Image Left']
  return ['Default']
}

// Update handlers
const updateField = (key, value) => {
  const updated = { ...props.modelValue, [key]: value }
  emit('update:modelValue', updated)
}

const previewImage = (value) => {
  window.open(value, '_blank')
}

const updateNested = (key, newVal) => {
  const updated = { ...props.modelValue, [key]: newVal }
  emit('update:modelValue', updated)
}

const updateArrayItem = (key, index, newVal) => {
  const arr = [...props.modelValue[key]]
  arr[index] = newVal
  const updated = { ...props.modelValue, [key]: arr }
  emit('update:modelValue', updated)
}

const addItem = (key) => {
  const arr = [...props.modelValue[key]]
  const parentType = props.modelValue.type

  if (arr.length > 0) {
    // Clone existing item structure
    const template = JSON.parse(JSON.stringify(arr[0]))
    const reset = (obj) => {
      Object.keys(obj).forEach(k => {
        if (typeof obj[k] === 'string') obj[k] = ''
        else if (typeof obj[k] === 'object' && obj[k] !== null) reset(obj[k])
      })
    }
    reset(template)
    arr.push(template)
  } else {
    // Smart Defaults for empty arrays
    if (parentType === 'CarouselSection') {
      arr.push({ image: '' })
    } else if (parentType === 'PortfolioGrid') {
      arr.push({ title: '', category: '', image: '' })
    } else if (parentType === 'ExpertiseGrid') {
      arr.push({ icon: 'Star', title: '', description: '' })
    } else if (parentType === 'CtaGroup') {
      arr.push({ label: 'NEW BUTTON', link: '/', variant: 'Primary', shape: 'Rounded' })
    } else {
      arr.push({ title: 'New Item', description: '' })
    }
  }
  updateField(key, arr)
}

const removeItem = (key, index) => {
  if (!confirm('Remove this item?')) return
  const arr = [...props.modelValue[key]]
  arr.splice(index, 1)
  updateField(key, arr)
}

// ─── Image Picker ──────────────────────────────────────────────────────────────
const pickerOpen = ref(false)
const pickerTarget = ref('')  // which field key the picker is for
const isBulkMode = ref(false)

const openPicker = (key) => {
  pickerTarget.value = key
  isBulkMode.value = false
  pickerOpen.value = true
}

const openBulkPicker = (key) => {
  pickerTarget.value = key
  isBulkMode.value = true
  pickerOpen.value = true
}

const onMediaSelected = (item) => {
  if (isBulkMode.value && isArray(item)) {
    // Bulk mode returns an array of image objects
    const currentItems = [...props.modelValue[pickerTarget.value]]
    item.forEach(img => {
      // Create a new item matching the existing structure
      if (currentItems.length > 0 && typeof currentItems[0] === 'object') {
        const newItem = JSON.parse(JSON.stringify(currentItems[0]))
        // Key logic: find 'image' or 'src' and update it
        const imgKey = Object.keys(newItem).find(k => isImageField(k))
        if (imgKey) newItem[imgKey] = img.url
        currentItems.push(newItem)
      } else {
        // Just push the URL if it's a simple array
        currentItems.push(img.url)
      }
    })
    updateField(pickerTarget.value, currentItems)
  } else {
    updateField(pickerTarget.value, item.url)
  }
}

const isArrayOfImages = (key, value) => {
  if (!isArray(value)) return false
  if (isImageField(key)) return true 
  if (value.length > 0) {
    const first = value[0]
    if (typeof first === 'object') {
      return Object.keys(first).some(k => isImageField(k))
    }
  }
  return false
}

const getItemImage = (item) => {
  if (typeof item === 'string') return isImageField('image') ? item : null
  if (typeof item === 'object') {
    const key = Object.keys(item).find(k => isImageField(k))
    return key ? item[key] : null
  }
  return null
}
</script>

<style scoped>
.section-editor-fields {
  display: flex;
  flex-direction: column;
  gap: 1.25rem;
}

.is-nested {
  padding-left: 1rem;
  border-left: 2px solid #f1f5f9;
  gap: 1rem;
}

.field-label {
  display: block;
  font-size: 0.75rem;
  font-weight: 700;
  color: #64748b;
  text-transform: uppercase;
  letter-spacing: 0.025em;
  margin-bottom: 0.5rem;
}

.nested-label {
  color: #4f46e5;
  margin-bottom: 1rem;
}

.form-group input,
.form-group select,
.form-group textarea {
  width: 100%;
  padding: 0.6rem 0.8rem;
  border: 1px solid #e2e8f0;
  border-radius: 6px;
  font-size: 0.9rem;
  background: #f8fafc;
  outline: none;
  transition: all 0.2s;
}

/* Inline input for primitive (string) array items */
.primitive-input {
  width: 100%;
  padding: 0.6rem 0.8rem;
  border: 1px solid #e2e8f0;
  border-radius: 6px;
  font-size: 0.9rem;
  background: #f8fafc;
  outline: none;
  transition: all 0.2s;
}

.primitive-input:focus {
  border-color: #6366f1;
  background: white;
  box-shadow: 0 0 0 3px rgba(99, 102, 241, 0.1);
}

.form-group input:focus,
.form-group select:focus,
.form-group textarea:focus {
  border-color: #6366f1;
  background: white;
  box-shadow: 0 0 0 3px rgba(99, 102, 241, 0.1);
}

/* ── Image field ── */
.image-field {
  display: flex;
  flex-direction: column;
  gap: 0.6rem;
}

.image-preview-wrap {
  position: relative;
  display: inline-block;
}

.image-preview {
  width: 100%;
  max-height: 160px;
  object-fit: cover;
  border-radius: 6px;
  border: 1px solid #e2e8f0;
  display: block;
}

.image-clear {
  position: absolute;
  top: 4px;
  right: 4px;
  width: 22px;
  height: 22px;
  border-radius: 50%;
  background: rgba(0, 0, 0, 0.55);
  color: white;
  border: none;
  cursor: pointer;
  font-size: 0.9rem;
  line-height: 1;
  display: flex;
  align-items: center;
  justify-content: center;
}

/* Choose from Library button */
.choose-btn {
  width: 100%;
  padding: 0.65rem 1rem;
  background: #f1f5f9;
  border: 1px dashed #cbd5e1;
  border-radius: 6px;
  font-size: 0.82rem;
  font-weight: 600;
  color: #4f46e5;
  cursor: pointer;
  transition: all 0.2s;
  text-align: center;
}

.choose-btn:hover {
  background: #eef2ff;
  border-color: #6366f1;
}

.nested-group {
  margin-top: 0.5rem;
  padding: 1rem;
  background: #f8fafc;
  border-radius: 8px;
  border: 1px solid #e2e8f0;
}

.array-group {
  margin-top: 1rem;
}

.array-items {
  display: flex;
  flex-direction: column;
  gap: 1rem;
}

.array-item-card {
  background: white;
  border: 1px solid #e2e8f0;
  border-radius: 8px;
  padding: 1rem;
  position: relative;
}

.array-item-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 1rem;
  padding-bottom: 0.5rem;
  border-bottom: 1px dashed #e2e8f0;
}

.item-index {
  font-size: 0.7rem;
  font-weight: 800;
  color: #94a3b8;
}

.btn-delete-small {
  background: none;
  border: none;
  color: #ef4444;
  font-size: 0.75rem;
  font-weight: 600;
  cursor: pointer;
  padding: 0.25rem 0.5rem;
}

.btn-icon-add {
  background: #f1f5f9;
  border: 1px solid #e2e8f0;
  padding: 0.25rem 0.75rem;
  border-radius: 4px;
  font-size: 0.75rem;
  font-weight: 700;
  cursor: pointer;
  transition: all 0.2s;
  white-space: nowrap;
}

.btn-bulk-add {
  background: #eef2ff;
  border: 1px solid #c7d2fe;
  color: #4f46e5;
  padding: 0.25rem 0.75rem;
  border-radius: 4px;
  font-size: 0.75rem;
  font-weight: 700;
  cursor: pointer;
  transition: all 0.2s;
  white-space: nowrap;
}

.btn-bulk-add:hover {
  background: #e0e7ff;
}

.btn-icon-add:hover {
  background: #e2e8f0;
}

.item-thumbnail-mini {
  width: 24px;
  height: 24px;
  border-radius: 4px;
  object-fit: cover;
  border: 1px solid #e2e8f0;
}

.color-picker-input {
  display: flex;
  gap: 0.5rem;
}

.color-picker-input input[type="color"] {
  width: 40px;
  height: 40px;
  padding: 0;
  cursor: pointer;
}

.flex-between {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.mb-2 {
  margin-bottom: 0.5rem;
}
</style>
