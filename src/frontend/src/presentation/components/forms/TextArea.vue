<script setup lang="ts">
import { computed, useId } from 'vue';

interface Props {
  label: string;
  modelValue: string;
  placeholder?: string;
  required?: boolean;
  disabled?: boolean;
  maxLength?: number;
  rows?: number;
}

interface Emits {
  (e: 'update:modelValue', value: string): void;
}

const props = withDefaults(defineProps<Props>(), {
  rows: 5,
  maxLength: 500,
  placeholder: ''
});

const emit = defineEmits<Emits>();

const textareaId = useId();
const characterCount = computed(() => props.modelValue.length);

const handleInput = (event: Event) => {
  const target = event.target as HTMLTextAreaElement;
  emit('update:modelValue', target.value);
};
</script>

<template>
  <div class="w-full">
    <label :for="textareaId" class="block mb-2 font-medium text-text-darker">
      {{ label }}
      <span v-if="required" class="text-danger-500 font-bold">*</span>
    </label>
    <textarea
      :id="textareaId"
      :value="modelValue"
      :placeholder="placeholder"
      :disabled="disabled"
      :maxlength="maxLength"
      :rows="rows"
      :class="[
        'w-full px-5 py-3 border rounded-3xl focus:outline-none border-accent-10 text-text-darker placeholder:text-text-placeholder resize-none focus:border-accent-400 focus:ring-accent-10 shadow-sm',
        disabled ? 'bg-bg-500 cursor-not-allowed text-text-disabled' : 'bg-white'
      ]"
      @input="handleInput"
    />
    <div class="flex justify-end mt-2">
      <p class="text-sm text-text-lighter">
        {{ characterCount }} / {{ maxLength }} caractères
      </p>
    </div>
  </div>
</template>

<style scoped>
</style>
