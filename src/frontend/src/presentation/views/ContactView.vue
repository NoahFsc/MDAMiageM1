<script setup lang="ts">
import ContactLayout from '@/presentation/layouts/ContactLayout.vue'
import ContactForm from '@/presentation/components/forms/ContactForm.vue'
</script>

<template>
  <ContactLayout>
    <div class="flex flex-col gap-1">
      <h1 class="text-2xl font-bold text-accent-600">Envoyez-nous un message</h1>
      <p class="text-text-light">Remplissez le formulaire ci-dessous et nous vous répondrons dans les plus brefs délais.</p>
    </div>
    <ContactForm />
  </ContactLayout>
</template>
