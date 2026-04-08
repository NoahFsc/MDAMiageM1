import apiClient from '@/api/axios'
import type { IAdminDAO, DashboardStatsDto, AdminReviewDto, ReviewFilterParams, AdminUserDto, UserFilterParams, AdminUpdateUserPayload, DocumentDto, AdminCategoryDto } from '@/domain/daos/IAdminDAO'
import type { PaginatedResults } from '@/domain/daos/IListingDAO'
import type { CreateCategoryPayload, UpdateCategoryPayload } from '@/domain/entities/Category'
import type { Listing } from '@/domain/entities/Listing'

function normalizeAdminCategory(category: AdminCategoryDto): AdminCategoryDto {
  return {
    ...category,
    listingCount: Number(category.listingCount ?? 0),
  }
}

export class AdminDAO implements IAdminDAO {
  async getDashboardStats(): Promise<DashboardStatsDto> {
    const response = await apiClient.get<DashboardStatsDto>('/admin/stats')
    return response.data
  }

  async getListings(): Promise<Listing[]> {
    const response = await apiClient.get<Listing[]>('/admin/listings')
    return response.data
  }

  async createCategory(payload: CreateCategoryPayload): Promise<AdminCategoryDto> {
    const response = await apiClient.post<AdminCategoryDto>('/admin/categories', payload)
    return normalizeAdminCategory(response.data)
  }

  async updateCategory(id: number, payload: UpdateCategoryPayload): Promise<AdminCategoryDto> {
    const response = await apiClient.put<AdminCategoryDto>(`/admin/categories/${id}`, payload)
    return normalizeAdminCategory(response.data)
  }

  async deleteCategory(id: number): Promise<void> {
    await apiClient.delete(`/admin/categories/${id}`)
  }

  async getReviews(params?: ReviewFilterParams): Promise<PaginatedResults<AdminReviewDto>> {
    const response = await apiClient.get<PaginatedResults<AdminReviewDto>>('/admin/reviews', { params })
    return response.data
  }

  async deleteReview(bookingId: number, reason: string): Promise<void> {
    await apiClient.delete(`/admin/reviews/${bookingId}`, { params: { reason } })
  }

  async deleteListing(id: number, reason: string): Promise<void> {
    await apiClient.delete(`/admin/listings/${id}`, { params: { reason } })
  }

  async getUsers(params?: UserFilterParams): Promise<PaginatedResults<AdminUserDto>> {
    const response = await apiClient.get<PaginatedResults<AdminUserDto>>('/admin/users', { params })
    return response.data
  }

  async updateUser(id: number, payload: AdminUpdateUserPayload): Promise<AdminUserDto> {
    const response = await apiClient.put<AdminUserDto>(`/users/${id}`, payload)
    return response.data
  }

  async deleteUser(id: number, reason: string): Promise<void> {
    await apiClient.delete(`/users/${id}`, { data: { reason } })
  }

  async getUserDocuments(userId: number): Promise<DocumentDto[]> {
    const response = await apiClient.get<DocumentDto[]>(`/users/${userId}/documents`)
    return response.data
  }

  async validateDocument(documentId: number): Promise<DocumentDto> {
    const response = await apiClient.patch<DocumentDto>(`/admin/documents/${documentId}/validate`)
    return response.data
  }

  async rejectDocument(documentId: number, reason: string): Promise<DocumentDto> {
    const response = await apiClient.patch<DocumentDto>(`/admin/documents/${documentId}/reject`, { reason })
    return response.data
  }

  async getDocumentBlob(documentId: number): Promise<string> {
    const response = await apiClient.get<Blob>(`/admin/documents/${documentId}/download`, { responseType: 'blob' })
    return URL.createObjectURL(response.data)
  }
}

export const adminDAO = new AdminDAO()
