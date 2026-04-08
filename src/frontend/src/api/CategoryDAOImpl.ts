import apiClient from '@/api/axios'
import type { ICategoryDAO } from '@/domain/daos/ICategoryDAO'
import type { Category } from '@/domain/entities/Category'

type CategoriesResponse =
  | Category[]
  | { items?: Category[]; Items?: Category[] }

class CategoryDAO implements ICategoryDAO {
  async getAll(): Promise<Category[]> {
    const response = await apiClient.get<CategoriesResponse>('/categories')
    const data = response.data

    if (Array.isArray(data)) {
      return data
    }

    if (Array.isArray(data.items)) {
      return data.items
    }

    if (Array.isArray(data.Items)) {
      return data.Items
    }

    return []
  }
}

export const categoryDAO = new CategoryDAO()
