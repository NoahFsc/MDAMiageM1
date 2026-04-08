<script setup lang="ts">
import AuthLayout from '@/presentation/layouts/AuthLayout.vue'
import RegisterCompleteForm from '@/presentation/components/forms/RegisterCompleteForm.vue'
</script>

<template>
  <AuthLayout>
    <div class="flex flex-col gap-2">
      <h1 class="text-4xl font-bold text-accent-600 leading-tight">Compléter vos informations</h1>
      <p class="text-text-lighter">Il ne nous manque que quelques informations complémentaires pour valider votre profil.</p>
    </div>
    <RegisterCompleteForm />
  </AuthLayout>
</template>
