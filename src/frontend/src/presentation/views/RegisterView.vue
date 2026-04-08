<script setup lang="ts">
import AuthLayout from '@/presentation/layouts/AuthLayout.vue'
import RegisterForm from '@/presentation/components/forms/RegisterForm.vue'
</script>

<template>
  <AuthLayout>
    <div class="flex flex-col gap-2">
      <h1 class="text-4xl font-bold text-accent-600 leading-tight">Créer un compte</h1>
      <p class="text-text-lighter">
        Vous avez déjà un compte ?
        <RouterLink to="/login" class="text-accent-600 underline underline-offset-2 hover:text-accent-500 transition-colors">Se connecter</RouterLink>
      </p>
    </div>
    <RegisterForm />
  </AuthLayout>
</template>
