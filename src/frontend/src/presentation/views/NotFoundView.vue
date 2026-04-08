<script setup lang="ts">
import { useRouter } from 'vue-router'
import Button from '@/presentation/components/commons/Button.vue'
import DecorCircle from '@/presentation/components/commons/DecorCircle.vue'

const router = useRouter()

const goBack = () => {
  if (window.history.length > 2) {
    router.back()
  } else {
    router.push('/')
  }
}
</script>

<template>
  <div class="relative w-full min-h-[calc(100vh-200px)] flex items-center justify-center py-12 px-4 sm:px-6 lg:px-8 overflow-hidden">
    <!-- Decoration circles -->
    <DecorCircle shade="beige" size="lg" class="top-10 left-10 opacity-30" />
    <DecorCircle shade="gray" size="md" class="top-32 right-20 opacity-20" />
    <DecorCircle shade="beige" size="md" class="bottom-20 left-1/4 opacity-25" />
    <DecorCircle shade="gray" size="lg" class="bottom-10 right-10 opacity-15" />

    <!-- Contenu principal -->
    <div class="relative max-w-2xl mx-auto text-center">

      <!-- Titre -->
      <h1 class="text-6xl sm:text-8xl font-bold text-accent-500 mb-4">404</h1>
      <h2 class="text-2xl sm:text-3xl font-semibold text-text-darker mb-4">
        Page introuvable
      </h2>

      <!-- Description -->
      <p class="text-lg text-text-light mb-8 max-w-md mx-auto">
        Oups ! La page que vous recherchez semble avoir disparu ou n'existe pas.
      </p>

      <!-- Boutons d'action -->
      <div class="flex flex-col sm:flex-row items-center justify-center gap-4">
        <Button variant="fill" shade="accent" @click="goBack">
          <i class="fa-regular fa-arrow-left mr-2"></i>
          Retour
        </Button>
        <RouterLink to="/">
          <Button variant="outline" shade="accent">
            <i class="fa-regular fa-house mr-2"></i>
            Revenir à l'accueil
          </Button>
        </RouterLink>
      </div>

      <!-- Message d'aide -->
      <div class="mt-12 pt-8 border-t border-text-lighter/20">
        <p class="text-sm text-text-light">
          Besoin d'aide ? 
          <a href="mailto:support@mda.fr" class="text-accent-500 hover:text-accent-600 font-medium transition-colors">
            Contactez notre support
          </a>
        </p>
      </div>
    </div>
  </div>
</template>

<style scoped></style>
