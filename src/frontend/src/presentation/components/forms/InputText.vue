<script setup lang="ts">
interface Props {
  label?: string
  modelValue: string
  placeholder?: string
  required?: boolean
  error?: string
  disabled?: boolean
  name?: string
  type?: 'text' | 'email' | 'password'
  iconStart?: string // Classes FontAwesome, ex: 'fas fa-search'
  iconEnd?: string // Classes FontAwesome, ex: 'fas fa-user'
}

interface Emits {
  (e: 'update:modelValue', value: string): void
  (e: 'iconEndClick'): void
}

withDefaults(defineProps<Props>(), {
  name: '',
  type: 'text',
  placeholder: '',
  error: '',
  iconEnd: '',
  iconStart: '',
  label: '',
})

const emit = defineEmits<Emits>()

const handleInput = (event: Event) => {
  const target = event.target as HTMLInputElement
  emit('update:modelValue', target.value)
}
</script>

<template>
  <div class="w-full">
    <label v-if="label" :for="name || undefined" class="block mb-2 font-medium text-text-darker">
      {{ label }}
      <span v-if="required" class="text-danger-500 font-bold">*</span>
    </label>
    <div class="relative">
      <i
        v-if="iconStart"
        :class="[iconStart, 'absolute left-5 top-1/2 -translate-y-1/2 text-text-placeholder']"
      ></i>
      <input
        :id="name || undefined"
        :name="name || undefined"
        :type="type"
        :value="modelValue"
        :placeholder="placeholder"
        :disabled="disabled"
        :class="[
          'w-full px-5 py-3 rounded-full focus:outline-none border border-accent-10 text-text-darker placeholder:text-text-placeholder shadow-sm',
          iconStart ? 'pl-12' : 'pl-4',
          iconEnd ? 'pr-12' : 'pr-4',
          error
            ? 'border-danger-500 focus:border-danger-500 focus:ring-danger-500/10'
            : 'border-accent-10 focus:border-accent-400 focus:ring-accent-10',
          disabled ? 'bg-bg-500 cursor-not-allowed text-text-disabled' : 'bg-white',
        ]"
        @input="handleInput"
      />
      <i
        v-if="iconEnd"
        :class="[
          iconEnd,
          'absolute right-5 top-1/2 -translate-y-1/2 text-text-placeholder text-lg leading-none',
          { 'cursor-pointer hover:text-text-light transition-colors': $attrs.onIconEndClick },
        ]"
        @click="emit('iconEndClick')"
      />
    </div>
    <p v-if="error" class="mt-2 text-danger-500">
      {{ error }}
    </p>
  </div>
</template>

<style scoped></style>
