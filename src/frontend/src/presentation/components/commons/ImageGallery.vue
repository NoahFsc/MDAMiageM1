<script setup lang="ts">
import { ref, computed } from 'vue'
import type { ListingPhoto } from '@/domain/entities/Listing'
import Button from '@/presentation/components/commons/Button.vue'

const props = defineProps<{
  photos: ListingPhoto[]
}>()

const currentIndex = ref(0)

const currentPhoto = computed(() => {
  return props.photos[currentIndex.value] || { id: 0, url: '', index: 0 }
})

const selectPhoto = (index: number) => {
  currentIndex.value = index
}

const nextPhoto = () => {
  if (currentIndex.value < props.photos.length - 1) {
    currentIndex.value++
  }
}

const previousPhoto = () => {
  if (currentIndex.value > 0) {
    currentIndex.value--
  }
}
</script>

<template>
  <div class="w-full">
    <!-- Image principale -->
    <div class="relative w-full aspect-4/3 bg-bg-500 rounded-2xl overflow-hidden mb-4 group">
      <img
        v-if="photos.length > 0"
        :src="currentPhoto.url"
        :alt="`Photo ${currentIndex + 1}`"
        class="w-full h-full object-cover"
      />
      <div
        v-else
        class="w-full h-full flex items-center justify-center text-text-disabled"
      >
        <i class="fa-regular fa-image text-6xl"></i>
      </div>

      <!-- Compteur en bas à droite -->
      <div
        v-if="photos.length > 0"
        class="absolute bottom-4 right-4 bg-white/60 backdrop-blur-sm px-3 py-1.5 rounded-full text-sm font-medium inline-flex items-center gap-2"
      >
        <i class="fa-regular fa-image"></i>
        {{ currentIndex + 1 }}/{{ photos.length }}
      </div>

      <!-- Boutons de navigation - Override pour le style custom -->
      <template v-if="photos.length > 1">
        <Button
          variant="fill"
          shade="neutral"
          :disabled="currentIndex === 0"
          class="absolute! left-4 top-1/2 -translate-y-1/2 size-12! rounded-full! shadow-lg opacity-0! group-hover:opacity-100! disabled:group-hover:opacity-50! bg-white/60! hover:bg-white! text-text-darker! disabled:*:cursor-not-allowed"
          @click="previousPhoto"
        >
          <i class="fa-solid fa-chevron-left text-lg"></i>
        </Button>
        <Button
          variant="fill"
          shade="neutral"
          :disabled="currentIndex === photos.length - 1"
          class="absolute! right-4 top-1/2 -translate-y-1/2 size-12! rounded-full! shadow-lg opacity-0! group-hover:opacity-100! disabled:group-hover:opacity-50! bg-white/60! hover:bg-white! text-text-darker! disabled:*:cursor-not-allowed"
          @click="nextPhoto"
        >
          <i class="fa-solid fa-chevron-right text-lg"></i>
        </Button>
      </template>
    </div>

    <!-- Miniatures -->
    <div v-if="photos.length > 1" class="flex gap-2 p-2 overflow-x-auto pb-2 scrollbar-thin">
      <button
        v-for="(photo, index) in photos"
        :key="photo.id"
        class="relative shrink-0 w-32 aspect-video rounded-lg overflow-hidden transition-all"
        :class="{
          'ring-3 ring-accent-600': index === currentIndex,
          'opacity-60 hover:opacity-100': index !== currentIndex,
        }"
        @click="selectPhoto(index)"
      >
        <img :src="photo.url" :alt="`Miniature ${index + 1}`" class="w-full h-full object-cover" />
      </button>
    </div>
  </div>
</template>

<style scoped>
.scrollbar-thin::-webkit-scrollbar {
  height: 6px;
}

.scrollbar-thin::-webkit-scrollbar-track {
  background: transparent;
}

.scrollbar-thin::-webkit-scrollbar-thumb {
  background: #cbd5e0;
  border-radius: 3px;
}

.scrollbar-thin::-webkit-scrollbar-thumb:hover {
  background: #a0aec0;
}
</style>
