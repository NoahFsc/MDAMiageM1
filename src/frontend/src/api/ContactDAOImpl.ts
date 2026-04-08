import apiClient from '@/api/axios'
import type { IContactDAO, ContactFormData } from '@/domain/daos/IContactDAO'

class ContactDAO implements IContactDAO {
  async sendMessage(payload: ContactFormData): Promise<void> {
    const formData = new FormData()
    formData.append('Motif', payload.motif)
    formData.append('Message', payload.message)
    if (payload.attachment) {
      formData.append('Attachment', payload.attachment)
    }
    await apiClient.post('/contact', formData, {
      headers: { 'Content-Type': 'multipart/form-data' },
    })
  }
}

export const contactDAO = new ContactDAO()
