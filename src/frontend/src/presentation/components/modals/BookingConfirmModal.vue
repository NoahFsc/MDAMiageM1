<script setup lang="ts">
import { computed } from 'vue'
import CustomModal from '@/presentation/components/modals/CustomModal.vue'
import Button from '@/presentation/components/commons/Button.vue'

const props = defineProps<{
  isOpen: boolean
  ownerFullName: string
  selectedDates: string[]
  loading: boolean
}>()

const emit = defineEmits<{
  close: []
  confirm: []
}>()

const dateLabel = computed(() => {
  if (props.selectedDates.length === 0) return ''
  const sorted = [...props.selectedDates].sort()
  const start = new Date(sorted[0]!)
  const end = new Date(sorted[sorted.length - 1]!)
  const fmt = (d: Date) =>
    d.toLocaleDateString('fr-FR', { day: 'numeric', month: 'long', year: 'numeric' })
  if (sorted.length === 1) return fmt(start)
  const startDay = start.getDate()
  const endFmt = fmt(end)
  if (
    sorted.length === 2 &&
    start.getMonth() === end.getMonth() &&
    start.getFullYear() === end.getFullYear()
  ) {
    return `${startDay} et ${endFmt}`
  }
  return `du ${fmt(start)} au ${endFmt}`
})

const prefix = computed(() => (props.selectedDates.length > 2 ? '' : 'pour le'))
</script>

<template>
  <CustomModal :is-open="isOpen" @close="emit('close')">
    <template #header>
      <span class="font-bold">Confirmation</span> - Réservation
    </template>

    <template #body>
      <div class="flex items-start gap-4">
        <div class="shrink-0 size-12 rounded-xl bg-primary-10 flex items-center justify-center">
          <i class="fa-regular fa-box text-primary-500 text-xl"></i>
        </div>
        <p class="text-text-dark leading-relaxed">
          Cette action enverra une proposition de réservation à
          <strong>{{ ownerFullName }}</strong>
          {{ prefix }}
          <strong>{{ dateLabel }}</strong
          >. Vous serez renvoyé vers la messagerie. En êtes-vous certain ?
        </p>
      </div>
    </template>

    <template #footer-end>
      <Button variant="outline" shade="neutral" @click="emit('close')"> Annuler </Button>
      <Button variant="fill" shade="accent" :disabled="loading" @click="emit('confirm')">
        <span class="inline-flex items-center gap-2">
          <i v-if="loading" class="fa-solid fa-spinner fa-spin" />
          <i v-else class="fa-regular fa-paper-plane" />
          Envoyer
        </span>
      </Button>
    </template>
  </CustomModal>
</template>
