<script setup lang="ts">
import { computed } from 'vue'
import type { AdminReviewDto } from '@/domain/daos/IAdminDAO'
import CustomModal from '@/presentation/components/modals/CustomModal.vue'
import Button from '@/presentation/components/commons/Button.vue'

const props = defineProps<{
  isOpen: boolean
  review: AdminReviewDto | null
}>()

defineEmits<{
  close: []
}>()

const formattedDate = computed(() => {
  if (!props.review?.reviewDate) return '—'
  return new Intl.DateTimeFormat('fr-FR', {
    day: '2-digit',
    month: 'long',
    year: 'numeric',
  }).format(new Date(props.review.reviewDate))
})
</script>

<template>
  <CustomModal :is-open="isOpen" header-shade="neutral" @close="$emit('close')">
    <template #header>
      Détail de l'avis #{{ review?.bookingId }}
    </template>

    <template #body>
      <dl v-if="review" class="space-y-4 text-sm">
        <div class="flex flex-col gap-1">
          <dt class="font-semibold text-text-darker">Note</dt>
          <dd>
            <span class="flex gap-1">
              <i
                v-for="i in 5"
                :key="i"
                :class="i <= review.note ? 'fa-solid fa-star text-accent-400' : 'fa-regular fa-star text-text-disabled'"
                class="text-base"
              />
            </span>
          </dd>
        </div>

        <div class="flex flex-col gap-1">
          <dt class="font-semibold text-text-darker">Commentaire</dt>
          <dd class="text-text-light leading-relaxed">
            {{ review.comment ?? 'Aucun commentaire' }}
          </dd>
        </div>

        <div class="flex flex-col gap-1">
          <dt class="font-semibold text-text-darker">Date de l'avis</dt>
          <dd class="text-text-light">{{ formattedDate }}</dd>
        </div>

        <div class="flex flex-col gap-1">
          <dt class="font-semibold text-text-darker">Auteur concerné</dt>
          <dd class="text-text-light">{{ review.ownerFirstName }} {{ review.ownerLastName }}</dd>
        </div>

        <div class="flex flex-col gap-1">
          <dt class="font-semibold text-text-darker">Auteur de l'avis</dt>
          <dd class="text-text-light">{{ review.borrowerFirstName }} {{ review.borrowerLastName }}</dd>
        </div>
      </dl>
    </template>

    <template #footer-end>
      <Button variant="fill" shade="neutral" @click="$emit('close')">Fermer</Button>
    </template>
  </CustomModal>
</template>
