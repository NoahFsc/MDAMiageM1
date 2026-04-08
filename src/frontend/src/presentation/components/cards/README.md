# Documentation des Composants Cards

## ProductCard

Carte produit cliquable avec image, tag de statut, description, avatar utilisateur et distance.

### Import

```typescript
import ProductCard from '@/presentation/components/cards/ProductCard.vue'
```

### Exemple simple (image profil user par défaut)

```vue
<ProductCard
  link="/product/1"
  title="Perceuse Bosch"
  description="Perceuse visseuse sans fil, très bon état"
  product-image-url="/images/perceuse.jpg"
  status="Disponible"
  user-name="Marie"
  distance="2.3 km"
/>
```

### Exemple avancé (image profil user custom + tag personnalisé)

```vue
<ProductCard
  link="/product/42"
  title="Tondeuse électrique"
  description="Tondeuse Gardena en excellent état, peu utilisée"
  product-image-url="/images/tondeuse.jpg"
  status="Réservé"
  tag-shade="danger"
  user-name="Jean Dupont"
  user-profile-picture-url="/images/jean.jpg"
  distance="800 m"
/>
```

### Props principales

| Prop                    | Type     | Défaut      | Description                                                                                   |
| ----------------------- | -------- | ----------- | --------------------------------------------------------------------------------------------- |
| `link`                  | `string` | -           | Route de destination (**requis**)                                                             |
| `title`                 | `string` | -           | Titre du produit (**requis**)                                                                 |
| `description`           | `string` | -           | Description courte (**requis**)                                                               |
| `productImageUrl`       | `string` | -           | URL de l'image du produit (**requis**)                                                        |
| `status`                | `string` | -           | Texte du tag de statut (**requis**)                                                           |
| `userName`              | `string` | -           | Nom de l'utilisateur (**requis**)                                                             |
| `distance`              | `string` | -           | Distance affichée (**requis**)                                                                |
| `tagShade`              | `string` | `"primary"` | Couleur du tag de statut (`primary`, `accent`, `danger`, `success`, `neutral`, `transparent`) |
| `userProfilePictureUrl` | `string` | `undefined` | URL de la photo de profil (optionnel)                                                         |

### Structure visuelle

- **Image** en haut avec un `Tag` de statut superposé (coin supérieur gauche)
- **Titre** tronqué à 1 ligne (`line-clamp-1`)
- **Description** sous le titre, tronquée à 3 lignes (`line-clamp-3`)
- **Footer** séparé par une bordure, avec avatar + nom à gauche et distance à droite

**Note :** Si `productImageUrl` est vide/falsy, un placeholder avec une icône `fa-cube` est affiché. Si `userProfilePictureUrl` n'est pas fourni, l'initiale du nom est affichée dans un cercle coloré.

---

## ReviewCard

Carte d'avis cliquable avec avatar, nom d'utilisateur, date relative, note en étoiles et texte de review.

### Import

```typescript
import ReviewCard from '@/presentation/components/cards/ReviewCard.vue'
```

### Exemple simple

```vue
<ReviewCard
  link="/review/1"
  user-name="Alice"
  time-ago="Il y a 3 jours"
  :rating="4.5"
  review="Super expérience, produit conforme à la description !"
/>
```

### Exemple avancé

```vue
<ReviewCard
  link="/review/12"
  user-name="Pierre Martin"
  user-profile-picture-url="/images/pierre.jpg"
  time-ago="Il y a 2 semaines"
  :rating="3"
  review="Produit correct mais un peu usé. La communication avec le prêteur était bonne."
/>
```

### Props principales

| Prop                    | Type     | Défaut      | Description                                            |
| ----------------------- | -------- | ----------- | ------------------------------------------------------ |
| `link`                  | `string` | -           | Route de destination (**requis**)                      |
| `userName`              | `string` | -           | Nom de l'utilisateur (**requis**)                      |
| `timeAgo`               | `string` | -           | Date relative (ex: "Il y a 3 jours") (**requis**)      |
| `rating`                | `number` | -           | Note de 0 à 5 (supporte les demi-étoiles) (**requis**) |
| `review`                | `string` | -           | Texte de l'avis (**requis**)                           |
| `userProfilePictureUrl` | `string` | `undefined` | URL de la photo de profil (optionnel)                  |

### Structure visuelle

- **Header** avec avatar (photo ou initiale), nom et badge de date
- **Étoiles** : 5 étoiles affichées (pleines, demi ou vides selon `rating`)
- **Texte** de la review dans un bloc arrondi avec fond gris

### Système d'étoiles

| `rating` vs position       | Affichage                                 |
| -------------------------- | ----------------------------------------- |
| `rating >= position`       | ★ étoile pleine (`fa-solid fa-star`)      |
| `rating >= position - 0.5` | ½ étoile (`fa-solid fa-star-half-stroke`) |
| Sinon                      | ☆ étoile vide (`fa-regular fa-star`)      |

**Note :** Si `userProfilePictureUrl` n'est pas fourni, l'initiale du nom est affichée dans un cercle coloré.

---

## SelectCard

Carte de sélection/navigation avec icône, titre, description et indicateur de lien. Effet de bordure au hover.

### Import

```typescript
import SelectCard from '@/presentation/components/cards/SelectCard.vue'
```

### Exemple simple

```vue
<SelectCard
  icon="fa-cube"
  link="/objects"
  title="Objets"
  description="Parcourir les objets disponibles"
  button-text="Voir les objets"
/>
```

### Exemple avancé (variante primary)

```vue
<SelectCard
  icon="fa-handshake"
  link="/services"
  title="Services"
  description="Découvrez les services proposés par la communauté"
  button-text="Explorer les services"
  shade="primary"
/>
```

### Props principales

| Prop          | Type                      | Défaut    | Description                                                 |
| ------------- | ------------------------- | --------- | ----------------------------------------------------------- |
| `icon`        | `string`                  | -         | Classe FontAwesome de l'icône (ex: `fa-cube`) (**requis**) |
| `link`        | `string`                  | -         | Route de destination (**requis**)                           |
| `title`       | `string`                  | -         | Titre de la carte (**requis**)                              |
| `description` | `string`                  | -         | Texte de description (**requis**)                           |
| `buttonText`  | `string`                  | -         | Texte du lien d'action (**requis**)                         |
| `shade`       | `'accent' \| 'primary'` | `'accent'` | Couleur de la carte (vert ou jaune)                         |

### Structure visuelle

- **Header** avec icône dans un carré arrondi + titre
- **Description** en texte secondaire
- **Lien d'action** avec texte et flèche →

### Variantes

| Shade     | Couleur | Fond hover   | Bordure hover |
| --------- | ------- | ------------ | ------------- |
| `accent`  | Vert    | `accent-10`  | Vert #2d4f2b  |
| `primary` | Jaune   | `primary-10` | Jaune #ffb823 |

### Interactions

- **Hover** : Fond coloré + bordure interne de 2px
- **Focus** : Bordure interne de 4px
- **Transition** : Animation fluide sur `background-color` et `box-shadow` (500ms)

**Note :** Utilise `class-variance-authority` pour la gestion des variantes, cohérent avec les autres composants du projet.

---

## SimilarProductCard

Carte produit compacte pour les suggestions de produits similaires, avec image, titre, distance, quartier et statut.

### Import

```typescript
import SimilarProductCard from '@/presentation/components/cards/SimilarProductCard.vue'
```

### Exemple simple

```vue
<SimilarProductCard
  link="/product/5"
  title="Scie circulaire"
  product-image-url="/images/scie.jpg"
  status="Disponible"
  distance="1.2 km"
  district="Belleville"
/>
```

### Exemple avancé

```vue
<SimilarProductCard
  link="/product/18"
  title="Débroussailleuse thermique"
  product-image-url="/images/debroussailleuse.jpg"
  status="Prêt en cours"
  distance="3.5 km"
  district="Montmartre"
/>
```

### Props principales

| Prop              | Type     | Défaut | Description                            |
| ----------------- | -------- | ------ | -------------------------------------- |
| `link`            | `string` | -      | Route de destination (**requis**)      |
| `title`           | `string` | -      | Titre du produit (**requis**)          |
| `productImageUrl` | `string` | -      | URL de l'image du produit (**requis**) |
| `status`          | `string` | -      | Texte du tag de statut (**requis**)    |
| `distance`        | `string` | -      | Distance affichée (**requis**)         |
| `district`        | `string` | -      | Nom du quartier (**requis**)           |

### Structure visuelle

- **Image** en haut (placeholder avec icône `fa-cube` si absente)
- **Titre** du produit, tronqué à 1 ligne (`line-clamp-1`)
- **Sous-titre** : distance • quartier
- **Footer** : Tag de statut (style `transparent`) + flèche →

### Différences avec ProductCard

|                    | ProductCard                                                                   | SimilarProductCard                    |
| ------------------ | ----------------------------------------------------------------------------- | ------------------------------------- |
| Tag de statut      | Superposé sur l'image (couleur configurable via `tagShade`, défaut `primary`) | En bas dans le footer (`transparent`) |
| Avatar utilisateur | Oui (nom + photo)                                                             | Non                                   |
| Description        | Texte libre                                                                   | Distance • Quartier                   |
| Ombre au hover     | Oui                                                                           | Oui                                   |
