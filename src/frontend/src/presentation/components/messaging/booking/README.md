# Documentation — BookingCard et sous-composants

Ensemble de composants gérant le **suivi de prestation** dans la messagerie.
Le composant principal `BookingCard` est affiché à la place de la dernière bulle de message d'un booking donné dans `ChatWindow`.

---

## Architecture

```
messaging/
├── BookingCard.vue              ← Composant principal (orchestrateur)
└── booking/
    ├── BookingPhotoUpload.vue   ← Upload de photos (démarrage / retour)
    ├── BookingPhotoValidation.vue   ← Validation des photos reçues
    ├── BookingPhotoRefusal.vue ← Choix après refus des photos retour
    ├── BookingStatusBanner.vue  ← Bandeau coloré informatif
    └── BookingSystemPill.vue    ← Pill système centré (historique)
```

---

## Workflow des statuts

```
CONFIRMED_PHOTO_REQUIRED  →  CONFIRMED_PHOTO_SENT  →  IN_PROGRESS
                                                           │
                                           IN_PROGRESS_PHOTO_REQUIRED
                                                           │
                                           IN_PROGRESS_PHOTO_SENT  →  FINISHED
                                                                  ↘  CANCELED (refus)

À tout moment entre CONFIRMED et CONFIRMED_PHOTO_REQUIRED : CANCELED
```

---

## BookingCard

Composant principal. Récupère le booking depuis le `bookingStore`, calcule le rôle de l'utilisateur (prêteur / emprunteur) et affiche l'état interactif correspondant.

### Import

```typescript
import BookingCard from '@/presentation/components/messaging/BookingCard.vue'
```

### Utilisation

```vue
<BookingCard
  :message="msg"
  :conversation="conversation"
  :current-user-id="authStore.user?.userId ?? ''"
  :sender-initial="recipientName.charAt(0).toUpperCase()"
  :sender-photo-url="recipientPhotoUrl"
/>
```

### Props

| Prop             | Type           | Défaut      | Description                                      |
|------------------|----------------|-------------|--------------------------------------------------|
| `message`        | `Message`      | —           | Message contenant le `bookingId` (obligatoire)   |
| `conversation`   | `Conversation` | —           | Conversation associée (listing, owner, borrower) |
| `currentUserId`  | `string`       | —           | ID de l'utilisateur connecté                     |
| `senderInitial`  | `string`       | `'?'`       | Initiale affichée dans l'avatar                  |
| `senderPhotoUrl` | `string`       | `undefined` | URL de la photo de l'expéditeur                  |

### Comportement par statut

| Statut                   | Prêteur (owner)                                  | Emprunteur (borrower)                        |
|--------------------------|--------------------------------------------------|----------------------------------------------|
| `CONFIRMED_PHOTO_REQUIRED` | `BookingPhotoUpload` — "Démarrer la prestation" | Bandeau warning "En attente du démarrage"    |
| `CONFIRMED_PHOTO_SENT`   | Bandeau warning "En attente de réponse"          | `BookingPhotoValidation` — "Oui, démarrer / Non" |
| `IN_PROGRESS`            | Bandeau success "Prestation en cours"            | Bandeau success "Prestation en cours"         |
| `IN_PROGRESS_PHOTO_REQUIRED` | Bandeau warning "En attente des photos de retour" | `BookingPhotoUpload` — "Terminer la prestation" |
| `IN_PROGRESS_PHOTO_SENT` | `BookingPhotoValidation` — "Valider / Non" → `BookingPhotoRefusal` si "Non" | Bandeau success "En attente de validation" |
| `FINISHED`               | Bandeau success "Prestation terminée"            | Bandeau success "Prestation terminée"         |
| `CANCELED` / `REFUSED`   | Bandeau danger "Prestation annulée/refusée" + style grisé sur les dates | idem |

### Styles des états terminaux (CANCELED / REFUSED)

Les dates apparaissent **barrées et grisées**, l'icône devient un calendrier-croix (`fa-calendar-xmark`) et le label d'en-tête passe en `text-text-lighter`.

### Temps réel

- Au montage : `bookingStore.fetchBooking(bookingId)`
- Quand le booking est **invalidé** par un changement de statut distant (via SignalR + `bookingStore.invalidate`), un watcher déclenche automatiquement un re-fetch
- Les photos sont chargées automatiquement quand le statut passe à `CONFIRMED_PHOTO_SENT` (pour l'emprunteur) ou `IN_PROGRESS_PHOTO_SENT` (pour le prêteur)
- Seules les photos du **dernier batch** sont affichées (détection par `index === 0` avec tri par `id`)

---

## BookingPhotoUpload

Affiche un bouton d'action, puis au clic bascule sur un formulaire d'upload de photos.

### Import

```typescript
import BookingPhotoUpload from '@/presentation/components/messaging/booking/BookingPhotoUpload.vue'
```

### Utilisation

```vue
<BookingPhotoUpload
  button-label="Démarrer la prestation"
  :submitting="submitting"
  @confirm="onPhotoConfirm"
/>
```

### Props

| Prop          | Type      | Description                                      |
|---------------|-----------|--------------------------------------------------|
| `buttonLabel` | `string`  | Texte du bouton d'action initial                 |
| `submitting`  | `boolean` | Désactive les boutons pendant l'envoi            |

### Événements

| Événement | Payload    | Description                                        |
|-----------|------------|----------------------------------------------------|
| `confirm` | `File[]`   | Émis avec les fichiers sélectionnés à la validation|

### Comportement

1. Affiche le bouton `buttonLabel`
2. Au clic → bascule sur `ImageUploader` (max 5 fichiers, max 5 Mo chacun)
3. "Confirmer" → émet `confirm` avec les fichiers (désactivé si aucun fichier sélectionné)

---

## BookingPhotoValidation

Affiche les photos reçues et deux boutons pour les valider ou les refuser.

### Import

```typescript
import BookingPhotoValidation from '@/presentation/components/messaging/booking/BookingPhotoValidation.vue'
```

### Utilisation

```vue
<BookingPhotoValidation
  :photos="photos"
  accept-label="Oui, démarrer"
  :submitting="submitting"
  @accept="onAcceptPhotos"
  @reject="onRejectPhotos"
/>
```

### Props

| Prop          | Type            | Description                                   |
|---------------|-----------------|-----------------------------------------------|
| `photos`      | `BookingPhoto[]`| Photos à afficher (dernières du batch uniquement) |
| `acceptLabel` | `string`        | Texte du bouton de validation                 |
| `submitting`  | `boolean`       | Désactive les boutons pendant l'envoi         |

### Événements

| Événement | Description                                |
|-----------|--------------------------------------------|
| `accept`  | L'utilisateur valide les photos            |
| `reject`  | L'utilisateur refuse les photos            |

---

## BookingPhotoRefusal

Écran intermédiaire affiché au **propriétaire** après qu'il a refusé les photos de retour (`IN_PROGRESS_PHOTO_SENT`). Il peut choisir entre redemander des photos ou annuler la prestation.

### Import

```typescript
import BookingPhotoRefusal from '@/presentation/components/messaging/booking/BookingPhotoRefusal.vue'
```

### Utilisation

```vue
<BookingPhotoRefusal
  :submitting="submitting"
  @retry="onRetryFromDecision"
  @terminate="onTerminateFromDecision"
/>
```

### Props

| Prop         | Type      | Description                               |
|--------------|-----------|-------------------------------------------|
| `submitting` | `boolean` | Désactive les boutons pendant l'envoi     |

### Événements

| Événement   | Description                                                          |
|-------------|----------------------------------------------------------------------|
| `retry`     | Redemander des photos → passe en `IN_PROGRESS_PHOTO_REQUIRED`        |
| `terminate` | Mettre fin à la prestation → passe en `CANCELED`                     |

---

## BookingStatusBanner

Bandeau coloré pleine largeur affiché dans la card pour informer l'utilisateur d'un état passif (attente, succès, annulation).

### Import

```typescript
import BookingStatusBanner from '@/presentation/components/messaging/booking/BookingStatusBanner.vue'
```

### Utilisation

```vue
<BookingStatusBanner label="Prestation en cours" variant="success" />
<BookingStatusBanner label="En attente du démarrage" variant="warning" />
<BookingStatusBanner label="Prestation annulée" variant="danger" />
```

### Props

| Prop      | Type                                 | Description          |
|-----------|--------------------------------------|----------------------|
| `label`   | `string`                             | Texte à afficher     |
| `variant` | `'success' \| 'warning' \| 'danger'` | Couleur du bandeau   |

### Variantes

| Variant   | Fond                  | Texte              |
|-----------|-----------------------|--------------------|
| `success` | `bg-success-500/20`   | `text-success-600` |
| `warning` | `bg-warning-500/20`   | `text-warning-600` |
| `danger`  | `bg-danger-500/20`    | `text-danger-500`  |

---

## BookingSystemPill

Pill centré affiché dans la conversation pour chaque message de transition de booking (hors card interactive). Utilisé aussi dans `BookingCard` au-dessus de la card courante.

### Import

```typescript
import BookingSystemPill from '@/presentation/components/messaging/booking/BookingSystemPill.vue'
```

### Utilisation

```vue
<BookingSystemPill label="La prestation a démarré." variant="success" />
<BookingSystemPill label="Photos avant prestation requises." />
<BookingSystemPill label="Prestation annulée." variant="danger" />
```

### Props

| Prop      | Type                               | Défaut   | Description            |
|-----------|------------------------------------|----------|------------------------|
| `label`   | `string`                           | —        | Texte à afficher       |
| `variant` | `'info' \| 'success' \| 'danger'`  | `'info'` | Couleur de la pill     |

### Variantes

| Variant   | Fond                | Texte              |
|-----------|---------------------|--------------------|
| `info`    | `bg-gray-100`       | `text-text-lighter`|
| `success` | `bg-success-500/20` | `text-success-600` |
| `danger`  | `bg-danger-500/20`  | `text-danger-500`  |

### Contexte d'affichage dans ChatWindow

- **Message de booking non-dernier** → pill `info` (statut non disponible)
- **Dernier message de booking** → pill colorée selon `pillVariant` (calculé depuis le statut courant du booking)
