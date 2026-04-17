export const useAdminAuth = () => {
    const token = useState<string | null>('admin-token', () => null)
    const userRole = useState<string | null>('admin-role', () => null)
    const userTenantId = useState<string | null>('admin-tenant', () => null)

    const loadFromStorage = () => {
        if (import.meta.client) {
            token.value = localStorage.getItem('admin_token')
            userRole.value = localStorage.getItem('admin_role')
            userTenantId.value = localStorage.getItem('admin_tenant')
        }
    }

    const login = async (email: string, password: string) => {
        const res = await $fetch<{ token: string; role: string; tenantId: string | null }>(
            'http://localhost:5023/api/login',
            { method: 'POST', body: { email, password } }
        )
        token.value = res.token
        userRole.value = res.role
        userTenantId.value = res.tenantId
        if (import.meta.client) {
            localStorage.setItem('admin_token', res.token)
            localStorage.setItem('admin_role', res.role)
            localStorage.setItem('admin_tenant', res.tenantId ?? '')
        }
        return res
    }

    const logout = () => {
        token.value = null
        userRole.value = null
        userTenantId.value = null
        if (import.meta.client) {
            localStorage.removeItem('admin_token')
            localStorage.removeItem('admin_role')
            localStorage.removeItem('admin_tenant')
        }
    }

    const getAuthHeaders = (tenantId?: string) => {
        const headers: Record<string, string> = {}
        if (token.value) headers['Authorization'] = `Bearer ${token.value}`
        if (tenantId) headers['X-Tenant-Id'] = tenantId
        return headers
    }

    const isAuthenticated = computed(() => !!token.value)
    const isSuperAdmin = computed(() => userRole.value === 'SuperAdmin')

    return {
        token,
        userRole,
        userTenantId,
        isAuthenticated,
        isSuperAdmin,
        loadFromStorage,
        login,
        logout,
        getAuthHeaders,
    }
}
