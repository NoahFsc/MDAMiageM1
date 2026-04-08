<script setup lang="ts">
import { ref } from 'vue';

withDefaults(defineProps<{
  modelValue: number;
  maxStars?: number;
}>(), {
  maxStars: 5
});

const emit = defineEmits<{
  (e: 'update:modelValue', value: number): void;
}>();

const hovered = ref(0);

function setHovered(star: number): void {
  hovered.value = star;
}

function updateValue(star: number): void {
  emit('update:modelValue', star);
}
</script>


<template>
  <div class="flex flex-col gap-1">
    <span class="font-medium text-gray-800">Note <span class="text-red-500">*</span></span>
    <div class="flex items-center">
      <span
        v-for="star in maxStars"
        :key="star"
        class="text-3xl cursor-pointer select-none transition-colors duration-200 outline-none"
        :class="star <= (hovered || modelValue) ? 'text-yellow-400' : 'text-gray-300'"
        role="button"
        tabindex="0"
        :aria-label="`Donner ${star} étoile(s)`"
        @mouseover="setHovered(star)"
        @mouseleave="setHovered(0)"
        @click="updateValue(star)"
        @keydown.enter="updateValue(star)"
      >
        {{ star <= (hovered || modelValue) ? '★' : '☆' }}
      </span>
    </div>
  </div>
</template>