<template>
  <section class="backend-products">
    <div class="container">
      <h2>Featured Products (from Backend)</h2>
      <div v-if="pending">Loading products...</div>
      <div v-else-if="error" class="error">Error: {{ error.message }}</div>
      <div v-else class="grid">
        <div v-for="product in products" :key="product.id" class="product-card">
          <h4>{{ product.name }}</h4>
          <p class="tenant-id">Tenant: {{ product.tenantId }}</p>
        </div>
      </div>
      <p v-if="products && products.length === 0" class="empty">No products found for this tenant.</p>
    </div>
  </section>
</template>

<script setup>
const { config } = useConfig()

// Fetch from .NET Backend using the Tenant ID from config
const { data: products, pending, error, refresh } = await useAsyncData(
  'products-' + config.value?.tenantId,
  () => $fetch('http://localhost:5023/api/products', {
    headers: {
      'X-Tenant-Id': config.value.tenantId
    }
  }),
  {
    watch: [() => config.value?.tenantId]
  }
)
</script>

<style scoped>
.backend-products { padding: 4rem 2rem; background: #fff; }
h2 { text-align: center; margin-bottom: 2rem; color: var(--primary); }
.grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(200px, 1fr));
  gap: 1.5rem;
}
.product-card {
  border: 1px solid #e5e7eb;
  padding: 1.5rem;
  border-radius: 8px;
  text-align: center;
}
h4 { margin-bottom: 0.5rem; }
.tenant-id { font-size: 0.75rem; color: #9ca3af; }
.error { color: #ef4444; text-align: center; }
.empty { text-align: center; color: #6b7280; margin-top: 1rem; }
</style>
