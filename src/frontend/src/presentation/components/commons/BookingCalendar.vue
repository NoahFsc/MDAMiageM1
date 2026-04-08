<script setup lang="ts">
import { ref, computed, watch } from 'vue'
import Button from '@/presentation/components/commons/Button.vue'

const props = withDefaults(
  defineProps<{
    disabledDates?: string[]
    selectedDates?: string[]
    range?: boolean
    mode?: 'select' | 'available'
    maxDate?: string
  }>(),
  {
    disabledDates: () => [],
    selectedDates: () => [],
    range: false,
    mode: 'select',
    maxDate: undefined,
  },
)

const emit = defineEmits<{
  select: [date: string, selected: boolean]
  selectRange: [dates: string[]]
  'update:availableDates': [dates: string[]]
  rangeUnavailable: []
}>()

const rangeStart = ref<string | null>(null)
const rangeHasUnavailable = ref(false)

const DAYS = ['L', 'M', 'M', 'J', 'V', 'S', 'D'] as const
const MONTHS = [
  'Janvier',
  'Février',
  'Mars',
  'Avril',
  'Mai',
  'Juin',
  'Juillet',
  'Août',
  'Septembre',
  'Octobre',
  'Novembre',
  'Décembre',
] as const

const FIXED_ROWS = 6

const today = new Date()
const todayStr = formatDate(today.getFullYear(), today.getMonth(), today.getDate())
const currentMonth = ref(today.getMonth())
const currentYear = ref(today.getFullYear())

const title = computed(() => `${MONTHS[currentMonth.value]} ${currentYear.value}`)

const canGoPrev = computed(() => {
  return currentYear.value > today.getFullYear() || currentMonth.value > today.getMonth()
})

const canGoNext = computed(() => {
  if (!props.maxDate) return true
  const max = new Date(props.maxDate)
  return (
    currentYear.value < max.getFullYear() ||
    (currentYear.value === max.getFullYear() && currentMonth.value < max.getMonth())
  )
})

interface CalendarDay {
  day: number
  outOfScope: boolean
  disabled: boolean
  selected: boolean
  dateStr: string
}

const calendarDays = computed<CalendarDay[]>(() => {
  const year = currentYear.value
  const month = currentMonth.value

  const firstDay = new Date(year, month, 1)
  const startOffset = (firstDay.getDay() + 6) % 7

  const daysInMonth = new Date(year, month + 1, 0).getDate()
  const daysInPrevMonth = new Date(year, month, 0).getDate()

  const days: CalendarDay[] = []

  for (let i = startOffset - 1; i >= 0; i--) {
    const day = daysInPrevMonth - i
    const prevMonth = month === 0 ? 11 : month - 1
    const prevYear = month === 0 ? year - 1 : year
    const dateStr = formatDate(prevYear, prevMonth, day)
    days.push({ day, outOfScope: true, disabled: dateStr < todayStr, selected: false, dateStr })
  }

  for (let day = 1; day <= daysInMonth; day++) {
    const dateStr = formatDate(year, month, day)
    days.push({
      day,
      outOfScope: false,
      disabled: dateStr < todayStr || props.disabledDates.includes(dateStr),
      selected: props.selectedDates.includes(dateStr),
      dateStr,
    })
  }

  const totalCells = FIXED_ROWS * 7
  const remaining = totalCells - days.length
  const nextMonth = month === 11 ? 0 : month + 1
  const nextYear = month === 11 ? year + 1 : year
  for (let day = 1; day <= remaining; day++) {
    const dateStr = formatDate(nextYear, nextMonth, day)
    days.push({ day, outOfScope: true, disabled: dateStr < todayStr, selected: false, dateStr })
  }

  return days
})

function formatDate(year: number, month: number, day: number): string {
  const monthStr = String(month + 1).padStart(2, '0')
  const dayStr = String(day).padStart(2, '0')
  return `${year}-${monthStr}-${dayStr}`
}

const availableDates = computed<string[]>(() => {
  if (props.mode !== 'available' || !props.maxDate) return []

  const dates: string[] = []
  const cursor = new Date(today.getFullYear(), today.getMonth(), today.getDate())
  const end = new Date(props.maxDate)

  while (cursor <= end) {
    const dateStr = formatDate(cursor.getFullYear(), cursor.getMonth(), cursor.getDate())
    if (!props.disabledDates.includes(dateStr) && !props.selectedDates.includes(dateStr)) {
      dates.push(dateStr)
    }
    cursor.setDate(cursor.getDate() + 1)
  }

  return dates
})

watch(
  availableDates,
  (dates) => {
    emit('update:availableDates', dates)
  },
  { immediate: true },
)

function getAdjacentDate(dateStr: string, offset: number): string {
  const date = new Date(dateStr)
  date.setDate(date.getDate() + offset)
  return formatDate(date.getFullYear(), date.getMonth(), date.getDate())
}

function isSelectedDate(dateStr: string): boolean {
  return props.selectedDates.includes(dateStr)
}

const CLICKABLE = 'text-text-darker cursor-pointer hover:bg-accent-600/10 hover:rounded-full'

function cellClasses(cell: CalendarDay): string {
  if (cell.outOfScope) return 'text-text-placeholder cursor-default'
  if (cell.disabled) return 'text-text-placeholder line-through cursor-not-allowed'

  const isBarred = props.mode === 'available' && cell.selected
  const isFilled = props.mode === 'select' && cell.selected

  if (isFilled) return 'bg-accent-600 text-white cursor-pointer'
  if (isBarred) return 'text-text-placeholder line-through cursor-pointer hover:text-text-dark'
  return CLICKABLE
}

function selectionShape(cell: CalendarDay) {
  if (props.mode === 'available' || !cell.selected || cell.outOfScope) return 'rounded-full'
  const prevSelected = isSelectedDate(getAdjacentDate(cell.dateStr, -1))
  const nextSelected = isSelectedDate(getAdjacentDate(cell.dateStr, 1))
  if (prevSelected && nextSelected) return 'rounded-none'
  if (prevSelected) return 'rounded-l-none rounded-r-full'
  if (nextSelected) return 'rounded-r-none rounded-l-full'
  return 'rounded-full'
}

function buildRange(start: string, end: string): string[] {
  const dates: string[] = []
  const cursor = new Date(start)
  const endDate = new Date(end)
  if (cursor > endDate) return buildRange(end, start)
  let hasUnavailable = false
  while (cursor <= endDate) {
    const dateStr = formatDate(cursor.getFullYear(), cursor.getMonth(), cursor.getDate())
    if (props.disabledDates.includes(dateStr)) {
      hasUnavailable = true
    } else {
      dates.push(dateStr)
    }
    cursor.setDate(cursor.getDate() + 1)
  }
  if (hasUnavailable) {
    rangeHasUnavailable.value = true
    emit('rangeUnavailable')
    return []
  }
  rangeHasUnavailable.value = false
  return dates
}

function onDayClick(cell: CalendarDay) {
  if (cell.outOfScope || cell.disabled) return

  if (!props.range) {
    emit('select', cell.dateStr, !cell.selected)
    return
  }

  if (!rangeStart.value) {
    rangeStart.value = cell.dateStr
    rangeHasUnavailable.value = false
    emit('selectRange', [cell.dateStr])
  } else {
    const dates = buildRange(rangeStart.value, cell.dateStr)
    rangeStart.value = null
    if (dates.length > 0) {
      emit('selectRange', dates)
    }
  }
}

function prevMonth() {
  if (!canGoPrev.value) return
  if (currentMonth.value === 0) {
    currentMonth.value = 11
    currentYear.value--
  } else {
    currentMonth.value--
  }
}

function nextMonth() {
  if (!canGoNext.value) return
  if (currentMonth.value === 11) {
    currentMonth.value = 0
    currentYear.value++
  } else {
    currentMonth.value++
  }
}
</script>

<template>
  <div class="p-3 border border-gray-100 rounded-2xl bg-white">
    <div class="flex items-center justify-between mb-6">
      <h3 class="text-sm font-semibold text-text-darker">{{ title }}</h3>
      <div class="flex items-center gap-4">
        <Button
          variant="ghost"
          shade="neutral"
          :disabled="!canGoPrev"
          class="p-1 rounded-full"
          @click="prevMonth"
        >
          <i class="fa-solid fa-chevron-left text-xs" />
        </Button>
        <Button
          variant="ghost"
          shade="neutral"
          :disabled="!canGoNext"
          class="p-1 rounded-full"
          @click="nextMonth"
        >
          <i class="fa-solid fa-chevron-right text-xs" />
        </Button>
      </div>
    </div>

    <div class="grid grid-cols-7 mb-2">
      <span
        v-for="(day, i) in DAYS"
        :key="i"
        class="text-center text-xs font-medium text-text-placeholder"
      >
        {{ day }}
      </span>
    </div>

    <div class="grid grid-cols-7">
      <span
        v-for="(cell, i) in calendarDays"
        :key="i"
        class="flex items-center justify-center h-10 select-none transition-colors"
        :class="[selectionShape(cell), cellClasses(cell)]"
        @click="onDayClick(cell)"
      >
        {{ cell.day }}
      </span>
    </div>
  </div>
</template>
