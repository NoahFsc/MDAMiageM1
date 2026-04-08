# Documentation des Composants Modals

## CustomModal

Modale générique avec gestion des slots (header, body, footer), animation d'ouverture/fermeture, fermeture au clic sur le backdrop et à la touche `Échap`.

### Import

```typescript
import CustomModal from '@/presentation/components/modals/CustomModal.vue'
```

### Exemple simple

```vue
<CustomModal :is-open="showModal" @close="showModal = false">
  <template #header>Titre de la modale</template>
  <template #body>
    <p>Contenu principal...</p>
  </template>
</CustomModal>
```

### Exemple complet (avec footer)

```vue
<CustomModal :is-open="showModal" @close="showModal = false">
  <template #header>Modification - <strong>Dach Claudia</strong></template>

  <template #body>
    <p class="text-text-dark">Contenu principal de la modale.</p>
  </template>

  <template #footer-start>
    <Button variant="outline" shade="neutral" @click="showModal = false">
      Annuler
    </Button>
  </template>

  <template #footer-end>
    <Button variant="fill" shade="primary" @click="showModal = false">
      Enregistrer
    </Button>
  </template>
</CustomModal>
```

### Exemple avec header danger

```vue
<CustomModal
  :is-open="showModal"
  header-shade="danger"
  @close="showModal = false"
>
  <template #header>Suppression - <strong>Annonce #42</strong></template>
  <template #body>
    <p>Êtes-vous sûr de vouloir supprimer cette annonce ?</p>
  </template>
  <template #footer-start>
    <Button variant="outline" shade="neutral" @click="showModal = false">Annuler</Button>
  </template>
  <template #footer-end>
    <Button variant="fill" shade="danger" @click="supprimer">Supprimer</Button>
  </template>
</CustomModal>
```

### Props

| Prop          | Type                        | Défaut      | Description                            |
| ------------- | --------------------------- | ----------- | -------------------------------------- |
| `isOpen`      | `boolean`                   | —           | Contrôle l'affichage de la modale      |
| `headerShade` | `'neutral' \| 'danger'`     | `'neutral'` | Couleur du header                      |

### Couleurs du header

| Valeur     | Couleur de fond  |
| ---------- | ---------------- |
| `neutral`  | `bg-accent-500`  |
| `danger`   | `bg-danger-600`  |

### Événements

| Événement | Payload | Description                                                                  |
| --------- | ------- | ---------------------------------------------------------------------------- |
| `close`   | —       | Émis lors d'un clic sur le backdrop, le bouton ×, ou la touche `Échap`       |

### Slots

| Slot            | Description                                                                                   |
| --------------- | --------------------------------------------------------------------------------------------- |
| `#header`       | Titre de la modale.                  |
| `#body`         | Contenu principal scrollable                                                                  |
| `#footer-start` | Bouton(s) alignés à **gauche** du footer (ex: Annuler)                                       |
| `#footer-end`   | Bouton(s) alignés à **droite** du footer (ex: Valider, Supprimer). Plusieurs boutons possibles |

> Le footer n'est rendu que si au moins un des slots `#footer-start` ou `#footer-end` est fourni.

### Comportements

- **Clic backdrop** → fermeture (`close` émis)
- **Touche `Échap`** → fermeture (`close` émis)
- **Bouton ×** → fermeture (`close` émis)
- **Scroll** → le body est scrollable indépendamment du header et du footer
