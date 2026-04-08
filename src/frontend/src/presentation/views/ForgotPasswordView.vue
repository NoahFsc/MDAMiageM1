<script setup lang="ts">
import AuthLayout from '@/presentation/layouts/AuthLayout.vue'
import ForgotPasswordForm from '@/presentation/components/forms/ForgotPasswordForm.vue'
</script>

<template>
  <AuthLayout>
    <div class="flex flex-col gap-2">
      <h1 class="text-4xl font-bold text-accent-600 leading-tight">Vous avez oublié votre mot de passe ?</h1>
      <p class="text-text-lighter">Pas de problème, nous vous enverrons les instructions par email.</p>
    </div>
    <ForgotPasswordForm />
  </AuthLayout>
</template>
