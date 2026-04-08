<script setup lang="ts">

interface Props {
  steps: string[];
  currentStep?: number;
}

const props = withDefaults(defineProps<Props>(), {
  currentStep: 0,
});

const emit = defineEmits<{
  'update:currentStep': [step: number];
}>();

const isStepClickable = (index: number) => {
  return index < props.currentStep;
};

const handleStepClick = (index: number) => {
  if (isStepClickable(index)) {
    emit('update:currentStep', index);
  }
};
</script>

<template>
  <div class="w-full px-2 sm:px-4 py-4 sm:py-8">
    <div class="flex items-center justify-between w-full">
      <div
        v-for="(step, index) in steps"
        :key="index"
        class="flex items-center"
        :class="index < steps.length - 1 ? 'flex-1' : 'flex-none'"
      >
        <!-- Cercle et icon -->
        <div class="flex flex-col items-center gap-1 sm:gap-2 w-12">
          <a
            href="#"
            class="size-8 sm:size-12 rounded-full flex items-center justify-center font-semibold text-sm sm:text-xl transition-all duration-300"
            :class="{
              'bg-primary-500 text-white ring-2 sm:ring-4 ring-text-lighter/20': index === currentStep,
              'bg-accent-500 text-white ring-2 sm:ring-4 ring-text-lighter/20 cursor-pointer hover:scale-105': index < currentStep,
              'bg-text-placeholder text-text-lighter cursor-not-allowed': index > currentStep,
            }"
            @click.prevent="handleStepClick(index)"
          >
            <i v-if="index < currentStep" class="fa-solid fa-check text-xs sm:text-2xl"></i>
            <span v-else>{{ index + 1 }}</span>
          </a>

          <!-- label -->
          <div
            class="text-center transition-colors duration-300 text-xs sm:text-sm sm:whitespace-nowrap"
            :class="{
              'text-text-dark font-bold': index === currentStep,
              'text-accent-500 font-medium': index < currentStep,
              'text-text-lighter font-medium': index > currentStep,
            }"
          >
            {{ step }}
          </div>
        </div>

        <!-- Connecteur line -->
        <div
          v-if="index < steps.length - 1"
          class="flex-1 h-0.5 sm:h-1 mx-1 sm:mx-4 mb-5 sm:mb-8 transition-all duration-300"
          :class="{
            'bg-accent-500': index < currentStep,
            'bg-text-placeholder': index >= currentStep,
          }"
        ></div>
      </div>
    </div>
  </div>
</template>
