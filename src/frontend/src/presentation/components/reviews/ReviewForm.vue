<script setup lang="ts">
import { ref } from 'vue'
import CustomModal from '@/presentation/components/modals/CustomModal.vue'
import NotePicker from '@/presentation/components/commons/NotePicker.vue'
import TextArea from '@/presentation/components/forms/TextArea.vue'
import Button from '@/presentation/components/commons/Button.vue'

defineProps<{
  isOpen: boolean
  listingTitle: string
}>()

const emit = defineEmits<{
  close: []
  confirm: [payload: { note: number; description: string }]
}>()

const note = ref(0)
const description = ref('')

const isValid = computed(() => note.value > 0 && description.value.trim().length > 0)

function handleClose() {
  emit('close')
}

function handleConfirm() {
  if (!isValid.value) return
  emit('confirm', { note: note.value, description: description.value.trim() })
}
</script>

<script lang="ts">
import { computed } from 'vue'
</script>

<template>
  <CustomModal :is-open="isOpen" @close="handleClose">
    <template #header>
      <span class="font-bold">Donner votre avis</span>
      <span class="font-normal"> - {{ listingTitle }}</span>
    </template>

    <template #body>
      <div class="flex flex-col gap-5">
        <NotePicker v-model="note" />
        <TextArea
          v-model="description"
          label="Description"
          :required="true"
          placeholder="Dites-nous ce que vous avez pensé de votre expérience, la qualité de votre échange..."
          :rows="6"
        />
      </div>
    </template>

    <template #footer-end>
      <div class="flex gap-3 justify-end w-full">
        <Button variant="outline" shade="neutral" @click="handleClose">
          Annuler
        </Button>
        <Button variant="fill" shade="accent" :disabled="!isValid" @click="handleConfirm">
          <i class="fa-solid fa-check mr-1" /> Confirmer
        </Button>
      </div>
    </template>
  </CustomModal>
</template>
