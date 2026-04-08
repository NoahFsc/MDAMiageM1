<template>
  <div ref="dropdownRef" class="relative inline-block">
    <div @click="toggle">
      <slot name="trigger" />
    </div>

    <Transition
      enter-active-class="transition duration-200 ease-out"
      enter-from-class="opacity-0 scale-95 -translate-y-1"
      enter-to-class="opacity-100 scale-100 translate-y-0"
      leave-active-class="transition duration-150 ease-in"
      leave-from-class="opacity-100 scale-100 translate-y-0"
      leave-to-class="opacity-0 scale-95 -translate-y-1"
    >
      <ul
        v-if="isOpen"
        :class="
          cn(
            'absolute z-50 min-w-48 overflow-hidden rounded-xl bg-white shadow-lg ring-1 ring-text-disabled',
            alignClass,
          )
        "
        :style="{ marginTop: `${props.offset}px` }"
        role="menu"
      >
        <li v-for="(item, index) in items" :key="index">
          <component
            :is="item.to ? 'RouterLink' : 'button'"
            :to="item.to"
            :class="
              cn(
                'flex w-full items-center gap-3 px-5 py-3 text-sm font-medium transition-colors cursor-pointer duration-150',
                item.variant === 'danger'
                  ? 'text-danger-500 hover:bg-danger-500/5'
                  : 'text-text-darker hover:bg-bg-500',
              )
            "
            role="menuitem"
            @click="handleItemClick(item)"
          >
            <i v-if="item.icon" :class="cn(item.icon, 'w-5 text-center text-base')" />
            <span>{{ item.label }}</span>
          </component>
        </li>
      </ul>
    </Transition>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted, onBeforeUnmount } from 'vue'
import { cn } from '@/utils/cn'

export interface DropdownItem {
  label: string
  icon?: string
  to?: string
  variant?: 'default' | 'danger'
  action?: () => void
}

const props = withDefaults(
  defineProps<{
    items: DropdownItem[]
    align?: 'left' | 'right'
    offset?: number
  }>(),
  {
    align: 'right',
    offset: 8,
  },
)

const isOpen = ref(false)
const dropdownRef = ref<HTMLElement | null>(null)

const alignClass = computed(() => (props.align === 'left' ? 'left-0' : 'right-0'))

function toggle() {
  isOpen.value = !isOpen.value
}

function close() {
  isOpen.value = false
}

function handleItemClick(item: DropdownItem) {
  item.action?.()
  close()
}

function onClickOutside(event: MouseEvent) {
  if (dropdownRef.value && !dropdownRef.value.contains(event.target as Node)) {
    close()
  }
}

onMounted(() => document.addEventListener('click', onClickOutside))
onBeforeUnmount(() => document.removeEventListener('click', onClickOutside))

defineExpose({ close })
</script>
