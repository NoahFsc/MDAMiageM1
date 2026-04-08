# Documentation des Views

## Vue d'ensemble

Le dossier `views` contient les pages de l'application et le composant de layout global.

## Layout

`Layout.vue` est le conteneur de page principal. Il centralise la structure commune :

- `<main class="min-h-screen bg-bg-500">` contenant la navbar et le contenu de page
- Footer en bas, en dehors de `main`

### Structure actuelle

```vue
<main class="min-h-screen bg-bg-500">
  <Navbar />
  <slot />
</main>
<Footer />
```

### Exemple d'utilisation dans une page

```vue
<script setup lang="ts">
import Layout from '@/presentation/views/Layout.vue'
</script>

<template>
  <Layout>
    <!-- Contenu spécifique de la page -->
  </Layout>
</template>
```

## Views existantes

- `HomeView.vue` : page d'accueil (utilise `Layout`)
- `NotFoundView.vue` : page 404
- `Layout.vue` : squelette global des pages

## Recommandation de structure

Pour toute nouvelle page publique, encapsuler le contenu dans `Layout` :

```vue
<Layout>
  <!-- votre contenu -->
</Layout>
```

Si une page doit avoir une mise en page différente (ex: authentification plein écran), ne pas utiliser `Layout` et définir sa structure dédiée.
