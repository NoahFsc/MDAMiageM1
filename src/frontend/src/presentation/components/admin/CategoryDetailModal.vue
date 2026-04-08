<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { adminDAO } from '@/api/AdminDAOImpl'
import type { AdminCategoryDto } from '@/domain/daos/IAdminDAO'
import { useAppToast } from '@/composables/useAppToast'
import CustomModal from '@/presentation/components/modals/CustomModal.vue'
import InputText from '@/presentation/components/forms/InputText.vue'
import Button from '@/presentation/components/commons/Button.vue'

const props = defineProps<{
  isOpen: boolean
  category: AdminCategoryDto | null
}>()

const emit = defineEmits<{
  close: []
  saved: [category: AdminCategoryDto]
}>()

const toast = useAppToast()
const label = ref('')
const originalLabel = ref('')
const isSaving = ref(false)
const error = ref<string | null>(null)

const isEditMode = computed(() => props.category !== null)

const hasChanges = computed(() =>
  label.value.trim() !== '' &&
  (!isEditMode.value || label.value.trim() !== originalLabel.value),
)

watch(
  () => props.isOpen,
  (isOpen) => {
    if (isOpen) {
      label.value = props.category?.label ?? ''
      originalLabel.value = props.category?.label ?? ''
      error.value = null
    }
  },
)

async function handleConfirm() {
  const trimmedLabel = label.value.trim()
  if (!trimmedLabel) return

  isSaving.value = true
  error.value = null

  try {
    if (props.category) {
      const updated = await adminDAO.updateCategory(props.category.id, { label: trimmedLabel })
      emit('saved', updated)
      toast.success('Succes !', 'La categorie a bien ete modifiee.')
    } else {
      const created = await adminDAO.createCategory({ label: trimmedLabel })
      emit('saved', created)
      toast.success('Succes !', 'La categorie a bien ete creee.')
    }

    emit('close')
  } catch (e) {
    const message = (e as { response?: { data?: { message?: string } } })?.response?.data?.message
    error.value = message ?? (isEditMode.value
      ? 'Impossible de modifier la categorie.'
      : 'Impossible de creer la categorie.')
  } finally {
    isSaving.value = false
  }
}
</script>

<template>
  <CustomModal :is-open="isOpen" header-shade="accent" @close="$emit('close')">
    <template #header>
      <span class="font-bold">{{ isEditMode ? 'Modification' : 'Création' }}</span>
      -
      {{ isEditMode ? (category?.label ?? '') : 'Nouvelle catégorie' }}
    </template>

    <template #body>
      <div class="space-y-6">
        <div v-if="error" class="flex items-center gap-2 rounded-lg bg-danger-50 border border-danger-200 px-4 py-3 text-sm text-danger-700">
          <i class="fa-solid fa-circle-exclamation shrink-0" />
          {{ error }}
        </div>

        <section>
          <h3 class="text-lg font-semibold text-gray-800 mb-3">Informations de la catégorie</h3>
          <div class="space-y-4">
            <InputText
              v-model="label"
              label="Nom"
              placeholder="Nom de la categorie"
              required
            />
          </div>
        </section>

        <hr class="border-t border-text-placeholder">
      </div>
    </template>

    <template #footer-start>
      <Button variant="outline" shade="neutral" @click="$emit('close')">Annuler</Button>
    </template>

    <template #footer-end>
      <Button
        variant="fill"
        shade="accent"
        :disabled="isSaving || !hasChanges"
        @click="handleConfirm"
      >
        <i v-if="isSaving" class="fa-solid fa-spinner fa-spin" />
        {{ isEditMode ? 'Enregistrer les modifications' : 'Créer la categorie' }}
      </Button>
    </template>
  </CustomModal>
</template>