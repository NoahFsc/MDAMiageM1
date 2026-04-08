<script setup lang="ts">
import { cn } from '@/utils/cn'

interface Option {
  value: string | number
  label: string
}

interface Props {
  label?: string
  modelValue: string | number
  options: Option[]
  placeholder?: string
  required?: boolean
  disabled?: boolean
  selectClass?: string
}

withDefaults(defineProps<Props>(), {
  label: '',
  placeholder: 'Sélectionnez une option',
  selectClass: '',
})

const emit = defineEmits<{ 'update:modelValue': [value: string | number] }>()

function handleChange(event: Event) {
  const target = event.target as HTMLSelectElement
  emit('update:modelValue', target.value)
}
</script>

<template>
  <div class="w-full">
    <label v-if="label" class="block mb-2 font-medium text-text-darker">
      {{ label }}
      <span v-if="required" class="text-danger-500 font-bold">*</span>
    </label>
    <div class="relative">
      <select
        :value="modelValue"
        :disabled="disabled"
        :class="cn(
          'w-full appearance-none px-5 py-3 pr-12 border border-accent-10 rounded-full focus:outline-none focus:ring-2 focus:border-accent-400 focus:ring-accent-10 transition-colors shadow-sm cursor-pointer',
          disabled ? 'bg-bg-500 cursor-not-allowed text-text-disabled' : 'bg-white',
          !modelValue ? 'text-text-lighter' : 'text-text-darker',
          selectClass,
        )"
        @change="handleChange"
      >
        <option value="" disabled>{{ placeholder }}</option>
        <option v-for="option in options" :key="option.value" :value="option.value">
          {{ option.label }}
        </option>
      </select>
      <i
        class="fas fa-chevron-down absolute right-5 top-1/2 -translate-y-1/2 text-text-placeholder pointer-events-none"
      />
    </div>
  </div>
</template>
