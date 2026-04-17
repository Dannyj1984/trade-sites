export const useConfig = () => {
    const config = useState<any>('site-config', () => null)
    const isLoading = useState<boolean>('config-loading', () => true)

    const loadConfig = async (tenantId: string) => {
        isLoading.value = true
        try {
            const data = await $fetch('http://localhost:5023/api/site-config', {
                headers: { 'X-Tenant-Id': tenantId }
            })
            config.value = data
        } catch (e) {
            // Fallback to static JSON during dev if API unreachable
            console.warn('[useConfig] API unavailable, falling back to static JSON', e)
            try {
                const fallback = await $fetch(`/config/${tenantId}.json`)
                config.value = fallback
            } catch (fallbackErr) {
                console.error('[useConfig] Fallback also failed', fallbackErr)
            }
        } finally {
            isLoading.value = false
        }
    }

    return {
        config,
        isLoading,
        loadConfig
    }
}
