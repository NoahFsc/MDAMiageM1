import { createRouter, createWebHistory } from 'vue-router'
import { useAuthStore } from '@/stores/authStore'
import { useUserStore } from '@/stores/userStore'
import Layout from '@/presentation/layouts/Layout.vue'
import AdminLayout from '@/presentation/layouts/AdminLayout.vue'

declare module 'vue-router' {
  interface RouteMeta {
    requiresAuth?: boolean
    requiresAdmin?: boolean
    adminTitle?: string
  }
}

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  scrollBehavior() {
    return { top: 0 }
  },
  routes: [
    {
      path: '/',
      component: Layout,
      children: [
        {
          path: '',
          name: 'home',
          component: () => import('@/presentation/views/HomeView.vue'),
        },
        {
          path: 'catalog',
          name: 'catalog',
          component: () => import('@/presentation/views/CatalogView.vue'),
        },
        {
          path: 'login',
          name: 'login',
          component: () => import('@/presentation/views/LoginView.vue'),
        },
        {
          path: 'forgot-password',
          name: 'forgot-password',
          component: () => import('@/presentation/views/ForgotPasswordView.vue'),
        },
        {
          path: 'reset-password',
          name: 'reset-password',
          component: () => import('@/presentation/views/ResetPasswordView.vue'),
        },
        {
          path: 'register',
          name: 'register',
          component: () => import('@/presentation/views/RegisterView.vue'),
        },
        {
          path: 'register/complete',
          name: 'register-complete',
          component: () => import('@/presentation/views/RegisterCompleteView.vue'),
          meta: { requiresAuth: true },
        },
        {
          path: 'profile',
          name: 'profile',
          component: () => import('@/presentation/views/ProfileView.vue'),
          meta: { requiresAuth: true },
        },
        {
          path: 'profile/edit',
          name: 'edit-profile',
          component: () => import('@/presentation/views/EditProfileView.vue'),
          meta: { requiresAuth: true },
        },
        {
          path: 'profile/:id',
          name: 'public-profile',
          component: () => import('@/presentation/views/ProfileView.vue'),
        },
        {
          path: 'listings/new',
          name: 'listing-type',
          component: () => import('@/presentation/views/ListingTypeView.vue'),
          meta: { requiresAuth: true },
        },
        {
          path: 'listings/new/form',
          name: 'listing-form-new',
          component: () => import('@/presentation/views/ListingFormView.vue'),
          meta: { requiresAuth: true },
        },
        {
          path: 'listings/new/validation',
          name: 'listing-validation',
          component: () => import('@/presentation/views/ListingValidationView.vue'),
          meta: { requiresAuth: true },
        },
        {
          path: 'listings/:id',
          name: 'listing-details',
          component: () => import('@/presentation/views/ListingDetailsView.vue'),
        },
        {
          path: 'listings/:id/edit',
          name: 'listing-form-edit',
          component: () => import('@/presentation/views/ListingFormView.vue'),
          meta: { requiresAuth: true },
        },
        {
          path: 'inbox',
          name: 'inbox',
          component: () => import('@/presentation/views/MessagingView.vue'),
          meta: { requiresAuth: true },
        },
        {
          path: 'contact',
          name: 'contact',
          component: () => import('@/presentation/views/ContactView.vue'),
        },
        {
          path: 'terms',
          name: 'terms',
          component: () => import('@/presentation/views/TermsView.vue'),
        },
        {
          path: ':pathMatch(.*)*',
          name: 'not-found',
          component: () => import('@/presentation/views/NotFoundView.vue'),
        },
      ],
    },
    {
      path: '/admin',
      component: AdminLayout,
      meta: { requiresAuth: true, requiresAdmin: true },
      children: [
        {
          path: '',
          name: 'admin-dashboard',
          meta: { adminTitle: 'Vue d\'ensemble' },
          component: () => import('@/presentation/views/admin/AdminDashboardView.vue'),
        },
        {
          path: 'users',
          name: 'admin-users',
          meta: { adminTitle: 'Liste des utilisateurs' },
          component: () => import('@/presentation/views/admin/AdminUsersView.vue'),
        },
        {
          path: 'listings',
          name: 'admin-listings',
          meta: { adminTitle: 'Liste des annonces' },
          component: () => import('@/presentation/views/admin/AdminListingsView.vue'),
        },
        {
          path: 'categories',
          name: 'admin-categories',
          meta: { adminTitle: 'Liste des catégories' },
          component: () => import('@/presentation/views/admin/AdminCategoriesView.vue'),
        },
        {
          path: 'reviews',
          name: 'admin-reviews',
          meta: { adminTitle: 'Liste des avis' },
          component: () => import('@/presentation/views/admin/AdminReviewsView.vue'),
        },
      ],
    },
  ],
})

router.beforeEach(async (to) => {
  if (to.meta.requiresAuth) {
    const authStore = useAuthStore()
    if (!authStore.isAuthenticated) return { name: 'login' }

    const userStore = useUserStore()
    if (!userStore.user) await userStore.fetchMe()

    if (to.meta.requiresAdmin && !authStore.user?.isAdmin) return { name: 'not-found' }
  }
})

export default router
