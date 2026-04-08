export interface ContactFormData {
  motif: string
  message: string
  attachment?: File | null
}

export interface IContactDAO {
  sendMessage(payload: ContactFormData): Promise<void>
}
