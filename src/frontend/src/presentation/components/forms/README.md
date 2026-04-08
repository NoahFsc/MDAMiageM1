# Documentation des Composants de Formulaire

## InputText

Champ de saisie texte/email avec support d'icônes FontAwesome.

### Import
```typescript
import InputText from '@/presentation/components/forms/InputText.vue';
```

### Exemple simple
```vue
<InputText
  label="Nom d'utilisateur"
  v-model="username"
  placeholder="Entrez votre nom"
/>
```

### Exemple avancé
```vue
<InputText
  label="Email"
  type="email"
  v-model="email"
  placeholder="exemple@email.com"
  :required="true"
  :disabled="isLoading"
  :error="emailError"
  icon-start="fas fa-envelope"
  icon-end="fas fa-check"
/>
```

### Props principales

| Prop | Type | Défaut | Description |
|------|------|--------|-------------|
| `label` | `string` | - | Label affiché (**requis**) |
| `modelValue` | `string` | - | Valeur du champ (**requis**) |
| `type` | `'text' \| 'email'` | `'text'` | Type d'input |
| `placeholder` | `string` | `''` | Texte placeholder |
| `required` | `boolean` | `false` | Affiche un astérisque rouge |
| `disabled` | `boolean` | `false` | Désactive le champ |
| `error` | `string` | `''` | Message d'erreur (rouge sous le champ) |
| `iconStart` | `string` | `''` | Classe FontAwesome (gauche) |
| `iconEnd` | `string` | `''` | Classe FontAwesome (droite) |

### Event
- `update:modelValue` : Émis à chaque saisie avec la nouvelle valeur

## TextArea

Zone de texte avec compteur de caractères.

### Import
```typescript
import TextArea from '@/presentation/components/forms/TextArea.vue';
```

### Exemple simple
```vue
<TextArea
  label="Description"
  v-model="description"
  placeholder="Décrivez votre projet..."
/>
```

### Exemple avancé
```vue
<TextArea
  label="Commentaire"
  v-model="comment"
  placeholder="Votre avis détaillé"
  :required="true"
  :disabled="isSaving"
  :rows="8"
  :max-length="1000"
/>
```

### Props principales

| Prop | Type | Défaut | Description |
|------|------|--------|-------------|
| `label` | `string` | - | Label affiché (**requis**) |
| `modelValue` | `string` | - | Contenu du textarea (**requis**) |
| `placeholder` | `string` | `''` | Texte placeholder |
| `required` | `boolean` | `false` | Affiche un astérisque rouge |
| `disabled` | `boolean` | `false` | Désactive le champ |
| `rows` | `number` | `5` | Nombre de lignes visibles |
| `maxLength` | `number` | `500` | Nombre max de caractères |

### Event
- `update:modelValue` : Émis à chaque saisie

**Note :** Le compteur `X / Y caractères` s'affiche automatiquement en bas à droite.

## SelectInput

Menu déroulant personnalisé avec recherche visuelle.

### Import
```typescript
import SelectInput from '@/presentation/components/forms/SelectInput.vue';
```

### Exemple simple
```vue
<script setup lang="ts">
const category = ref('');
const categories = [
  { value: 'tech', label: 'Technologie' },
  { value: 'art', label: 'Art & Culture' },
  { value: 'sport', label: 'Sport' }
];
</script>

<template>
  <SelectInput
    label="Catégorie"
    v-model="category"
    :options="categories"
    placeholder="Sélectionnez une catégorie"
  />
</template>
```

### Exemple avancé
```vue
<SelectInput
  label="Pays"
  v-model="country"
  :options="countryList"
  placeholder="Choisir un pays"
  :required="true"
  :disabled="isLoading"
/>
```

### Props principales

| Prop | Type | Défaut | Description |
|------|------|--------|-------------|
| `label` | `string` | - | Label affiché (**requis**) |
| `modelValue` | `string \| number` | - | Valeur sélectionnée (**requis**) |
| `options` | `Option[]` | - | Liste des options (**requis**) |
| `placeholder` | `string` | `''` | Texte avant sélection |
| `required` | `boolean` | `false` | Affiche un astérisque rouge |
| `disabled` | `boolean` | `false` | Désactive le select |

**Type `Option` :**
```typescript
interface Option {
  value: string | number;
  label: string;
}
```

### Event
- `update:modelValue` : Émis lors de la sélection

**Interactions :** Clic pour ouvrir/fermer, ESC pour fermer, clic extérieur ferme automatiquement.

## Checkbox

Case à cocher avec label.

### Import
```typescript
import Checkbox from '@/presentation/components/forms/Checkbox.vue';
```

### Exemple simple
```vue
<Checkbox
  label="J'accepte les conditions générales"
  v-model="acceptTerms"
/>
```

### Exemple avec slot (contenu personnalisé)
```vue
<Checkbox v-model="newsletter" :required="true">
  Je souhaite recevoir la <strong>newsletter</strong> hebdomadaire
</Checkbox>
```

### Exemple avec erreur
```vue
<Checkbox
  label="J'ai lu la politique de confidentialité"
  v-model="readPrivacy"
  :required="true"
  :error="privacyError"
/>
```

### Props principales

| Prop | Type | Défaut | Description |
|------|------|--------|-------------|
| `modelValue` | `boolean` | - | État de la checkbox (**requis**) |
| `label` | `string` | `''` | Texte du label (ou utiliser slot) |
| `required` | `boolean` | `false` | Affiche un astérisque rouge |
| `id` | `string` | `''` | ID HTML personnalisé |
| `error` | `string` | `''` | Message d'erreur |

### Event
- `update:modelValue` : Émis au changement d'état

**Note :** Si vous n'utilisez pas la prop `label`, le contenu du `<slot>` par défaut sera affiché.

## FileInput

Upload de fichiers avec validation de type et taille.

### Import
```typescript
import FileInput from '@/presentation/components/forms/FileInput.vue';
```

### Exemple simple
```vue
<FileInput
  label="Justificatif"
  v-model="document"
/>
```

### Exemple avancé
```vue
<FileInput
  label="Photo de profil"
  v-model="profilePicture"
  accept="image/png, image/jpeg"
  :max-size="2097152"
  :required="true"
  :disabled="isUploading"
/>
```

### Props principales

| Prop | Type | Défaut | Description |
|------|------|--------|-------------|
| `label` | `string` | `''` | Label affiché |
| `modelValue` | `File \| null` | `null` | Fichier sélectionné |
| `accept` | `string` | `'image/png, image/jpeg, application/pdf'` | Types MIME acceptés |
| `maxSize` | `number` | `5242880` | Taille max en octets (défaut 5 Mo) |
| `required` | `boolean` | `false` | Affiche un astérisque rouge |
| `disabled` | `boolean` | `false` | Désactive le bouton |

### Event
- `update:modelValue` : Émis avec le fichier sélectionné ou `null`

**Validation automatique :**
- Extensions : PDF, JPG, JPEG, PNG uniquement
- Taille maximale configurable
- Messages d'erreur affichés automatiquement en rouge

**Note :** Les formats acceptés et la taille max s'affichent sous le bouton.

---

## ImageUploader

Upload d'images multiples avec prévisualisation, drag & drop et suppression individuelle.

### Import
```typescript
import ImageUploader from '@/presentation/components/forms/ImageUploader.vue';
```

### Exemple simple
```vue
<script setup lang="ts">
import { ref } from 'vue';

const photos = ref<File[]>([]);
</script>

<template>
  <ImageUploader
    label="Photos de l'objet"
    v-model="photos"
  />
</template>
```

### Exemple avancé
```vue
<ImageUploader
  label="Galerie d'images"
  v-model="images"
  :max-files="10"
  :max-size="10485760"
  :required="true"
  :disabled="isUploading"
/>
```

### Props principales

| Prop | Type | Défaut | Description |
|------|------|--------|-------------|
| `label` | `string` | `''` | Label affiché |
| `modelValue` | `File[]` | `[]` | Tableau de fichiers sélectionnés |
| `maxFiles` | `number` | `5` | Nombre maximum d'images |
| `maxSize` | `number` | `5242880` | Taille max par image en octets (défaut 5 Mo) |
| `required` | `boolean` | `false` | Affiche un astérisque rouge |
| `disabled` | `boolean` | `false` | Désactive l'upload |

### Event
- `update:modelValue` : Émis avec le tableau de fichiers mis à jour

### Fonctionnalités

**Upload multiple :**
- Drag & drop : glissez vos images dans la zone
- Clic : ouvre le sélecteur de fichiers
- Support de la sélection multiple

**Prévisualisation :**
- Grille responsive (2 cols mobile, 3 cols tablet, 4 cols desktop)
- Miniatures carrées avec `object-cover`
- Compteur d'images : `X / Y images`

**Suppression :**
- Bouton "X" rouge en haut à droite de chaque image
- Apparaît au hover
- Supprime l'image du tableau

**Validation automatique :**
- Formats acceptés : JPG, PNG uniquement
- Taille maximale par image configurable
- Nombre maximum d'images configurable
- Messages d'erreur affichés en rouge

**États visuels :**
- Zone de dépôt change de couleur au drag over
- Bordure verte en survol
- Bordure rouge en cas d'erreur
- Overlay sombre au hover des miniatures

**Note :** La zone de dépôt disparaît automatiquement quand le nombre maximum d'images est atteint.

