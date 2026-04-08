<script setup lang="ts">
import { onMounted, onUnmounted } from 'vue'
import Button from '@/presentation/components/commons/Button.vue'

const props = defineProps<{
  isOpen: boolean
  headerShade?: 'neutral' | 'danger' | 'accent'
}>()

const emit = defineEmits<{
  close: []
}>()

function handleClose() {
  emit('close')
}

function handleKeydown(event: KeyboardEvent) {
  if (event.key === 'Escape' && props.isOpen) {
    handleClose()
  }
}

onMounted(() => {
  window.addEventListener('keydown', handleKeydown)
})

onUnmounted(() => {
  window.removeEventListener('keydown', handleKeydown)
})
</script>

<template>
  <Teleport to="body">
    <Transition name="modal">
      <div
        v-if="isOpen"
        class="fixed inset-0 z-50 flex items-center justify-center p-4"
        role="dialog"
        aria-modal="true"
      >
        <!-- La croix -->
        <div
          class="absolute inset-0 bg-black/50"
          @click="handleClose"
        />

        <div class="modal-panel relative z-10 w-full sm:max-w-188.25 flex flex-col rounded-xl overflow-hidden shadow-2xl bg-bg-500 max-h-[90dvh] sm:max-h-[85dvh]">

          <!-- Le header -->
          <div
            class="flex items-center justify-between px-4 sm:px-6 py-3 sm:py-4 shrink-0"
            :class="props.headerShade === 'danger' ? 'bg-danger-600' : props.headerShade === 'accent' ? 'bg-accent-600' : 'bg-accent-500'"
          >
            <div class="text-white text-sm sm:text-xl leading-snug min-w-0 truncate">
              <slot name="header" />
            </div>
            <Button
              variant="ghost"
              shade="neutral"
              class="text-white/80 hover:text-white hover:bg-white/10 p-0 w-8 h-8 flex items-center justify-center"
              aria-label="Fermer la modale"
              @click="handleClose"
            >
              <i class="fa-solid fa-xmark text-xl" />
            </Button>
          </div>

          <!-- Le body -->
          <div class="flex-1 overflow-y-auto px-4 sm:px-6 py-4 sm:py-5 bg-bg-500">
            <slot name="body" />
          </div>

          <!-- Le footer -->
          <div v-if="$slots['footer-start'] || $slots['footer-end']" class="flex flex-col-reverse sm:flex-row items-stretch sm:items-center gap-2 sm:gap-3 px-4 sm:px-6 py-3 sm:py-4 shrink-0">
            <div class="flex items-center gap-2 shrink-0">
              <slot name="footer-start" />
            </div>
            <div class="flex items-center gap-2 shrink-0 sm:ml-auto">
              <slot name="footer-end" />
            </div>
          </div>

        </div>
      </div>
    </Transition>
  </Teleport>
</template>

<style scoped>
.modal-enter-active,
.modal-leave-active {
  transition: opacity 0.2s ease;
}

.modal-enter-active .modal-panel,
.modal-leave-active .modal-panel {
  transition: transform 0.2s ease, opacity 0.2s ease;
}

.modal-enter-from,
.modal-leave-to {
  opacity: 0;
}

.modal-enter-from .modal-panel {
  transform: scale(0.95) translateY(-8px);
  opacity: 0;
}

.modal-leave-to .modal-panel {
  transform: scale(0.95) translateY(-8px);
  opacity: 0;
}
</style>
