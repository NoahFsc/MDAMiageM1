# Documentation des Composants Communs

## Button

Bouton polyvalent avec variantes de style et de couleur, construit avec `class-variance-authority`.

### Import

```typescript
import Button from '@/presentation/components/commons/Button.vue'
```

### Exemple simple

```vue
<Button variant="fill" shade="accent">
  Valider
</Button>
```

### Exemple avancé

```vue
<Button variant="outline" shade="primary" class="w-full mt-4" :disabled="isLoading">
  <i class="fas fa-save mr-2"></i>
  Sauvegarder
</Button>
```

### Toutes les combinaisons

```vue
<!-- Fill -->
<Button variant="fill" shade="primary">Primary</Button>
<Button variant="fill" shade="accent">Accent</Button>
<Button variant="fill" shade="danger">Danger</Button>
<Button variant="fill" shade="neutral">Neutral</Button>

<!-- Outline -->
<Button variant="outline" shade="primary">Primary</Button>
<Button variant="outline" shade="accent">Accent</Button>
<Button variant="outline" shade="danger">Danger</Button>
<Button variant="outline" shade="neutral">Neutral</Button>

<!-- Ghost -->
<Button variant="ghost" shade="primary">Primary</Button>
<Button variant="ghost" shade="accent">Accent</Button>
<Button variant="ghost" shade="danger">Danger</Button>
<Button variant="ghost" shade="neutral">Neutral</Button>

<!-- Select (arrondi) -->
<Button variant="select" shade="primary">Primary</Button>
<Button variant="select" shade="accent">Accent</Button>
<Button variant="select" shade="danger">Danger</Button>
<Button variant="select" shade="neutral">Neutral</Button>
```

### Props principales

| Prop      | Type                                             | Défaut     | Description                                      |
| --------- | ------------------------------------------------ | ---------- | ------------------------------------------------ |
| `variant` | `'fill' \| 'outline' \| 'ghost' \| 'select'`     | `'fill'`   | Style visuel du bouton                           |
| `shade`   | `'primary' \| 'accent' \| 'danger' \| 'neutral'` | `'accent'` | Couleur du bouton                                |
| `class`   | `string`                                         | `''`       | Classes CSS additionnelles (fusionnées via `cn`) |

### Événements

| Événement | Payload      | Description                                                                |
| --------- | ------------ | -------------------------------------------------------------------------- |
| `click`   | `MouseEvent` | Émis au clic sur le bouton. La propagation est stoppée (`.stop` modifier). |

```vue
<Button variant="fill" shade="accent" @click="handleClick">
  Valider
</Button>
```

### Slot

- **default** : Contenu du bouton (texte, icône, etc.)

### Variantes

| Variant   | Description                                                        |
| --------- | ------------------------------------------------------------------ |
| `fill`    | Fond coloré, texte blanc                                           |
| `outline` | Fond transparent, bordure colorée                                  |
| `ghost`   | Fond transparent, sans bordure                                     |
| `select`  | Comme `outline` mais avec `border-radius` arrondi (`rounded-full`) |

### États

- **Hover** : Changement de couleur de fond/bordure
- **Active** : Légère réduction d'échelle (`scale-95`)
- **Focus** : Anneau de focus (`ring-2`)
- **Disabled** : Opacité réduite, curseur `not-allowed`

**Note :** Le bouton utilise `class-variance-authority` pour combiner les variantes. Les classes passées via la prop `class` sont fusionnées intelligemment avec `cn` (basé sur `tailwind-merge`).

---

## Tag

Badge en forme de pill pour afficher un statut, une catégorie ou un label court.

### Import

```typescript
import Tag from '@/presentation/components/commons/Tag.vue'
```

### Exemple simple

```vue
<Tag shade="accent">Nouveau</Tag>
```

### Exemple avancé

```vue
<Tag shade="success" class="text-sm">
  <i class="fas fa-check mr-1"></i>
  Disponible
</Tag>
```

### Toutes les couleurs

```vue
<Tag shade="primary">Primary</Tag>
<Tag shade="accent">Accent</Tag>
<Tag shade="danger">Danger</Tag>
<Tag shade="success">Success</Tag>
<Tag shade="neutral">Neutral</Tag>
<Tag shade="transparent">Transparent</Tag>
```

### Props principales

| Prop    | Type                                                                           | Défaut     | Description                                      |
| ------- | ------------------------------------------------------------------------------ | ---------- | ------------------------------------------------ |
| `shade` | `'primary' \| 'accent' \| 'danger' \| 'success' \| 'neutral' \| 'transparent'` | `'accent'` | Couleur du tag                                   |
| `class` | `string`                                                                       | `''`       | Classes CSS additionnelles (fusionnées via `cn`) |

### Slot

- **default** : Contenu du tag (texte, icône, etc.)

### Couleurs

| Shade         | Fond              | Texte              |
| ------------- | ----------------- | ------------------ |
| `primary`     | `bg-primary-400`  | `text-text-darker` |
| `accent`      | `bg-accent-400`   | `text-white`       |
| `danger`      | `bg-danger-400`   | `text-text-darker` |
| `success`     | `bg-success-400`  | `text-text-darker` |
| `neutral`     | `bg-text-lighter` | `text-white`       |
| `transparent` | `bg-accent-10`    | `text-accent-500`  |

**Note :** Le tag s'affiche en `inline-flex` avec les styles `rounded-full`, `text-xs` et `font-bold` par défaut.

---

## Footer

Footer principal de l'application avec sections plateforme/légal, partenaire et copyright.

### Import

```typescript
import Footer from '@/presentation/components/commons/Footer.vue'
```

### Exemple simple

```vue
<Footer />
```

### Responsive

- **Mobile / tablette** : sections empilées verticalement et centrées
- **Desktop (`lg`)** : affichage en grille multi-colonnes et alignement gauche

### Dépendances

- Asset logo partenaire : `@/assets/logo-amiens.svg`

### Note

Le footer est conçu pour être utilisé dans `Layout.vue` afin d'être affiché automatiquement sur les pages publiques.

---

## Toast

Notification temporaire affichée en haut à droite de l'écran, avec icône, titre, description et barre de progression. Implémentation maison (sans `vue-toastification`).

> Le composant `Toast.vue` ne s'utilise **pas directement** dans les templates. Il est piloté par `ToastContainer.vue` (monté dans `App.vue`) et alimenté via le composable `useAppToast`.

### Import

```typescript
import { useAppToast } from '@/composables/useAppToast'
```

### Utilisation

```typescript
const toast = useAppToast()

// Toast de succès
toast.success('Enregistré !', 'Vos modifications ont bien été sauvegardées.')

// Toast d'erreur
toast.error('Erreur !', 'Une erreur est survenue, veuillez réessayer.')
```

### Architecture

- `useAppToast` (`@/composables/useAppToast`) expose `success(...)` et `error(...)`
- `addToast` (`@/stores/toastStore`) ajoute une notification réactive avec `id`, gère une limite de 5 toasts et supprime automatiquement après `duration`
- `ToastContainer.vue` affiche les toasts via `Teleport` vers `body` et `TransitionGroup`
- `App.vue` monte `ToastContainer` globalement

### Props du composant `Toast.vue`

| Prop          | Type                                       | Défaut      | Description                          |
| ------------- | ------------------------------------------ | ----------- | ------------------------------------ |
| `title`       | `string`                                   | —           | Titre affiché en gras                |
| `description` | `string`                                   | —           | Description affichée sous le titre   |
| `type`        | `'success' \| 'error'`                     | `'success'` | Détermine l'icône et la couleur      |
| `duration`    | `number`                                   | `3000`      | Durée d'affichage en millisecondes   |

### Types disponibles

| Type      | Icône        | Couleur de l'icône  | Couleur de la barre |
| --------- | ------------ | ------------------- | ------------------- |
| `success` | `fa-check`   | `text-success-500`  | `bg-success-400`    |
| `error`   | `fa-xmark`   | `text-danger-500`   | `bg-danger-400`     |

### Configuration globale

Le système est configuré en interne (pas de plugin à enregistrer dans `src/main.ts`) :

```typescript
const MAX_TOASTS = 5

// Extrait simplifié de `toastStore.ts`
addToast({ title, description, type, duration })
```

```vue
<!-- Extrait simplifié de `App.vue` -->
<ToastContainer />
```

### Animation

Les animations d'entrée/sortie sont définies localement dans `ToastContainer.vue` via `TransitionGroup` (`slideIn`, `slideOut`). Le toast **entre et sort par le haut**.

---

## Stepper

Indicateur de progression en étapes, avec connecteurs et navigation vers les étapes précédentes.

### Import

```typescript
import Stepper from '@/presentation/components/commons/Stepper.vue'
```

### Exemple simple

```vue
<Stepper
  :steps="['Informations', 'Adresse', 'Confirmation']"
  :current-step="1"
/>
```

### Exemple avec v-model

```vue
<script setup lang="ts">
import { ref } from 'vue'

const currentStep = ref(0)
const steps = ['Informations', 'Adresse', 'Paiement', 'Confirmation']
</script>

<template>
  <Stepper
    :steps="steps"
    :current-step="currentStep"
    @update:current-step="currentStep = $event"
  />
</template>
```

### Props

| Prop          | Type       | Défaut | Description                                   |
| ------------- | ---------- | ------ | --------------------------------------------- |
| `steps`       | `string[]` | —      | Liste des labels d'étapes (obligatoire)        |
| `currentStep` | `number`   | `0`    | Index de l'étape active (0-based)             |

### Événements

| Événement            | Payload  | Description                                                            |
| -------------------- | -------- | ---------------------------------------------------------------------- |
| `update:currentStep` | `number` | Émis quand l'utilisateur clique sur une étape précédente (déjà passée) |

### États visuels des étapes

| État         | Condition              | Style du cercle                          | Style du label          |
| ------------ | ---------------------- | ---------------------------------------- | ----------------------- |
| **Active**   | `index === currentStep`| Fond `primary-500`, anneau               | `text-text-dark` gras   |
| **Complétée**| `index < currentStep`  | Fond `accent-500`, icône `fa-check`, cliquable | `text-accent-500` medium |
| **À venir**  | `index > currentStep`  | Fond `text-placeholder`, curseur désactivé | `text-text-lighter`     |

### Connecteur

Une barre horizontale relie chaque étape. Elle est colorée en `accent-500` si l'étape de gauche est complétée, sinon en `text-placeholder`.

---

## BookingCalendar

Calendrier interactif de réservation avec sélection de dates, sélection par plage et gestion des dates désactivées. Les labels sont en français.

### Import

```typescript
import BookingCalendar from '@/presentation/components/commons/BookingCalendar.vue'
```

### Exemple simple — Sélection unitaire

```vue
<script setup lang="ts">
import { ref } from 'vue'

const selected = ref<string[]>([])

function onSelect(date: string, isSelected: boolean) {
  if (isSelected) {
    selected.value.push(date)
  } else {
    selected.value = selected.value.filter((d) => d !== date)
  }
}
</script>

<template>
  <BookingCalendar
    :selected-dates="selected"
    @select="onSelect"
  />
</template>
```

### Exemple avancé — Sélection par plage

```vue
<script setup lang="ts">
import { ref } from 'vue'

const selected = ref<string[]>([])
const disabled = ['2026-04-01', '2026-04-15']

function onRange(dates: string[]) {
  selected.value = dates
}
</script>

<template>
  <BookingCalendar
    :range="true"
    :selected-dates="selected"
    :disabled-dates="disabled"
    max-date="2026-06-30"
    @select-range="onRange"
  />
</template>
```

### Exemple — Mode « available »

En mode `available`, les dates sélectionnées apparaissent barrées (indisponibles) et le composant émet la liste des dates encore disponibles.

```vue
<script setup lang="ts">
import { ref } from 'vue'

const unavailable = ref<string[]>(['2026-04-10', '2026-04-11'])
const available = ref<string[]>([])

function toggleDate(date: string, isSelected: boolean) {
  if (isSelected) {
    unavailable.value.push(date)
  } else {
    unavailable.value = unavailable.value.filter((d) => d !== date)
  }
}
</script>

<template>
  <BookingCalendar
    mode="available"
    :selected-dates="unavailable"
    max-date="2026-06-30"
    v-model:available-dates="available"
    @select="toggleDate"
  />
</template>
```

### Props

| Prop            | Type                        | Défaut     | Description                                                                 |
| --------------- | --------------------------- | ---------- | --------------------------------------------------------------------------- |
| `disabledDates` | `string[]`                  | `[]`       | Dates désactivées (format `YYYY-MM-DD`), non cliquables                     |
| `selectedDates` | `string[]`                  | `[]`       | Dates pré-sélectionnées (format `YYYY-MM-DD`)                              |
| `range`         | `boolean`                   | `false`    | Active la sélection par plage (deux clics = début → fin)                    |
| `mode`          | `'select' \| 'available'`   | `'select'` | `select` : surligne les dates choisies. `available` : barre les dates choisies et calcule les dates restantes |
| `maxDate`       | `string`                    | `undefined`| Date maximale navigable (format `YYYY-MM-DD`). Limite aussi le calcul des dates disponibles en mode `available` |

### Événements

| Événement              | Payload                          | Description                                                              |
| ---------------------- | -------------------------------- | ------------------------------------------------------------------------ |
| `select`               | `(date: string, selected: boolean)` | Émis au clic sur une date en mode non-range. `selected` = nouvel état    |
| `selectRange`          | `(dates: string[])`              | Émis en mode `range` après le second clic. Contient toutes les dates de la plage (hors dates désactivées) |
| `update:availableDates`| `(dates: string[])`              | Émis en mode `available` : liste des dates entre aujourd'hui et `maxDate` qui ne sont ni désactivées ni sélectionnées |

### États visuels des cellules

| État              | Condition                                    | Style                                              |
| ----------------- | -------------------------------------------- | -------------------------------------------------- |
| **Hors du mois**  | Jour appartenant au mois précédent/suivant   | `text-text-placeholder`, non cliquable              |
| **Désactivée**    | Date présente dans `disabledDates`           | `text-text-placeholder`, barré, `cursor-not-allowed`|
| **Sélectionnée (select)** | Date dans `selectedDates` en mode `select` | Fond `accent-600`, texte blanc                     |
| **Sélectionnée (available)** | Date dans `selectedDates` en mode `available` | Texte barré, cliquable pour retirer           |
| **Par défaut**    | Date cliquable du mois courant               | Texte sombre, hover avec fond `accent-600/10`      |

### Sélection par plage — Forme des cellules

En mode `range` + `select`, les cellules sélectionnées consécutives sont visuellement connectées :

- **Début de plage** : arrondi à gauche uniquement
- **Milieu de plage** : pas d'arrondi (rectangle)
- **Fin de plage** : arrondi à droite uniquement
- **Date isolée** : arrondi complet (`rounded-full`)

### Notes

- La navigation ne permet pas de revenir avant le **mois courant**.
- Le format de date attendu partout est `YYYY-MM-DD`.
- Les jours de la semaine commencent le **lundi** (L, M, M, J, V, S, D).
