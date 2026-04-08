<script setup lang="ts">
import DecorCircle from '@/presentation/components/commons/DecorCircle.vue'
import IconFeature from '@/presentation/components/commons/IconFeature.vue'

const features = [
  { icon: 'fas fa-toolbox', text: 'Prêtez et empruntez du matériel' },
  { icon: 'fas fa-graduation-cap', text: 'Échangez des compétences et des savoirs' },
  { icon: 'fas fa-hand-holding-heart', text: 'Participez à la vie de votre quartier' },
]
</script>

<template>
  <div class="w-full max-w-7xl mx-auto flex gap-32 py-12 px-6 lg:px-0">
    <!-- Panneau gauche -->
    <section class="hidden lg:flex lg:flex-col lg:w-1/2 gap-8">
      <div class="relative max-w-lg">
        <DecorCircle size="lg" shade="beige" class="-top-10 -left-4 opacity-20" />
        <DecorCircle size="md" shade="gray" class="-bottom-8 -right-5 opacity-15" />
        <img
          src="@/assets/images/Amiens.webp"
          alt="Vue de la ville d'Amiens"
          class="relative w-full aspect-4/3 rounded-3xl border-4 border-white object-cover"
        />
      </div>

      <div class="flex flex-col gap-3">
        <h2 class="text-[32px] font-bold text-accent-600">
          Rejoignez votre communauté de voisins à Amiens
        </h2>

        <div class="flex flex-col gap-2">
          <IconFeature
            v-for="feature in features"
            :key="feature.icon"
            :icon="feature.icon"
            :text="feature.text"
          />
        </div>
      </div>
    </section>

    <!-- Panneau droit -->
    <section class="flex flex-col gap-5 w-full lg:w-1/2">
      <slot />
    </section>
  </div>
</template>
