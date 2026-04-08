<script setup lang="ts">
import { ref, computed } from 'vue'
import InputText from '@/presentation/components/forms/InputText.vue'
import ConversationItem from '@/presentation/components/cards/ConversationItem.vue'
import type { ConversationPreview } from '@/domain/entities/ConversationPreview'

const emit = defineEmits<{
  select: [conversationId: number]
}>()

const props = withDefaults(
  defineProps<{
    conversations: ConversationPreview[]
    selectedId: number
    loading?: boolean
    mobileHidden?: boolean
  }>(),
  {
    loading: false,
    mobileHidden: false,
  },
)

const searchQuery = ref('')

const filteredConversations = computed(() => {
  const query = searchQuery.value.toLowerCase().trim()
  if (!query) return props.conversations
  return props.conversations.filter(
    (c) => c.userName.toLowerCase().includes(query) || c.listingTitle.toLowerCase().includes(query),
  )
})
</script>

<template>
  <aside class="contents">
    <!-- Header -->
    <div
      class="col-start-1 row-start-1 items-center border-b border-gray-200 p-4 md:border-r"
      :class="mobileHidden ? 'hidden md:flex' : 'flex'"
    >
      <InputText
        v-model="searchQuery"
        placeholder="Rechercher..."
        icon-start="fas fa-magnifying-glass"
      />
    </div>

    <div
      class="col-start-1 row-start-2 flex-col divide-y divide-gray-100 overflow-y-auto md:border-r md:border-gray-200"
      :class="mobileHidden ? 'hidden md:flex' : 'flex'"
    >
      <!-- Loading -->
      <div v-if="loading" class="flex items-center justify-center py-12">
        <i class="fas fa-spinner fa-spin text-xl text-text-lighter" />
      </div>

      <!-- Vide -->
      <div
        v-else-if="filteredConversations.length === 0"
        class="flex items-center justify-center py-12"
      >
        <p class="text-sm text-text-light">Aucune conversation</p>
      </div>

      <!-- Liste -->
      <template v-else>
        <ConversationItem
          v-for="conv in filteredConversations"
          :key="conv.id"
          :conversation="conv"
          :with-border="conv.hasUnread || selectedId === conv.id"
          :class="selectedId === conv.id ? 'bg-white' : ''"
          @click="emit('select', $event)"
        />
      </template>
    </div>
  </aside>
</template>
