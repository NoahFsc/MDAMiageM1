<script setup lang="ts">
import Button from '@/presentation/components/commons/Button.vue'
import BookingStatusBanner from '@/presentation/components/messaging/booking/BookingStatusBanner.vue'

defineProps<{
  reviewed?: boolean
}>()

const emit = defineEmits<{
  review: []
}>()
</script>

<template>
  <BookingStatusBanner v-if="reviewed" label="Note envoyée" variant="success" />
  <div v-else class="p-3">
    <Button variant="fill" shade="accent" class="w-full justify-center" @click="emit('review')">
      <i class="fa-regular fa-play mr-2" /> Noter la prestation
    </Button>
  </div>
</template>
