export const useUpload = () => {
    const { getAuthHeaders, userTenantId } = useAdminAuth()

    const uploadImage = async (file: File, tenantId?: string): Promise<string> => {
        const tid = tenantId ?? userTenantId.value ?? ''
        const headers = getAuthHeaders(tid)

        const fd = new FormData()
        fd.append('file', file)

        const res = await $fetch<{ url: string; isLocal: boolean; message: string }>(
            'http://localhost:5023/api/admin/upload',
            {
                method: 'POST',
                body: fd,
                headers,
            }
        )

        return res.url
    }

    return { uploadImage }
}
