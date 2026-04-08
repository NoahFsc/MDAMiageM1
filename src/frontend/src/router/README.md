# Router — Layout avec ou sans Navbar / Footer

Le fichier `index.ts` utilise le composant `Layout.vue` pour afficher automatiquement la **Navbar** et le **Footer** sur les pages concernées.

## Avec Navbar et Footer

Placer la route en tant qu'**enfant** de `Layout` :

```ts
{
  path: '/',
  component: Layout,
  children: [
    {
      path: 'ma-page',
      name: 'ma-page',
      component: () => import('@/presentation/views/MaPageView.vue'),
    },
  ],
}
```

La Navbar et le Footer seront affichés automatiquement autour du contenu de la page.

## Sans Navbar ni Footer

Placer la route **à la racine** du tableau `routes`, en dehors de `Layout` :

```ts
{
  path: '/plein-ecran',
  name: 'plein-ecran',
  component: () => import('@/presentation/views/PleinEcranView.vue'),
}
```

La page s'affichera sans Navbar ni Footer.

## Exemple complet

```ts
import Layout from '@/presentation/views/Layout.vue'

const router = createRouter({
  routes: [
    // Pages AVEC Navbar + Footer
    {
      path: '/',
      component: Layout,
      children: [
        { path: '', name: 'home', component: () => import('@/presentation/views/HomeView.vue') },
        { path: 'catalog', name: 'catalog', component: () => import('@/presentation/views/CatalogueView.vue') },
      ],
    },
    // Pages SANS Navbar ni Footer
    {
      path: '/login',
      name: 'login',
      component: () => import('@/presentation/views/LoginView.vue'),
    },
  ],
})
```
