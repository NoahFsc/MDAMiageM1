<script setup lang="ts">
import { ref, onMounted, onUnmounted } from 'vue'

const props = withDefaults(
  defineProps<{
    title: string
    description: string
    type?: 'success' | 'error'
    duration?: number // Durée en millisecondes
  }>(),
  {
    type: 'success',
    duration: 3000
  }
)

const progress = ref(0)
let intervalId: number | null = null
let startTime: number | null = null

onMounted(() => {
  startTime = Date.now()
  const adjustedDuration = props.duration - 250
  
  intervalId = window.setInterval(() => {
    const elapsed = Date.now() - startTime!
    const percentage = Math.min((elapsed / adjustedDuration) * 100, 100)
    progress.value = percentage
    
    if (percentage >= 100) {
      if (intervalId !== null) {
        clearInterval(intervalId)
      }
    }
  }, 16)
})

onUnmounted(() => {
  if (intervalId !== null) {
    clearInterval(intervalId)
  }
})
</script>

<template>
  <div
    class="relative flex items-center gap-2.5 px-5 py-2.5 rounded-lg shadow-md bg-white border border-text-disabled"
  >
    <!-- Les icons -->
      <div
        :class="[
          'shrink-0 w-9.5 h-9.5 rounded-lg flex items-center justify-center',
          type === 'success' && 'bg-success-500/20 text-success-500',
          type === 'error' && 'bg-danger-500/20 text-danger-500',
        ]"
      >
        <i
          :class="[
            'text-xl',
            type === 'success' && 'fa-solid fa-check',
            type === 'error' && 'fa-solid fa-xmark',
          ]"
        ></i>
      </div>

      <!-- Les labels -->
      <div class="flex-1 flex flex-col">
        <div class="font-semibold text-xs text-text-darker">
          {{ title }}
        </div>
        <div class="text-xs text-text-light">
          {{ description }}
        </div>
      </div>
    
    <!-- La barre de progression -->
    <div class="absolute bottom-0 left-0 w-full h-1 bg-text-disabled overflow-hidden rounded-b-lg">
      <div
        :class="[
          'h-full transition-all ease-linear',
          type === 'success' && 'bg-success-400',
          type === 'error' && 'bg-danger-400',
        ]"
        :style="{ width: progress + '%' }"
      ></div>
    </div>
  </div>
</template>
