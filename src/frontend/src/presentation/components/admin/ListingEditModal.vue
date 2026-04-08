<script setup lang="ts">
import { ref, computed, watch } from 'vue'
import { categoryDAO } from '@/api/CategoryDAOImpl'
import { useAppToast } from '@/composables/useAppToast'
import { listingDAO } from '@/api/ListingDAOImpl'
import type { Listing } from '@/domain/entities/Listing'
import type { Category } from '@/domain/entities/Category'
import CustomModal from '@/presentation/components/modals/CustomModal.vue'
import InputText from '@/presentation/components/forms/InputText.vue'
import TextArea from '@/presentation/components/forms/TextArea.vue'
import SelectInput from '@/presentation/components/forms/SelectInput.vue'
import Button from '@/presentation/components/commons/Button.vue'
import Tag from '@/presentation/components/commons/Tag.vue'
import type { ListingStatus } from '@/domain/entities/Listing'

type TagShade = 'success' | 'primary'

const STATUS_LABELS: Record<ListingStatus, string> = {
  ACTIVE: 'VÉRIFIÉE',
  PENDING: 'EN ATTENTE',
}

const STATUS_SHADES: Record<ListingStatus, TagShade> = {
  ACTIVE: 'success',
  PENDING: 'primary',
}

const props = defineProps<{
  isOpen: boolean
  listing: Listing | null
}>()

const emit = defineEmits<{
  close: []
  saved: [listing: Listing]
}>()

const title = ref('')
const details = ref('')
const categoryId = ref<number | ''>('')
const categories = ref<Category[]>([])
const toast = useAppToast()
const saving = ref(false)
const error = ref<string | null>(null)

watch(
  () => props.listing,
  (listing) => {
    if (listing) {
      title.value = listing.title
      details.value = listing.details
      categoryId.value = listing.category.id
    }
  },
  { immediate: true },
)

watch(
  () => props.isOpen,
  async (open) => {
    if (open && categories.value.length === 0) {
      categories.value = await categoryDAO.getAll()
    }
    if (open) {
      error.value = null
    }
  },
)

async function saveListing() {
  if (!props.listing) return
  saving.value = true
  error.value = null
  try {
    const updated = await listingDAO.update(props.listing.id, {
      title: title.value,
      details: details.value,
      categoryId: categoryId.value !== '' ? Number(categoryId.value) : undefined,
    })
    emit('saved', updated)
    emit('close')
    toast.success('Succès !', "L'annonce a bien été modifiée.")
  } catch {
    error.value = 'Impossible de sauvegarder les modifications.'
  } finally {
    saving.value = false
  }
}

async function verifyListing() {
  if (!props.listing) return
  saving.value = true
  error.value = null
  try {
    const updated = await listingDAO.update(props.listing.id, { status: 'ACTIVE' })
    emit('saved', updated)
    emit('close')
    toast.success('Succès !', "L'annonce a été marquée comme vérifiée.")
  } catch {
    error.value = 'Impossible de vérifier l\'annonce.'
  } finally {
    saving.value = false
  }
}

const hasChanges = computed(() =>
  props.listing !== null && (
    title.value !== props.listing.title ||
    details.value !== props.listing.details ||
    categoryId.value !== props.listing.category.id
  )
)

const categoryOptions = () =>
  categories.value.map((c) => ({ value: c.id, label: c.label }))
</script>

<template>
  <CustomModal :is-open="isOpen" @close="emit('close')">
    <template #header>
      Modifier l'annonce
      <span v-if="listing" class="font-normal opacity-80"> - {{ listing.title }}</span>
    </template>

    <template #body>
      <div class="flex flex-col gap-5">
        <p v-if="error" class="text-danger-500 text-sm font-medium">{{ error }}</p>

        <section>
          <div class="flex items-center justify-between mb-4">
            <h3 class="font-semibold text-text-darker">Détails de l'annonce</h3>
            <Tag v-if="listing" :shade="STATUS_SHADES[listing.status]">
              {{ STATUS_LABELS[listing.status] }}
            </Tag>
          </div>
          <div class="flex flex-col sm:flex-row gap-4">
              <InputText
                v-model="title"
                label="Titre"
                placeholder="Titre de l'annonce"
                required
              />
              <SelectInput
                v-model="categoryId"
                label="Catégorie"
                :options="categoryOptions()"
                placeholder="Sélectionnez une catégorie"
                required
              />
            </div>
            <div class="flex flex-col gap-4 mt-4">
              <TextArea
                v-model="details"
                label="Description"
                placeholder="Description de l'annonce"
                :rows="4"
                :max-length="500"
                required
              />
            </div>
        </section>

        <hr class="border-t border-text-placeholder">

        <section v-if="listing && listing.photos.length > 0">
          <h3 class="font-semibold text-lg text-gray-800 mb-4">Photos et Conformité</h3>
          <div class="flex flex-col gap-3">
            <div
              v-for="photo in listing.photos"
              :key="photo.id"
              class="flex items-center gap-4 pb-3 border-b border-text-disabled/20 last:border-b-0 last:pb-0"
            >
              <img
                :src="photo.url"
                alt="Photo de l'annonce"
                class="w-16 h-16 object-cover rounded-lg shrink-0"
              />
              <a
                :href="photo.url"
                target="_blank"
                rel="noopener noreferrer"
                class="text-accent-500 hover:underline text-sm"
              >
                Voir la photo (Ouvre un nouvel onglet)
              </a>
            </div>
          </div>
        </section>
      </div>
    </template>

    <template #footer-start>
      <Button variant="outline" shade="primary" @click="emit('close')">
        Annuler
      </Button>
    </template>

    <template #footer-end>
      <Button variant="fill" shade="primary" :disabled="saving || !hasChanges" @click="saveListing">
        <i v-if="saving" class="fa-solid fa-spinner fa-spin mr-2" />
        Enregistrer les modifications
      </Button>
      <Button v-if="listing?.status === 'PENDING'" variant="fill" shade="accent" :disabled="saving" @click="verifyListing">
        <i v-if="saving" class="fa-solid fa-spinner fa-spin mr-2" />
        Marquer comme vérifiée
      </Button>
    </template>
  </CustomModal>
</template>
