<script setup lang="ts">
import type { BookingPhoto } from '@/domain/entities/Booking'
import Button from '@/presentation/components/commons/Button.vue'

defineProps<{
  photos: BookingPhoto[]
  acceptLabel: string
  submitting: boolean
}>()

defineEmits<{
  accept: []
  reject: []
}>()
</script>

<template>
  <div class="p-3">
    <p class="mb-2 text-sm text-text-lighter">
      Veuillez confirmer les photos prises par votre interlocuteur. Vous conviennent-elles ?
    </p>
    <div class="flex gap-2 overflow-x-auto pb-2">
      <img
        v-for="photo in photos"
        :key="photo.id"
        :src="photo.url"
        :alt="`Photo ${photo.index + 1}`"
        class="size-20 shrink-0 rounded-lg object-cover"
      />
    </div>
  </div>
  <div class="flex gap-2 px-3 pb-3">
    <Button
      variant="fill"
      shade="accent"
      class="flex-1"
      :disabled="submitting"
      @click="$emit('accept')"
    >
      <i class="fa-solid fa-check mr-1" />
      {{ acceptLabel }}
    </Button>
    <Button
      variant="outline"
      shade="danger"
      class="flex-1"
      :disabled="submitting"
      @click="$emit('reject')"
    >
      <i class="fa-solid fa-xmark mr-1" />
      Non
    </Button>
  </div>
</template>
