import type { UserDocument, DocumentType } from '@/domain/entities/Document'

export interface IDocumentDAO {
  uploadDocument(type: DocumentType, file: File): Promise<UserDocument>
  getMyDocuments(): Promise<UserDocument[]>
}
