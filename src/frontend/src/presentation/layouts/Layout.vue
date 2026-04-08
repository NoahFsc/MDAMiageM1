<script setup lang="ts">
import Navbar from '../components/navigation/Navbar.vue'
import Footer from '../components/commons/Footer.vue'
</script>

<template>
  <div class="flex flex-col bg-bg-500">
    <main class="min-h-screen">
      <Navbar />
      <div class="mx-auto max-w-7xl">
        <RouterView />
      </div>
    </main>
    <Footer />
  </div>
</template>
