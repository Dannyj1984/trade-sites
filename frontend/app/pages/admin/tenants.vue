<template>
  <div class="tenants-page admin-card">
    <!-- Toolbar -->
    <div class="media-toolbar">
      <h3 class="section-title">Manage Tenants</h3>
      <button class="btn-upload" @click="showAddModal = true">
        + Add Tenant
      </button>
    </div>

    <!-- Error/States -->
    <div v-if="error" class="error-state">{{ error }}</div>
    <div v-if="loading" class="grid-loading">Loading tenants...</div>

    <!-- Tenants Table -->
    <div v-if="!loading && !error" class="tenants-table-wrap">
      <table class="tenants-table">
        <thead>
          <tr>
            <th>Tenant Hub / Domain</th>
            <th>Primary Admin</th>
            <th>Last Updated</th>
            <th>Status</th>
            <th>Actions</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="tenant in tenants" :key="tenant.tenantId">
            <td class="font-bold">{{ tenant.tenantId }}</td>
            <td class="text-sm text-gray-500">{{ tenant.adminEmail || 'No admin' }}</td>
            <td class="text-sm text-gray-500">{{ new Date(tenant.updatedAt).toLocaleDateString() }}</td>
            <td>
              <span class="status-badge" :class="tenant.isActive ? 'active' : 'inactive'">
                {{ tenant.isActive ? 'Active' : 'Inactive' }}
              </span>
            </td>
            <td>
              <button
                class="btn-toggle"
                :class="tenant.isActive ? 'btn-deactivate' : 'btn-activate'"
                @click="toggleStatus(tenant)"
                :disabled="toggling === tenant.tenantId"
              >
                <span v-if="toggling === tenant.tenantId" class="upload-spin"></span>
                <span v-else>{{ tenant.isActive ? 'Deactivate' : 'Activate' }}</span>
              </button>
            </td>
          </tr>
        </tbody>
      </table>
    </div>

    <!-- Add Tenant Modal -->
    <Teleport to="body">
      <div v-if="showAddModal" class="modal-backdrop" @click.self="showAddModal = false">
        <div class="upload-modal">
          <div class="modal-header">
            <h3>Add New Tenant</h3>
            <button class="modal-close" @click="showAddModal = false">&times;</button>
          </div>

          <form @submit.prevent="createTenant" class="tenant-form">
            <div class="modal-field">
              <label class="field-label">Tenant Domain</label>
              <input v-model="form.tenantId" class="modal-input" placeholder="e.g. client.com" required />
            </div>

            <div class="modal-field">
              <label class="field-label">Site Name</label>
              <input v-model="form.siteName" class="modal-input" placeholder="e.g. My Website" required />
            </div>

            <div class="modal-field">
              <label class="field-label">Admin Email</label>
              <input v-model="form.adminEmail" type="email" class="modal-input" placeholder="admin@client.com" required />
            </div>

            <div class="modal-field">
              <label class="field-label">Admin Password</label>
              <input v-model="form.adminPassword" type="password" class="modal-input" placeholder="Initial password..." required minlength="6" />
            </div>

            <div v-if="formError" class="form-error">{{ formError }}</div>

            <div class="modal-footer">
              <button type="button" class="btn-cancel" @click="showAddModal = false" :disabled="isSubmitting">Cancel</button>
              <button type="submit" class="btn-do-upload" :disabled="isSubmitting">
                <span v-if="isSubmitting"><span class="upload-spin"></span> Creating...</span>
                <span v-else>Create Tenant</span>
              </button>
            </div>
          </form>
        </div>
      </div>
    </Teleport>

  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
definePageMeta({ layout: 'admin' })

const { getAuthHeaders, isSuperAdmin } = useAdminAuth()
const router = useRouter()

const tenants = ref([])
const loading = ref(true)
const error = ref('')
const toggling = ref(null)

const showAddModal = ref(false)
const isSubmitting = ref(false)
const formError = ref('')
const form = ref({
  tenantId: '',
  siteName: '',
  adminEmail: '',
  adminPassword: ''
})

onMounted(() => {
  if (!isSuperAdmin.value) {
    router.push('/admin')
    return
  }
  loadTenants()
})

const loadTenants = async () => {
  loading.value = true
  error.value = ''
  try {
    const res = await $fetch('http://localhost:5023/api/admin/tenants', {
      headers: getAuthHeaders()
    })
    tenants.value = res
  } catch (err) {
    console.error(err)
    error.value = 'Failed to load tenants'
  } finally {
    loading.value = false
  }
}

const toggleStatus = async (tenant) => {
  toggling.value = tenant.tenantId
  const newStatus = !tenant.isActive
  try {
    await $fetch(`http://localhost:5023/api/admin/tenants/${tenant.tenantId}/status`, {
      method: 'PATCH',
      headers: getAuthHeaders(),
      body: { isActive: newStatus }
    })
    tenant.isActive = newStatus
  } catch (err) {
    alert('Failed to update tenant status')
    console.error(err)
  } finally {
    toggling.value = null
  }
}

const createTenant = async () => {
  isSubmitting.value = true
  formError.value = ''
  
  if (form.value.tenantId.startsWith('www.')) {
    form.value.tenantId = form.value.tenantId.replace('www.', '')
  }

  try {
    await $fetch('http://localhost:5023/api/admin/tenants', {
      method: 'POST',
      headers: getAuthHeaders(),
      body: form.value
    })
    
    // Refresh list
    await loadTenants()
    
    // Reset and close modal
    showAddModal.value = false
    form.value = { tenantId: '', siteName: '', adminEmail: '', adminPassword: '' }
  } catch (err) {
    console.error(err)
    formError.value = err.data?.error || 'Failed to create tenant. Does it already exist?'
  } finally {
    isSubmitting.value = false
  }
}
</script>

<style scoped>
.tenants-page {
  padding: 2rem;
}

.media-toolbar {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 2rem;
}

.section-title {
  font-size: 1.2rem;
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

.tenants-table-wrap {
  overflow-x: auto;
}

.tenants-table {
  width: 100%;
  border-collapse: collapse;
  text-align: left;
}

.tenants-table th,
.tenants-table td {
  padding: 1rem;
  border-bottom: 1px solid #e2e8f0;
}

.tenants-table th {
  background: #f8fafc;
  font-weight: 600;
  color: #475569;
  font-size: 0.85rem;
  text-transform: uppercase;
  letter-spacing: 0.05em;
}

.font-bold {
  font-weight: 600;
  color: #0f172a;
}

.text-sm { font-size: 0.875rem; }
.text-gray-500 { color: #64748b; }

.status-badge {
  padding: 0.25rem 0.75rem;
  border-radius: 9999px;
  font-size: 0.75rem;
  font-weight: 600;
  text-transform: uppercase;
  letter-spacing: 0.05em;
}

.status-badge.active {
  background: #d1fae5;
  color: #065f46;
}

.status-badge.inactive {
  background: #fee2e2;
  color: #991b1b;
}

.btn-toggle {
  padding: 0.4rem 0.8rem;
  border-radius: 6px;
  font-size: 0.8rem;
  font-weight: 600;
  cursor: pointer;
  border: none;
  transition: all 0.2s;
  min-width: 90px;
  display: flex;
  justify-content: center;
}

.btn-deactivate {
  background: #fee2e2;
  color: #991b1b;
}
.btn-deactivate:hover { background: #fecaca; }

.btn-activate {
  background: #d1fae5;
  color: #065f46;
}
.btn-activate:hover { background: #bbf7d0; }

.error-state {
  color: #ef4444;
  padding: 1rem;
  background: #fef2f2;
  border-radius: 8px;
  border: 1px solid #fecaca;
}

.grid-loading { color: #94a3b8; padding: 2rem; text-align: center; }

/* Modal styles copied from media.vue */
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

.tenant-form {
  display: flex;
  flex-direction: column;
  gap: 1.25rem;
}

.modal-field { display: flex; flex-direction: column; gap: 0.5rem; }

.field-label {
  font-size: 0.8rem;
  font-weight: 700;
  color: #475569;
  text-transform: uppercase;
  letter-spacing: 0.03em;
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

.form-error {
  color: #ef4444;
  font-size: 0.85rem;
  background: #fef2f2;
  padding: 0.5rem;
  border-radius: 4px;
  border: 1px solid #fecaca;
}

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
