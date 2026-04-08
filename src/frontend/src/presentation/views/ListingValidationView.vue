<script setup lang="ts">
import { ref, computed, onMounted, watch } from 'vue'
import { useRouter } from 'vue-router'
import { useListingStore } from '@/stores/listingStore'
import { useAppToast } from '@/composables/useAppToast'
import Breadcrumb, { type BreadcrumbItem } from '@/presentation/components/commons/Breadcrumb.vue'
import Stepper from '@/presentation/components/commons/Stepper.vue'
import Button from '@/presentation/components/commons/Button.vue'
import type { DepotType, TimeslotType } from '@/domain/entities/Listing'

const router = useRouter()
const listingStore = useListingStore()
const toast = useAppToast()

const breadcrumbItems: BreadcrumbItem[] = [
	{ label: 'Accueil', to: '/', icon: 'fa-regular fa-house' },
	{ label: 'Déposer une annonce' },
]

const steps = ['Type', 'Détails', 'Validation']
const currentStep = ref(2)

// Watcher pour détecter le clic sur une étape précédente
watch(currentStep, (newStep) => {
	if (newStep === 0) {
		router.push('/listings/new')
	} else if (newStep === 1) {
		router.push('/listings/new/form?type=' + (draft.value?.type === 'SEARCH' ? 'search' : 'standard'))
	}
})

// Vérifier qu'il y a bien un brouillon
onMounted(() => {
	if (!listingStore.draft) {
		router.push('/listings/new')
	}
})

const draft = computed(() => listingStore.draft)

const listingTypeLabel = computed(() => {
	return draft.value?.type === 'SEARCH' ? 'Avis de recherche' : 'Annonce standard'
})

const listingTypeDescription = computed(() => {
	return draft.value?.type === 'SEARCH'
		? 'Vous avez besoin d\'un coup de main spécifique ou vous recherchez un objet particulier que vos voisins pourraient avoir.'
		: 'Vous possédez un objet à prêter (outils, livre, jeux...) ou vous souhaitez proposer vos compétences pour aider un voisin.'
})

const listingTypeIcon = computed(() => {
	return draft.value?.type === 'SEARCH' ? 'fa-magnifying-glass' : 'fa-cube'
})

const photoPreviews = computed(() => {
	if (!draft.value?.photos) return []
	return draft.value.photos.map((file) => URL.createObjectURL(file))
})

// Helper functions pour les labels FR
const getDepotLabel = (depot: DepotType) => {
	const labels: Record<DepotType, string> = {
		HOME: 'Domicile',
		PUBLIC_PLACE: 'Lieu public',
		DEPOT: 'Point de dépôt'
	}
	return labels[depot]
}

const getDepotIcon = (depot: DepotType) => {
	const icons: Record<DepotType, string> = {
		HOME: 'fa-regular fa-house',
		PUBLIC_PLACE: 'fa-regular fa-location-dot',
		DEPOT: 'fa-regular fa-building'
	}
	return icons[depot]
}

const getTimeslotLabel = (timeslot: TimeslotType) => {
	const labels: Record<TimeslotType, string> = {
		MORNING: 'Matin',
		AFTERNOON: 'Après-midi',
		EVENING: 'Soirée',
		WEEKEND: 'Week-end'
	}
	return labels[timeslot]
}

const getTimeslotIcon = (timeslot: TimeslotType) => {
	const icons: Record<TimeslotType, string> = {
		MORNING: 'fa-regular fa-sun',
		AFTERNOON: 'fa-regular fa-cloud-sun',
		EVENING: 'fa-regular fa-moon',
		WEEKEND: 'fa-regular fa-calendar-week'
	}
	return icons[timeslot]
}

const goBack = () => {
	router.push('/listings/new/form?type=' + (draft.value?.type === 'SEARCH' ? 'search' : 'standard'))
}

const goToForm = () => {
	router.push('/listings/new/form?type=' + (draft.value?.type === 'SEARCH' ? 'search' : 'standard'))
}

const handlePublish = async () => {
	try {
		await listingStore.publishDraft()
		toast.success('Succès !', 'Votre annonce a été publiée avec succès.')
		router.push('/profile')
	} catch {
		toast.error('Erreur', 'Impossible de publier l\'annonce. Veuillez réessayer.')
	}
}
</script>

<template>
	<div class="w-full py-6 px-4 sm:px-6 lg:px-8">
		<div class="max-w-5xl mx-auto">
			<!-- Breadcrumb -->
			<div class="mb-6">
				<Breadcrumb :items="breadcrumbItems" />
			</div>

			<!-- Stepper -->
			<Stepper v-model:current-step="currentStep" :steps="steps" />

			<div class="bg-white rounded-2xl shadow-sm max-w-3xl mx-auto mb-8">
				<!-- Titre de la page -->
				<div class="max-w-3xl mx-auto p-6 bg-bg-500">
					<h1 class="text-4xl font-bold text-accent-600 mb-2">Récapitulatif de l'annonce</h1>
					<p class="text-text-light">Vérifiez les informations avant de publier</p>
				</div>

				<div v-if="draft" class="max-w-3xl mx-auto p-6 space-y-8">
					<!-- Section Type de l'annonce -->
					<div class="mb-6">
						<div class="flex items-center justify-between mb-4">
							<h2 class="flex items-center gap-2 text-xl font-semibold text-text-darker">
								<i class="fa-regular fa-tag"></i>
								Type de l'annonce
							</h2>
						    <Button variant="ghost" shade="primary" as="RouterLink" to="/listings/new">
								<i class="fa-regular fa-pencil mr-1.5"></i>
								Modifier
							</Button>
						</div>

						<div class="flex gap-4 p-4 bg-bg-500 rounded-xl">
							<div class="size-12 items-center justify-center flex bg-accent-10 rounded-lg">
								<i :class="`fa-regular ${listingTypeIcon} text-2xl text-accent-500`"></i>
							</div>
							<div class="flex-1">
								<h3 class="font-semibold text-text-darker mb-1">{{ listingTypeLabel }}</h3>
								<p class="text-sm text-text-light">{{ listingTypeDescription }}</p>
							</div>
						</div>
					</div>

					<!-- Divider -->
					<div class="h-0.5 bg-text-disabled/20 mx-6 mb-6"></div>

					<!-- Section Informations générales -->
					<div class="mb-6">
						<div class="flex items-center justify-between mb-4">
							<h2 class="flex items-center gap-2 text-xl font-semibold text-text-darker">
								<i class="fa-regular fa-circle-info"></i>
								Informations générales
							</h2>
							<Button variant="ghost" shade="primary" @click="goToForm">
								<i class="fa-regular fa-pencil mr-1.5"></i>
								Modifier
							</Button>
						</div>

						<div class="space-y-4">
							<div>
								<p class="text-sm font-medium text-text-lighter mb-1">TITRE</p>
								<p class="text-base text-text-darker">{{ draft.title }}</p>
							</div>
							<div>
								<p class="text-sm font-medium text-text-lighter mb-1">DESCRIPTION</p>
								<p class="text-base text-text-darker leading-relaxed whitespace-pre-wrap">
									{{ draft.details }}
								</p>
							</div>
						</div>
					</div>

					<!-- Divider -->
					<div class="h-0.5 bg-text-disabled/20 mx-6 mb-6"></div>

					<!-- Section Photos -->
					<div>
						<div class="flex items-center justify-between mb-4">
							<h2 class="flex items-center gap-2 text-xl font-semibold text-text-darker">
								<i class="fa-regular fa-image"></i>
								Photos
							</h2>
							<Button variant="ghost" shade="primary" @click="goToForm">
								<i class="fa-regular fa-pencil mr-1.5"></i>
								Modifier
							</Button>
						</div>

						<div class="grid grid-cols-2 gap-4">
							<div 
							v-for="(preview, index) in photoPreviews" :key="index"
							class="aspect-square rounded-xl overflow-hidden bg-accent-10/30">
								<img :src="preview" :alt="`Photo ${index + 1}`" class="w-full h-full object-cover" />
							</div>
						</div>
					</div>

					<!-- Divider -->
					<div class="h-0.5 bg-text-disabled/20 mx-6 mb-6"></div>

					<!-- Section Préférences de l'échange -->
					<div class="mb-6">
						<div class="flex items-center justify-between mb-4">
							<h2 class="flex items-center gap-2 text-xl font-semibold text-text-darker">
								<i class="fa-regular fa-sliders"></i>
								Préférences de l'échange
							</h2>
							<Button variant="ghost" shade="primary" @click="goToForm">
								<i class="fa-regular fa-pencil mr-1.5"></i>
								Modifier
							</Button>
						</div>

						<div class="space-y-4">
							<div>
								<p class="text-sm font-medium text-text-lighter mb-2">POINTS DE DÉPÔT</p>
								<div class="flex flex-wrap gap-2">
									<span 
									v-for="depot in draft.depots" :key="depot"
									class="inline-flex items-center gap-2 px-4 py-1 bg-primary-10 text-primary-600 rounded-full border border-primary-200">
										<i :class="getDepotIcon(depot)"></i>
										{{ getDepotLabel(depot) }}
									</span>
								</div>
							</div>
							<div>
								<p class="text-sm font-medium text-text-lighter mb-2">CRÉNEAUX HORAIRES</p>
								<div class="flex flex-wrap gap-2">
									<span 
									v-for="timeslot in draft.timeslots" :key="timeslot"
										class="inline-flex items-center gap-2 px-4 py-1 bg-primary-10 text-primary-600 rounded-full border border-primary-200">
										<i :class="getTimeslotIcon(timeslot)"></i>
										{{ getTimeslotLabel(timeslot) }}
									</span>
								</div>
							</div>
						</div>
					</div>
				</div>

				<!-- Boutons de navigation -->
				<div class="flex items-center justify-between max-w-3xl mx-auto bg-bg-500 p-6 rounded-lg">
					<Button variant="ghost" shade="neutral" @click="goBack">
						<i class="fa-regular fa-arrow-left mr-2"></i>
						Précédent
					</Button>

					<Button variant="fill" shade="accent" :disabled="listingStore.loading" @click="handlePublish">
						<span v-if="listingStore.loading" class="inline-flex items-center gap-2">
							<i class="fa-solid fa-spinner fa-spin"></i>
							Publication...
						</span>
						<span v-else class="inline-flex items-center gap-2">
							<i class="fa-regular fa-paper-plane"></i>
							Publier l'annonce
						</span>
					</Button>
				</div>

			</div>
		</div>
	</div>
</template>
