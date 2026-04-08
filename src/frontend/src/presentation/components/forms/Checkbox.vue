<script setup lang="ts">
import { computed } from 'vue';

interface Props {
  modelValue: boolean;
  label?: string;
  required?: boolean;
  id?: string;
  error?: string;
}

const props = withDefaults(defineProps<Props>(), {
  label: '',
  required: false,
  id: '',
  error: ''
});

const emit = defineEmits<{
  'update:modelValue': [value: boolean];
}>();

const checked = computed({
  get: () => props.modelValue,
  set: (value: boolean) => emit('update:modelValue', value)
});
</script>

<template>
  <div class="w-full">
    <div class="flex items-center gap-3">
      <input
        v-model="checked"
        type="checkbox"
        :class="[
        'w-6 h-6 border rounded cursor-pointer bg-white hover:border-text-lighter focus:ring-2 focus:ring-accent-500 focus:outline-none',
          error
            ? 'border-danger-500 checked:border-danger-500 accent-danger-500 focus:ring-danger-500/10'
            : 'border-text-disabled checked:border-accent-400 accent-accent-400 focus:ring-accent-500'
        ]"
      />
      <label class="select-none text-text-dark">
        <span v-if="label">{{ label  }}</span>
        <slot v-else />
        <span v-if="required" class="text-danger-500 font-bold">*</span>
      </label>
    </div>
    <p v-if="error" class="mt-2 text-danger-500">
      {{ error }}
    </p>
  </div>
</template>
