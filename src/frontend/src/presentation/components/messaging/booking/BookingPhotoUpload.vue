<script setup lang="ts">
import { ref } from 'vue'
import Button from '@/presentation/components/commons/Button.vue'
import ImageUploader from '@/presentation/components/forms/ImageUploader.vue'

defineProps<{
  buttonLabel: string
  submitting: boolean
}>()

const emit = defineEmits<{
  confirm: [files: File[]]
}>()

const showUpload = ref(false)
const selectedFiles = ref<File[]>([])

function onConfirm() {
  if (selectedFiles.value.length === 0) return
  emit('confirm', selectedFiles.value)
}
</script>

<template>
  <!-- Bouton d'action initial -->
  <div v-if="!showUpload" class="p-3">
    <Button
      variant="fill"
      shade="accent"
      class="w-full"
      :disabled="submitting"
      @click="showUpload = true"
    >
      <i class="fa-regular fa-play mr-2" />
      {{ buttonLabel }}
    </Button>
  </div>

  <!-- Zone de dépôt de photos -->
  <div v-else class="p-3">
    <p class="mb-3 text-sm text-text-light">
      Veuillez ajouter des photos pour attester de l'état du matériel.
    </p>
    <ImageUploader
      v-model="selectedFiles"
      :max-files="5"
      :max-size="5242880"
    />
    <Button
      variant="fill"
      shade="accent"
      class="mt-3 w-full"
      :disabled="submitting || selectedFiles.length === 0"
      @click="onConfirm"
    >
      <i v-if="submitting" class="fas fa-spinner fa-spin mr-2" />
      <i v-else class="fa-solid fa-check mr-2" />
      Confirmer
    </Button>
  </div>
</template>
