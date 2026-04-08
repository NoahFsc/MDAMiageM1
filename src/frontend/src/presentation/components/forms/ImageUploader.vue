<script setup lang="ts">
import { ref, computed } from 'vue'

interface Props {
  label?: string
  modelValue?: File[]
  maxFiles?: number
  maxSize?: number
  required?: boolean
  disabled?: boolean
  existingPhotos?: { id: number; url: string }[]
  deletedIds?: number[]
}

const props = withDefaults(defineProps<Props>(), {
  label: '',
  modelValue: () => [],
  maxFiles: 5,
  maxSize: 5242880, // 5Mo en octets
  required: false,
  disabled: false,
  existingPhotos: () => [],
  deletedIds: () => [],
})

const emit = defineEmits<{
  'update:modelValue': [files: File[]]
  'update:deletedIds': [ids: number[]]
}>()

const fileInput = ref<HTMLInputElement | null>(null)
const isDragging = ref(false)
const error = ref<string>('')

const previews = computed(() => {
  return props.modelValue.map((file) => ({
    file,
    url: URL.createObjectURL(file),
  }))
})

const existingCount = computed(() =>
  (props.existingPhotos ?? []).filter(p => !(props.deletedIds ?? []).includes(p.id)).length
)

const canAddMore = computed(() => existingCount.value + props.modelValue.length < props.maxFiles)

const removeExisting = (id: number) => {
  const current = props.deletedIds ?? []
  emit('update:deletedIds', current.includes(id)
    ? current.filter(x => x !== id)
    : [...current, id])
}

const validateFile = (file: File): string | null => {
  const allowedTypes = ['image/jpeg', 'image/jpg', 'image/png', 'image/webp']
  
  if (!allowedTypes.includes(file.type)) {
    return 'Format non accepté. Utilisez JPG, PNG ou WEBP.'
  }
  
  if (file.size > props.maxSize) {
    return `Fichier trop volumineux. Taille maximale : ${props.maxSize / (1024 * 1024)}Mo`
  }
  
  return null
}

const addFiles = (files: FileList | File[]) => {
  error.value = ''
  const filesArray = Array.from(files)
  const newFiles: File[] = []
  
  for (const file of filesArray) {
    if (props.modelValue.length + newFiles.length >= props.maxFiles) {
      error.value = `Maximum ${props.maxFiles} images autorisées`
      break
    }
    
    const validationError = validateFile(file)
    if (validationError) {
      error.value = validationError
      continue
    }
    
    newFiles.push(file)
  }
  
  if (newFiles.length > 0) {
    emit('update:modelValue', [...props.modelValue, ...newFiles])
  }
}

const handleFileChange = (event: Event) => {
  const target = event.target as HTMLInputElement
  if (target.files && target.files.length > 0) {
    addFiles(target.files)
    target.value = '' // Reset input pour permettre de sélectionner le même fichier
  }
}

const handleDrop = (event: DragEvent) => {
  isDragging.value = false
  if (props.disabled) return
  
  const files = event.dataTransfer?.files
  if (files && files.length > 0) {
    addFiles(files)
  }
}

const handleDragOver = (event: DragEvent) => {
  event.preventDefault()
  if (!props.disabled) {
    isDragging.value = true
  }
}

const handleDragLeave = () => {
  isDragging.value = false
}

const openFileDialog = () => {
  if (!props.disabled && canAddMore.value) {
    fileInput.value?.click()
  }
}

const removeImage = (index: number) => {
  const newFiles = [...props.modelValue]
  newFiles.splice(index, 1)
  emit('update:modelValue', newFiles)
  error.value = ''
}
</script>

<template>
  <div class="w-full">
    <label v-if="label" class="block mb-2 font-medium text-text-darker">
      {{ label }}
      <span v-if="required" class="text-danger-500 font-bold">*</span>
    </label>

    <!-- Zone de dépôt -->
    <div
      v-if="canAddMore"
      :class="[
        'border-2 border-dashed rounded-2xl p-8 transition-all duration-200 cursor-pointer',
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
      <div class="flex flex-col items-center gap-3 text-center">
        <div
          :class="[
            'w-16 h-16 rounded-full flex items-center justify-center transition-colors',
            isDragging && !disabled ? 'bg-accent-500/20' : 'bg-text-disabled/20',
          ]"
        >
          <i
            :class="[
              'fa-regular fa-image text-3xl',
              isDragging && !disabled ? 'text-accent-500' : 'text-text-placeholder',
            ]"
          ></i>
        </div>

        <div>
          <p class="text-text-dark font-medium mb-1">Glissez vos photos ici</p>
          <p class="text-text-lighter text-sm">ou cliquez pour parcourir vos fichiers</p>
        </div>

        <p class="text-text-placeholder text-xs">JPG, PNG ou WEBP - Max {{ maxSize / (1024 * 1024) }}Mo</p>
      </div>

      <input
        ref="fileInput"
        type="file"
        accept="image/jpeg,image/jpg,image/png,image/webp"
        multiple
        class="hidden"
        :disabled="disabled"
        @change="handleFileChange"
      />
    </div>

    <!-- Message d'erreur -->
    <p v-if="error" class="mt-2 text-danger-500 text-sm">
      {{ error }}
    </p>

    <!-- Preview des images -->
    <div v-if="existingPhotos!.length > 0 || previews.length > 0" class="mt-4 grid grid-cols-2 sm:grid-cols-3 md:grid-cols-4 gap-4">
      <!-- Photos existantes -->
      <div
        v-for="photo in existingPhotos"
        :key="`existing-${photo.id}`"
        :class="[
          'relative group aspect-square rounded-lg overflow-hidden bg-text-disabled/10 border transition-all duration-200',
          (deletedIds ?? []).includes(photo.id)
            ? 'border-danger-500 opacity-50'
            : 'border-text-disabled/20',
        ]"
      >
        <img
          :src="photo.url"
          :alt="`Photo existante`"
          class="w-full h-full object-cover"
        />

        <!-- Overlay rouge si marquée pour suppression -->
        <div
          v-if="(deletedIds ?? []).includes(photo.id)"
          class="absolute inset-0 bg-danger-500/30 flex items-center justify-center pointer-events-none"
        >
          <i class="fa-solid fa-trash text-white text-2xl"></i>
        </div>

        <!-- Bouton toggle suppression -->
        <button
          type="button"
          class="absolute top-2 right-2 w-8 h-8 bg-danger-500 text-white rounded-full flex items-center justify-center opacity-0 group-hover:opacity-100 transition-opacity duration-200 hover:bg-danger-600 focus:outline-none focus:ring-2 focus:ring-danger-500 focus:ring-offset-2"
          :disabled="disabled"
          @click.stop="removeExisting(photo.id)"
        >
          <i class="fa-solid fa-xmark text-lg"></i>
        </button>

        <!-- Overlay au hover -->
        <div
          class="absolute inset-0 bg-black/0 group-hover:bg-black/10 transition-colors duration-200 pointer-events-none"
        ></div>
      </div>

      <!-- Nouvelles photos -->
      <div
        v-for="(preview, index) in previews"
        :key="`new-${index}`"
        class="relative group aspect-square rounded-lg overflow-hidden bg-text-disabled/10 border border-text-disabled/20"
      >
        <img
          :src="preview.url"
          :alt="`Preview ${index + 1}`"
          class="w-full h-full object-cover"
        />

        <!-- Bouton de suppression -->
        <button
          type="button"
          class="absolute top-2 right-2 w-8 h-8 bg-danger-500 text-white rounded-full flex items-center justify-center opacity-0 group-hover:opacity-100 transition-opacity duration-200 hover:bg-danger-600 focus:outline-none focus:ring-2 focus:ring-danger-500 focus:ring-offset-2"
          :disabled="disabled"
          @click.stop="removeImage(index)"
        >
          <i class="fa-solid fa-xmark text-lg"></i>
        </button>

        <!-- Overlay au hover -->
        <div
          class="absolute inset-0 bg-black/0 group-hover:bg-black/10 transition-colors duration-200 pointer-events-none"
        ></div>
      </div>
    </div>

    <!-- Info nombre d'images -->
    <p v-if="existingPhotos!.length > 0 || previews.length > 0" class="mt-2 text-text-lighter text-sm">
      {{ existingCount + previews.length }} / {{ maxFiles }} image{{ existingCount + previews.length > 1 ? 's' : '' }}
    </p>
  </div>
</template>
