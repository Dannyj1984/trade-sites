const BASE = 'http://localhost:5023'

export const useMedia = () => {
    const { getAuthHeaders, userTenantId } = useAdminAuth()

    const headers = (tenantId?: string) =>
        getAuthHeaders(tenantId ?? userTenantId.value ?? '')

    /** Fetch all media items for this tenant */
    const fetchMedia = () =>
        $fetch(`${BASE}/api/admin/media`, { headers: headers() })

    /** Upload a file with optional alt text and max width — returns the saved MediaItem */
    const uploadMedia = (file: File, altText = '', maxWidth?: number) => {
        const fd = new FormData()
        fd.append('file', file)
        fd.append('altText', altText)
        if (maxWidth && maxWidth > 0) fd.append('maxWidth', String(maxWidth))
        return $fetch(`${BASE}/api/admin/media`, {
            method: 'POST',
            body: fd,
            headers: headers(),
        })
    }

    /** Update alt text for an existing item */
    const updateAltText = (id: number, altText: string) =>
        $fetch(`${BASE}/api/admin/media/${id}`, {
            method: 'PATCH',
            body: { altText },
            headers: headers(),
        })

    /** Delete a media item */
    const deleteMedia = (id: number) =>
        $fetch(`${BASE}/api/admin/media/${id}`, {
            method: 'DELETE',
            headers: headers(),
        })

    return { fetchMedia, uploadMedia, updateAltText, deleteMedia }
}
