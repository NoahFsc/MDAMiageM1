<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import { Pie } from 'vue-chartjs'
import { Chart, ArcElement, Tooltip, Legend, PieController } from 'chart.js'
import { adminDAO } from '@/api/AdminDAOImpl'
import type { DashboardStatsDto } from '@/domain/daos/IAdminDAO'
import AdminStatCard from '@/presentation/components/admin/AdminStatCard.vue'
import AdminChartCard from '@/presentation/components/admin/AdminChartCard.vue'

Chart.register(ArcElement, Tooltip, Legend, PieController)

const CHART_COLORS = ['#244023', '#ffb823', '#5994d4', '#db574c', '#008f5d', '#dd9150']
const CHART_OPTIONS = {
  responsive: true,
  maintainAspectRatio: true,
  plugins: { legend: { position: 'bottom' as const } },
}

const stats = ref<DashboardStatsDto | null>(null)
const loading = ref(true)
const error = ref<string | null>(null)

const topCategory = computed(() => {
  if (!stats.value) return ''
  const entries = Object.entries(stats.value.totalListingsByCategory)
  if (!entries.length) return ''
  const [name, count] = entries.reduce((a, b) => (b[1] > a[1] ? b : a))
  return `${name} : ${count} annonces`
})

const percentageChangeDisplay = computed(() => {
  if (!stats.value) return ''
  const val = stats.value.monthlyNewUsersPercentageChange
  return `${val >= 0 ? '+' : ''}${val.toFixed(0)}%`
})

const inscriptionsChartData = computed(() => ({
  labels: ['Actifs', 'En attente'],
  datasets: [
    {
      data: [stats.value!.totalActiveUsers, stats.value!.totalPendingUsers],
      backgroundColor: [CHART_COLORS[0], CHART_COLORS[1]],
      borderWidth: 0,
    },
  ],
}))

const annoncesChartData = computed(() => {
  const entries = Object.entries(stats.value!.totalListingsByCategory)
  return {
    labels: entries.map(([k]) => k),
    datasets: [
      {
        data: entries.map(([, v]) => v),
        backgroundColor: CHART_COLORS.slice(0, entries.length),
        borderWidth: 0,
      },
    ],
  }
})

onMounted(async () => {
  try {
    stats.value = await adminDAO.getDashboardStats()
  } catch {
    error.value = 'Impossible de charger les statistiques.'
  } finally {
    loading.value = false
  }
})
</script>

<template>
  <div>
    <h2 class="text-2xl font-bold text-text-darker mb-6">Vue d'ensemble</h2>

    <div v-if="loading" class="flex items-center justify-center py-20">
      <i class="fa-solid fa-spinner fa-spin text-3xl text-accent-500"></i>
    </div>

    <div v-else-if="error" class="text-danger-500 font-medium">{{ error }}</div>

    <template v-else-if="stats">
      <div class="grid grid-cols-1 sm:grid-cols-2 xl:grid-cols-4 gap-4 mb-6">
        <AdminStatCard label="Utilisateurs" :value="stats.totalUsers" icon="fa-solid fa-user-group">
          <span>
            <span class="font-semibold text-text-dark">{{ stats.totalActiveUsers }}</span> Actifs /
            <span class="font-semibold text-text-dark">{{ stats.totalPendingUsers }}</span> En attente
          </span>
        </AdminStatCard>

        <AdminStatCard label="Annonces en ligne" :value="stats.totalListings" icon="fa-solid fa-list">
          <span>
            <span class="font-semibold text-success-500">+{{ stats.totalWeeklyListings }}</span>
            cette semaine
          </span>
        </AdminStatCard>

        <AdminStatCard label="Catégories Actives" :value="stats.totalCategories" icon="fa-solid fa-bicycle">
          <span class="font-semibold text-text-dark">{{ topCategory }}</span>
          <span v-if="topCategory">(La plus active)</span>
        </AdminStatCard>

        <AdminStatCard label="Nouveaux Inscrits (30j)" :value="stats.totalMonthlyNewUsers" icon="fa-solid fa-user-plus">
          <span>
            <span
              class="font-semibold"
              :class="stats.monthlyNewUsersPercentageChange >= 0 ? 'text-success-500' : 'text-danger-500'"
            >{{ percentageChangeDisplay }}</span>
            par rapport au mois dernier
          </span>
        </AdminStatCard>
      </div>

      <div class="grid grid-cols-1 xl:grid-cols-2 gap-4">
        <AdminChartCard title="Évolution des inscriptions">
          <Pie :data="inscriptionsChartData" :options="CHART_OPTIONS" />
        </AdminChartCard>

        <AdminChartCard title="Répartition des annonces">
          <Pie :data="annoncesChartData" :options="CHART_OPTIONS" />
        </AdminChartCard>
      </div>
    </template>
  </div>
</template>
