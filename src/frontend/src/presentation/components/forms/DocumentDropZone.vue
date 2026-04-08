<script setup lang="ts">
import { ref } from 'vue'

interface Props {
  modelValue: File | null
  disabled?: boolean
}

const props = withDefaults(defineProps<Props>(), { disabled: false })

const emit = defineEmits<{ 'update:modelValue': [file: File | null] }>()

const fileInput = ref<HTMLInputElement | null>(null)
const isDragging = ref(false)
const error = ref('')

const validateFile = (file: File): string | null => {
  const ext = file.name.toLowerCase().split('.').pop()
  const allowedExtensions = ['pdf', 'jpg', 'jpeg', 'png']
  if (!ext || !allowedExtensions.includes(ext)) {
    return 'Format non accepté. Utilisez PDF, JPG ou PNG.'
  }
  if (file.size > 5 * 1024 * 1024) {
    return 'Fichier trop volumineux. Taille maximale : 5 Mo.'
  }
  return null
}

const handleFile = (file: File) => {
  error.value = ''
  const validationError = validateFile(file)
  if (validationError) {
    error.value = validationError
    return
  }
  emit('update:modelValue', file)
}

const handleDrop = (event: DragEvent) => {
  isDragging.value = false
  if (props.disabled) return
  const file = event.dataTransfer?.files?.[0]
  if (file) handleFile(file)
}

const handleDragOver = (event: DragEvent) => {
  event.preventDefault()
  if (!props.disabled) isDragging.value = true
}

const handleDragLeave = () => {
  isDragging.value = false
}

const handleFileChange = (event: Event) => {
  const target = event.target as HTMLInputElement
  const file = target.files?.[0]
  if (file) {
    handleFile(file)
    target.value = ''
  }
}

const openFileDialog = () => {
  if (!props.disabled) fileInput.value?.click()
}

const removeFile = () => {
  error.value = ''
  emit('update:modelValue', null)
}
</script>

<template>
  <div class="w-full flex flex-col gap-1">
    <!-- Zone drag-drop (état vide) -->
    <div
      v-if="!modelValue"
      :class="[
        'border-2 border-dashed rounded-2xl p-6 transition-all duration-200 cursor-pointer',
        isDragging && !disabled
          ? 'border-accent-500 bg-accent-10'
          : error
            ? 'border-danger-500 bg-danger-500/5'
            : 'border-text-disabled bg-white hover:border-accent-400 hover:bg-accent-10/50',
        disabled && 'opacity-50 cursor-not-allowed',
      ]"
      @click="openFileDialog"
      @drop.prevent="handleDrop"
      @dragover.prevent="handleDragOver"
      @dragleave="handleDragLeave"
    >
      <div class="flex flex-col items-center gap-2 text-center">
        <div
          :class="[
            'w-12 h-12 rounded-full flex items-center justify-center transition-colors',
            isDragging && !disabled ? 'bg-accent-500/20' : 'bg-text-disabled/20',
          ]"
        >
          <i
            :class="[
              'fa-regular fa-square-plus text-2xl',
              isDragging && !disabled ? 'text-accent-500' : 'text-text-placeholder',
            ]"
          />
        </div>
        <div>
          <p class="text-text-dark font-medium text-sm">Glissez pour remplacer</p>
          <p class="text-text-lighter text-xs">ou cliquez pour parcourir vos fichiers</p>
        </div>
        <p class="text-text-placeholder text-xs">PDF, JPG, PNG – Max 5 Mo</p>
      </div>
      <input
        ref="fileInput"
        type="file"
        accept="application/pdf,image/jpeg,image/jpg,image/png"
        class="hidden"
        :disabled="disabled"
        @change="handleFileChange"
      />
    </div>

    <!-- Etat rempli : affiche le nom du fichier -->
    <div
      v-else
      class="flex items-center justify-between gap-3 border border-accent-10 rounded-2xl px-4 py-3 bg-white"
    >
      <div class="flex items-center gap-2 min-w-0">
        <i class="fa-regular fa-file text-accent-500 shrink-0" />
        <span class="text-sm text-text-dark truncate">{{ modelValue.name }}</span>
      </div>
      <button
        type="button"
        :disabled="disabled"
        class="shrink-0 w-6 h-6 flex items-center justify-center rounded-full hover:bg-danger-500/10 transition-colors disabled:opacity-50 disabled:cursor-not-allowed"
        @click="removeFile"
      >
        <i class="fa-solid fa-xmark text-danger-500 text-sm" />
      </button>
    </div>

    <!-- Erreur de validation -->
    <p v-if="error" class="text-danger-500 text-xs">{{ error }}</p>
  </div>
</template>
