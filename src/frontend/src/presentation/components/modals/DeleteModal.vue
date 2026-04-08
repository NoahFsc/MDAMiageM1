<script setup lang="ts">
import { ref, computed, watch } from 'vue'
import CustomModal from '@/presentation/components/modals/CustomModal.vue'
import SelectInput from '@/presentation/components/forms/SelectInput.vue'
import Button from '@/presentation/components/commons/Button.vue'

interface ReasonOption {
  value: string
  label: string
}

const props = defineProps<{
  isOpen: boolean
  title: string
  loading: boolean
  reasons?: ReasonOption[]
  requireReason?: boolean
}>()

const emit = defineEmits<{
  close: []
  confirm: [reason?: string]
}>()

const selectedReason = ref('')

watch(() => props.isOpen, (open) => {
  if (!open) selectedReason.value = ''
})

const isConfirmDisabled = computed(() =>
  props.loading || (props.requireReason === true && !selectedReason.value)
)

function handleConfirm() {
  emit('confirm', selectedReason.value || undefined)
}
</script>

<template>
  <CustomModal :is-open="isOpen" header-shade="danger" @close="$emit('close')">
    <template #header>
      <span class="font-bold">Suppression</span> - {{ title }}
    </template>

    <template #body>
      <div class="space-y-4">
        <div class="flex items-start gap-3 rounded-lg bg-danger-50 border border-danger-200 p-4">
          <div class="flex h-10 w-10 shrink-0 items-center justify-center rounded-full bg-danger-100">
            <i class="fa-solid fa-triangle-exclamation text-danger-500 text-lg" />
          </div>
          <div>
            <p class="font-semibold text-danger-700">ATTENTION : Cette action est irréversible.</p>
            <p class="text-sm text-danger-600 mt-1">
              Toutes les données seront définitivement effacées.
            </p>
          </div>
        </div>

        <SelectInput
          v-if="reasons && reasons.length > 0"
          v-model="selectedReason"
          label="Motif de la suppression"
          placeholder="Sélectionnez un motif"
          :options="reasons"
          :required="requireReason"
        />
      </div>
    </template>

    <template #footer-start>
      <Button variant="outline" shade="neutral" @click="$emit('close')">Annuler</Button>
    </template>

    <template #footer-end>
      <Button
        variant="fill"
        shade="danger"
        :disabled="isConfirmDisabled"
        @click="handleConfirm"
      >
        <i v-if="loading" class="fa-solid fa-spinner fa-spin" />
        <i v-else class="fa-solid fa-trash" />
        Supprimer
      </Button>
    </template>
  </CustomModal>
</template>
