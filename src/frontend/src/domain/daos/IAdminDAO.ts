import type { PaginatedResults } from '@/domain/daos/IListingDAO'
import type { Category, CreateCategoryPayload, UpdateCategoryPayload } from '@/domain/entities/Category'
import type { Listing } from '@/domain/entities/Listing'
import type { UserStatus } from '@/domain/entities/User'

export interface DashboardStatsDto {
  totalUsers: number
  totalActiveUsers: number
  totalPendingUsers: number
  totalListings: number
  totalWeeklyListings: number
  totalCategories: number
  totalListingsByCategory: Record<string, number>
  totalMonthlyNewUsers: number
  monthlyNewUsersPercentageChange: number
}

export interface AdminReviewDto {
  bookingId: number
  note: number
  comment: string | null
  reviewDate: string | null
  ownerId: number
  ownerFirstName: string
  ownerLastName: string
  borrowerId: number
  borrowerFirstName: string
  borrowerLastName: string
}

export interface ReviewFilterParams {
  query?: string
  page?: number
  pageSize?: number
}

export interface AdminUserDto {
  id: number
  username: string
  email: string
  firstName: string
  lastName: string
  phone?: string
  street?: string
  city?: string
  postalCode?: string
  status: UserStatus
  avatarPhotoUrl?: string
  averageRating?: number
}

export interface UserFilterParams {
  q?: string
  page?: number
  pageSize?: number
}

export interface AdminUpdateUserPayload {
  firstName?: string
  lastName?: string
  email?: string
  status?: UserStatus
}

export interface AdminCategoryDto extends Category {
  listingCount: number
}

export type DocumentType = 'IDENTITY_CARD' | 'PROOF_OF_ADDRESS' | 'OTHER'

export type DocumentStatus = 'PENDING' | 'APPROVED' | 'REJECTED'

export interface DocumentDto {
  id: number
  userId: number
  url: string
  type: DocumentType
  status: DocumentStatus
  uploadedAt: string
  rejectionReason: string | null
}

export interface IAdminDAO {
  getDashboardStats(): Promise<DashboardStatsDto>
  getListings(): Promise<Listing[]>
  createCategory(payload: CreateCategoryPayload): Promise<AdminCategoryDto>
  updateCategory(id: number, payload: UpdateCategoryPayload): Promise<AdminCategoryDto>
  deleteCategory(id: number): Promise<void>
  getReviews(params?: ReviewFilterParams): Promise<PaginatedResults<AdminReviewDto>>
  deleteReview(bookingId: number, reason: string): Promise<void>
  deleteListing(id: number, reason: string): Promise<void>
  getUsers(params?: UserFilterParams): Promise<PaginatedResults<AdminUserDto>>
  updateUser(id: number, payload: AdminUpdateUserPayload): Promise<AdminUserDto>
  deleteUser(id: number, reason: string): Promise<void>
  getUserDocuments(userId: number): Promise<DocumentDto[]>
  validateDocument(documentId: number): Promise<DocumentDto>
  rejectDocument(documentId: number, reason: string): Promise<DocumentDto>
  getDocumentBlob(documentId: number): Promise<string>
}
