<script setup lang="ts">
import { ref, computed, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import Breadcrumb, { type BreadcrumbItem } from '@/presentation/components/commons/Breadcrumb.vue'
import Stepper from '@/presentation/components/commons/Stepper.vue'
import ListingForm from '@/presentation/components/forms/ListingForm.vue'

const route = useRoute()
const router = useRouter()

const listingId = computed(() => {
  const id = route.params.id
  return id ? Number(id) : null
})
const isEditMode = computed(() => listingId.value !== null)

const breadcrumbItems = computed<BreadcrumbItem[]>(() => [
  { label: 'Accueil', to: '/', icon: 'fa-regular fa-house' },
  isEditMode.value ? { label: "Modifier l'annonce" } : { label: 'Déposer une annonce' },
])

const steps = ['Type', 'Détails', 'Validation']
const currentStep = ref(1)

watch(currentStep, (newStep) => {
  if (newStep === 0 && !isEditMode.value) {
    router.push('/listings/new')
  }
})
</script>

<template>
  <div class="w-full py-6 px-4 sm:px-6 lg:px-8">
    <div class="max-w-5xl mx-auto">
      <div class="mb-6">
        <Breadcrumb :items="breadcrumbItems" />
      </div>

      <Stepper v-if="!isEditMode" v-model:current-step="currentStep" :steps="steps" />

      <div class="text-center mb-8">
        <h1 class="text-4xl font-bold text-accent-600 mb-2">
          {{ isEditMode ? "Modifier l'annonce" : "Détails de l'annonce" }}
        </h1>
        <p class="text-text-light">
          {{
            isEditMode
              ? "Modifiez les informations de votre annonce."
              : "Remplissez les informations nécessaires à la publication de votre annonce."
          }}
        </p>
      </div>

      <ListingForm />
    </div>
  </div>
</template>
