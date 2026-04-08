# Documentation des Composants de Navigation

## Navbar

Barre de navigation principale avec version desktop/mobile et menu burger.

### Import

```typescript
import Navbar from '@/presentation/components/navigation/Navbar.vue'
```

### Exemple simple

```vue
<Navbar />
```

### Props

- Aucune prop.

### Comportement d'authentification

- Le composant lit `authStore.isAuthenticated` pour afficher soit la zone profil, soit le bouton "Se connecter".
- Le nom affiché dans la zone profil provient de `authStore.user?.username`.

### Responsive

- **Mobile (< 1400px)** : logo + bouton burger
- **Desktop (>= 1400px)** : navigation complète + actions utilisateur

---

## BurgerMenu

Menu latéral mobile affiché depuis la navbar.

### Import

```typescript
import BurgerMenu from '@/presentation/components/navigation/BurgerMenu.vue'
```

### Props

| Prop | Type | Défaut | Description |
|------|------|--------|-------------|
| `isOpen` | `boolean` | - | Ouvre/ferme le menu (requis) |

### Événements

| Événement | Payload | Description |
|----------|---------|-------------|
| `close` | - | Émis pour demander la fermeture du menu |

### Actions intégrées

- Déposer une annonce → route `/depot`
- Se connecter (si `authStore.isAuthenticated === false`) → route `/login`
- Carte profil (si `authStore.isAuthenticated === true`) → route `/profil`

---

## NavLink

Lien de navigation avec style actif selon la route courante.

### Import

```typescript
import NavLink from '@/presentation/components/navigation/NavLink.vue'
```

### Exemple

```vue
<NavLink to="/catalog">Catalogue</NavLink>
```

### Props

| Prop | Type | Défaut | Description |
|------|------|--------|-------------|
| `to` | `string` | - | Route cible (requis) |

### Comportement

- Ajoute automatiquement un style souligné quand le lien est actif (`$route.path === to`)
- Applique un style hover pour les liens non actifs
