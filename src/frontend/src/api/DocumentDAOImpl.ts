import apiClient from '@/api/axios'
import type { IDocumentDAO } from '@/domain/daos/IDocumentDAO'
import type { UserDocument, DocumentType } from '@/domain/entities/Document'

export class DocumentDAO implements IDocumentDAO {
  async uploadDocument(type: DocumentType, file: File): Promise<UserDocument> {
    const formData = new FormData()
    formData.append('type', type)
    formData.append('file', file)
    const response = await apiClient.post<UserDocument>('/users/me/documents', formData, {
      headers: { 'Content-Type': 'multipart/form-data' },
    })
    return response.data
  }

  async getMyDocuments(): Promise<UserDocument[]> {
    const response = await apiClient.get<UserDocument[]>('/users/me/documents')
    return response.data
  }
}

export const documentDAO = new DocumentDAO()
