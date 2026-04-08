<script setup lang="ts">
import { ref } from 'vue'
import Breadcrumb, { type BreadcrumbItem } from '@/presentation/components/commons/Breadcrumb.vue'
import Stepper from '@/presentation/components/commons/Stepper.vue'
import SelectCard from '@/presentation/components/cards/SelectCard.vue'

const breadcrumbItems: BreadcrumbItem[] = [
  { label: 'Accueil', to: '/', icon: 'fa-regular fa-house' },
  { label: 'Déposer une annonce' },
]

const steps = ['Type', 'Détails', 'Validation']
const currentStep = ref(0)
</script>

<template>
  <div class="w-full py-6 px-4 sm:px-6 lg:px-8 mt-8">
    <div class="max-w-5xl mx-auto">
      
      <div class="mb-6">
        <Breadcrumb :items="breadcrumbItems" />
      </div>

      <div class="mb-6">
        <Stepper :steps="steps" :current-step="currentStep" />
      </div>

      <!-- Select Cards -->
      <div class="grid grid-cols-1 md:grid-cols-2 gap-6 mt-8 mb-12">

        <!-- Annonce standard -->
        <SelectCard
          icon="fa-cube"
          link="/listings/new/form?type=standard"
          title="Annonce standard"
          description="Vous possédez un objet à prêter (outils, livre, jeux...) ou vous souhaitez proposer vos compétences pour aider un voisin."
          button-text="Créer une annonce"
          shade="accent"
        />

        <!-- Avis de recherche -->
        <SelectCard
          icon="fa-magnifying-glass"
          link="/listings/new/form?type=search"
          title="Avis de recherche"
          description="Vous avez besoin d'un coup de main spécifique ou vous recherchez un objet particulier que vos voisins pourraient avoir."
          button-text="Lancer une recherche"
          shade="primary"
        />

      </div>

      <!-- Processus sécurisé -->
      <div class="flex items-center justify-center gap-2 text-text-light">
        <i class="fa-regular fa-shield-check text-lg"></i>
        <p>Processus sécurisé par la Mairie d'Amiens</p>
      </div>
    </div>
  </div>
</template>
