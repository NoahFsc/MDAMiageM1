<script setup lang="ts" generic="T extends string">
import { computed } from 'vue'
import Button from '@/presentation/components/commons/Button.vue'

interface Option {
  value: T
  label: string
  icon?: string
}

interface Props {
  modelValue: T[]
  options: Option[]
  label?: string
  required?: boolean
  error?: string
  shade?: 'primary' | 'accent'
}

const props = withDefaults(defineProps<Props>(), {
  label: '',
  required: false,
  error: '',
  shade: 'primary'
})

const emit = defineEmits<{
  'update:modelValue': [value: T[]]
}>()

const isSelected = (value: T) => {
  return props.modelValue.includes(value)
}

const toggleOption = (value: T) => {
  const newValue = isSelected(value)
    ? props.modelValue.filter(v => v !== value)
    : [...props.modelValue, value]
  emit('update:modelValue', newValue)
}

const buttonShade = computed(() => {
  return props.error ? 'danger' : props.shade
})

const selectedClass = computed(() => {
  return props.shade === 'accent'
    ? 'bg-accent-500/20 border-accent-600 hover:bg-accent-500/20 transition-all'
    : 'bg-primary-500/20 border-primary-600 hover:bg-primary-500/20 transition-all'
})
</script>

<template>
  <div class="w-full">
    <label v-if="label" class="block text-sm font-medium text-text-dark mb-3">
      {{ label }}
      <span v-if="required" class="text-danger-500 font-bold">*</span>
    </label>
    
    <div class="flex flex-wrap gap-3">
      <Button
        v-for="option in options"
        :key="option.value"
        variant="select"
        :shade="buttonShade"
        :class="isSelected(option.value) ? selectedClass : 'transition-all'"
        @click="toggleOption(option.value)"
      >
        <span class="inline-flex items-center gap-2">
          <i v-if="option.icon" :class="option.icon"></i>
          {{ option.label }}
        </span>
      </Button>
    </div>

    <p v-if="error" class="mt-2 text-sm text-danger-500">
      {{ error }}
    </p>
  </div>
</template>
