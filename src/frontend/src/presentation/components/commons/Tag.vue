<template>
    <span :class="spanClass">
        <slot />
    </span>
</template>

<script setup lang="ts">
import { computed } from 'vue';
import { cva, type VariantProps } from 'class-variance-authority';
import { cn } from '@/utils/cn';

const spanVariants = cva(
    'inline-flex items-center px-2.5 py-1 text-xs font-bold rounded-full',
    {
        variants: {
            shade: {
                primary: '',
                accent: '',
                danger: '',
                success: '',
                neutral: '',
                transparent: '',
            }
        },
        compoundVariants: [
            // Primary
            { shade: 'primary', class: 'bg-primary-400 text-text-darker' },
            // Accent
            { shade: 'accent', class: 'bg-accent-400 text-white' },
            // Danger
            { shade: 'danger', class: 'bg-danger-400 text-text-darker' },
            // Success
            { shade: 'success', class: 'bg-success-400 text-text-darker' },
            // Neutral
            { shade: 'neutral', class: 'bg-text-lighter text-white' },
            // Transparent
            { shade: 'transparent', class: 'bg-accent-10 text-accent-500' },
        ],
        defaultVariants: {
            shade: 'accent'
        }
    }
);

type SpanVariants = VariantProps<typeof spanVariants>;

const props = withDefaults(defineProps<{
    shade: SpanVariants['shade'];
    class?: string;
}>(), {
    class: '',
});

const spanClass = computed(() => {
    return cn(spanVariants({ shade: props.shade }), props.class);
});
</script>
