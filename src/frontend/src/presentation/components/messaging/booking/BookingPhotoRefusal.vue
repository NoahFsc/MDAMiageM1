<script setup lang="ts">
import Button from '@/presentation/components/commons/Button.vue'

defineProps<{ submitting: boolean }>()
defineEmits<{ retry: []; terminate: [] }>()
</script>

<template>
  <div class="flex flex-col gap-3 px-4 py-3">
    <div>
      <p class="text-sm font-medium text-text-darker">Action à prendre</p>
      <p class="mt-1 text-sm text-text-lighter">
        La prise de photos ne vous convient pas. Que souhaitez-vous faire ?
      </p>
    </div>
    <div class="flex gap-2">
      <Button variant="fill" shade="accent" class="flex-1" :disabled="submitting" @click="$emit('retry')">
        <i class="fa-regular fa-camera mr-1" />
        Recommencer
      </Button>
      <Button variant="outline" shade="danger" class="flex-1" :disabled="submitting" @click="$emit('terminate')">
        <i v-if="submitting" class="fas fa-spinner fa-spin mr-1" />
        <i v-else class="fa-solid fa-xmark mr-1" />
        Mettre fin
      </Button>
    </div>
  </div>
</template>
