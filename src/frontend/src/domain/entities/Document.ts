export type DocumentType = 'IDENTITY_CARD' | 'PROOF_OF_ADDRESS'

export type DocumentStatus = 'PENDING' | 'APPROVED' | 'REJECTED'

export interface UserDocument {
  id: number
  url: string
  type: DocumentType
  status: DocumentStatus
  rejectionReason?: string
  uploadedAt: string
  userId: number
}
