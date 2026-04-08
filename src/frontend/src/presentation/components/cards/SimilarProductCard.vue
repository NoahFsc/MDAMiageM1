<template>
    <RouterLink :to="`${link}`" class="w-full bg-white rounded-2xl shadow-[0_1px_2px_0_rgba(0,0,0,0.05)] hover:shadow-[0_4px_6px_0_rgba(0,0,0,0.1)] transition-shadow duration-300 focus:outline-none flex flex-col">        
        <!-- Image du produit avec tag superposé -->
        <div class="relative flex items-center justify-center">
            <img v-if="productImageUrl" :src="productImageUrl" :alt="title" class="w-full h-32 object-cover rounded-t-2xl" loading="lazy" />
            <div v-else class="w-full h-32 bg-gray-100 rounded-t-2xl flex items-center justify-center">
                <i :class="`fa-regular fa-cube text-4xl text-text-light`"></i>
            </div>
        </div>
        
        <div class="py-4">
            <!-- Titre -->
            <h3 class="mx-4 mb-1 text-xl font-semibold text-text-darker line-clamp-1">
                {{ title }}
            </h3>
            
            <!-- localisation -->
            <p class="mx-4 mb-3 text-text-lighter text-sm">
                {{ distance }} • {{ district }}
            </p>
            
            <!-- Footer avec Tag et icon -->
            <div class="mx-4 my-2 flex items-center justify-between">
                <div class="flex items-center gap-2">
                    <Tag shade="transparent" >{{ status }}</Tag>
                </div>
                <i class="text-accent-500 fa-solid fa-arrow-right"></i>
            </div>
        </div>
    </RouterLink>
</template>

<script setup lang="ts">
import { RouterLink } from 'vue-router';
import Tag from '@/presentation/components/commons/Tag.vue';

withDefaults(defineProps<{
    link: string;
    title: string;
    productImageUrl: string;
    status: string;
    distance: string;
    district: string;
}>(), {});
</script>