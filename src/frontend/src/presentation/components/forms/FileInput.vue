<script setup lang="ts">
import { ref, computed } from 'vue';

interface Props {
  label?: string;
  modelValue?: File | null;
  accept?: string;
  maxSize?: number;
  required?: boolean;
  disabled?: boolean;
  showFormatsInfo?: boolean;
}

const props = withDefaults(defineProps<Props>(), {
  accept: 'image/png, image/jpeg, application/pdf',
  maxSize: 5242880, // 5Mo en octets
  showFormatsInfo: true,
  modelValue: null,
  label: '',
});

const emit = defineEmits<{ 'update:modelValue': [value: File | null] }>();

const fileInput = ref<HTMLInputElement | null>(null);
const error = ref<string>('');

const fileName = computed(() => {
  return props.modelValue?.name || 'Aucun fichier choisi';
});

const acceptedFormats = `Formats acceptés : PDF, JPG, PNG (Max ${props.maxSize / (1024 * 1024)} Mo)`;

const handleFileChange = (event: Event) => {
  const target = event.target as HTMLInputElement;
  const file = target.files?.[0] || null;
  
  error.value = '';
  
  if (file) {
    const extension = file.name.toLowerCase().split('.').pop();
    const allowedExtensions = ['pdf', 'jpg', 'jpeg', 'png'];
    
    if (!extension || allowedExtensions.indexOf(extension) === -1) {
      error.value = 'Type de fichier non accepté. Veuillez sélectionner un fichier PDF, JPG ou PNG.';
      target.value = '';
      return;
    }
    
    if (file.size > props.maxSize) {
      error.value = `Le fichier est trop volumineux. Taille maximale : ${props.maxSize / (1024 * 1024)} Mo`;
      target.value = '';
      return;
    }
  }
  
  emit('update:modelValue', file);
};

const openFileDialog = () => {
  if (!props.disabled) {
    fileInput.value?.click();
  }
};
</script>

<template>
  <div class="w-full">
    <label v-if="label" class="block mb-2 font-medium text-text-darker">
      {{ label }}
      <span v-if="required" class="text-danger-500 font-bold">*</span>
    </label>
    
    <div class="">
      <div
      :class="[
        'gap-4 flex items-center border rounded-full bg-white shadow-sm',
        error ? 'border-danger-500' : 'border-accent-10'
      ]">
        <button
          type="button"
          :disabled="disabled"
          class="h-12 w-39 bg-accent-10 text-accent-500 font-semibold rounded-full hover:bg-accent-400/20 transition-colors shadow-sm disabled:opacity-50 disabled:cursor-not-allowed"
          @click="openFileDialog"
        >
          Choisir un fichier
        </button>
        
        <span :class="['text-text-placeholder', modelValue && 'text-text-darker']">
          {{ fileName }}
        </span>
      </div>
      
      <p v-if="error" class="mt-2 text-danger-500">
        {{ error }}
      </p>
      <p v-if="showFormatsInfo" class="mt-4 text-text-placeholder">
        {{ acceptedFormats }}
      </p>
      
      <input
        ref="fileInput"
        type="file"
        :accept="accept"
        :disabled="disabled"
        class="hidden"
        @change="handleFileChange"
      />
    </div>
  </div>
</template>

<style scoped>
</style>
