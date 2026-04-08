<script setup lang="ts">
import AuthLayout from '@/presentation/layouts/AuthLayout.vue'
import ResetPasswordForm from '@/presentation/components/forms/ResetPasswordForm.vue'
</script>

<template>
  <AuthLayout>
    <div class="flex flex-col gap-2">
      <h1 class="text-4xl font-bold text-accent-600 leading-tight">Définir un nouveau mot de passe</h1>
      <p class="text-text-lighter">Votre mot de passe doit faire au minimum 8 caractères.</p>
    </div>
    <ResetPasswordForm />
  </AuthLayout>
</template>
