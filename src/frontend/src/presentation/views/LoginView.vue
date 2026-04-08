<script setup lang="ts">
import AuthLayout from '@/presentation/layouts/AuthLayout.vue'
import LoginForm from '@/presentation/components/forms/LoginForm.vue'
</script>

<template>
  <AuthLayout>
    <div class="flex flex-col gap-2">
      <h1 class="text-4xl font-bold text-accent-600 leading-tight">Connexion</h1>
      <p class="text-text-lighter">
        Vous n'avez pas de compte ?
        <RouterLink to="/register" class="text-accent-600 underline underline-offset-2 hover:text-accent-500 transition-colors">S'inscrire</RouterLink>
      </p>
    </div>
    <LoginForm />
  </AuthLayout>
</template>
