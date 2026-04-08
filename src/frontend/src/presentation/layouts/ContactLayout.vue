<script setup lang="ts">
import DecorCircle from '@/presentation/components/commons/DecorCircle.vue'
import IconFeature from '@/presentation/components/commons/IconFeature.vue'

const contactInfo = [
  { icon: 'fas fa-envelope', text: 'contact@maindanslamiens.fr' },
  { icon: 'fas fa-location-dot', text: "Hôtel de Ville, Place de l'Hôtel de ville, 80000 Amiens" },
  { icon: 'fas fa-clock', text: 'Lun - Ven : 09h00 - 18h00' },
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
        <h2 class="text-3xl font-bold text-accent-600">Besoin d'aide ou d'informations ?</h2>
        <p class="text-text-light">
          L'équipe de Main dans l'Amiens est là pour vous accompagner. Que ce soit pour un souci
          technique ou une suggestion pour améliorer la vie de quartier.
        </p>

        <div class="flex flex-col gap-2 mt-2">
          <IconFeature
            v-for="info in contactInfo"
            :key="info.icon"
            :icon="info.icon"
            :text="info.text"
          />
        </div>
      </div>
    </section>

    <!-- Panneau droit -->
    <section class="flex flex-col gap-3 w-full lg:w-1/2 bg-white p-6 rounded-lg border border-gray-200">
      <slot />
    </section>
  </div>
</template>
