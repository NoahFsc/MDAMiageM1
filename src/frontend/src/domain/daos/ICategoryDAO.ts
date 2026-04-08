import type {
  Category,
  CreateCategoryPayload,
  UpdateCategoryPayload,
} from '@/domain/entities/Category'

export interface ICategoryDAO {
  getAll(): Promise<Category[]>
}
