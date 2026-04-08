<script setup lang="ts">
import { computed } from 'vue'
import Button from '@/presentation/components/commons/Button.vue'
import BookingCalendar from '@/presentation/components/commons/BookingCalendar.vue'

const props = defineProps<{
  submitting: boolean
  showCounterProposal: boolean
  selectedDates: string[]
  disabledDates: string[]
}>()

const emit = defineEmits<{
  accept: []
  reject: []
  cancelCounterProposal: []
  updateCounterProposalDates: [dates: string[]]
  submitCounterProposal: []
}>()

const hasValidRange = computed(() => props.selectedDates.length >= 2)
</script>

<template>
  <div v-if="!showCounterProposal" class="flex flex-col gap-3 p-3">
    <div class="flex gap-2">
      <Button variant="fill" shade="accent" class="flex-1" :disabled="submitting" @click="$emit('accept')">
        <i class="fa-solid fa-check mr-1" />
        Valider
      </Button>
      <Button variant="outline" shade="danger" class="flex-1" :disabled="submitting" @click="$emit('reject')">
        <i class="fa-solid fa-xmark mr-1" />
        Refuser
      </Button>
    </div>
  </div>

  <div v-else class="flex flex-col gap-3 p-3">
    <div class="flex items-center gap-2">
      <i class="fa-regular fa-calendar-range text-accent-600"></i>
      <p class="text-sm font-semibold text-text-darker">Reproposer une date</p>
    </div>

    <BookingCalendar
      :range="true"
      :selected-dates="selectedDates"
      :disabled-dates="disabledDates"
      @select-range="emit('updateCounterProposalDates', $event)"
    />

    <div class="flex gap-2">
      <Button
        variant="ghost"
        shade="neutral"
        class="flex-1"
        :disabled="submitting"
        @click="$emit('cancelCounterProposal')"
      >
        Retour
      </Button>
      <Button
        variant="fill"
        shade="accent"
        class="flex-1"
        :disabled="submitting || !hasValidRange"
        @click="$emit('submitCounterProposal')"
      >
        <i v-if="submitting" class="fas fa-spinner fa-spin mr-1" />
        <i v-else class="fa-regular fa-calendar-plus mr-1" />
        Proposer
      </Button>
    </div>
  </div>
</template>