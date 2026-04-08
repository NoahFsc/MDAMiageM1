<template>
    <RouterLink :to="`${link}`" class="bg-white rounded-2xl p-6 gap-4 shadow-[0_1px_2px_0_rgba(0,0,0,0.05)] flex flex-col w-full">        
        
        <!-- Header avec user et time -->
        <div class="flex items-center gap-2">
            <div class="w-12 h-12 bg-accent-500 rounded-full flex items-center justify-center">
                <img v-if="userProfilePictureUrl" :src="userProfilePictureUrl" :alt="userName" class="w-full h-full object-cover rounded-full" loading="lazy" />
                <span v-else class="text-white text-lg">{{ userName.charAt(0).toUpperCase() }}</span>
            </div>
            <div class="flex flex-col">
                <span class="text-[16px] text-text-darker font-bold">{{ userName }}</span>
                <span class="self-start px-2 py-0.5 rounded-full bg-bg-500 text-xs text-text-light">{{ timeAgo }}</span>
            </div>
        </div>

        <!-- Note avec étoiles -->
        <div class="flex items-center gap-1">
            <i v-for="star in 5" :key="star" :class="getStarClass(star)" class="text-primary-400 text-lg"></i>
        </div>
        
        <!-- Review -->
        <p class="p-4 text-text-lighter text-sm bg-bg-500 rounded-2xl">
            {{ review }}
        </p>

    </RouterLink>
</template>

<script setup lang="ts">
const props = withDefaults(defineProps<{
    link: string;
    userProfilePictureUrl?: string;
    userName: string;
    timeAgo: string;
    rating: number;
    review: string;
}>(), {
    userProfilePictureUrl: undefined,
});

const getStarClass = (position: number): string => {
    const diff = props.rating - (position - 1);
    
    if (diff >= 1) {
        return 'fa-solid fa-star';
    } else if (diff >= 0.5) {
        return 'fa-solid fa-star-half-stroke';
    } else {
        return 'fa-regular fa-star';
    }
};
</script>