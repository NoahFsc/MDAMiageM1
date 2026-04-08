<script setup lang="ts">
import { ref } from 'vue'
import Button from '@/presentation/components/commons/Button.vue'

const emit = defineEmits<{
  search: [query: string]
}>()

const query = ref('')

function submit() {
  emit('search', query.value)
}
</script>

<template>
  <form
    class="flex items-center bg-white rounded-full border border-gray-200 shadow-sm pl-4 pr-2 py-2 focus-within:ring-2 focus-within:ring-accent-500 transition-shadow h-16"
    @submit.prevent="submit"
  >
    <i class="fa-regular fa-magnifying-glass text-text-placeholder mr-3 shrink-0" />
    <input
      v-model="query"
      type="text"
      placeholder="Que recherchez-vous aujourd'hui ?"
      class="flex-1 min-w-0 text-text-dark placeholder:text-text-placeholder outline-none bg-transparent"
    />
    <Button variant="fill" shade="accent" as="button" class="shrink-0 rounded-full! h-full px-6 font-bold" @click="submit">
      Rechercher
    </Button>
  </form>
</template>
