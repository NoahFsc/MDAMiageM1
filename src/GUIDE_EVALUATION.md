# Guide d'évaluation — MDA (Main dans l'Amiens)

Ce document détaille comment démarrer l'application en local et comment naviguer dans ses fonctionnalités.

---

## Présentation de l'application

**MDA** est une plateforme d'entraide de voisinage permettant à des habitants d'une même commune de :
- Proposer du matériel ou des services à emprunter (perceuse, tondeuse, cours de guitare…)
- Rechercher du matériel ou une aide ponctuelle
- Réserver un objet/service et échanger via messagerie intégrée
- Gérer la vérification d'identité des utilisateurs (justificatifs)

L'application est composée d'un **backend C# (ASP.NET Core)**, d'un **frontend Vue.js** et d'une base de données **MariaDB**, le tout orchestré via Docker.

---

## 1. Prérequis

- [Docker Desktop](https://www.docker.com/products/docker-desktop/) installé et en cours d'exécution
- Git (pour cloner le dépôt)
- Aucun autre outil n'est requis (pas de .NET, pas de Node.js)

---

## 2. Démarrage en local (mode développement)

### Étape 1 — Se placer dans le dossier `/src`

```bash
cd src
```

### Étape 2 — Copier le fichier d'environnement

```bash
cp .env.dev.example .env.dev
```

Le fichier `.env.dev.example` contient déjà des valeurs prêtes à l'emploi pour le développement local. **Aucune modification n'est nécessaire** pour faire tourner l'application :

```env
# Base de données locale
MYSQL_ROOT_PASSWORD=dev_root_password
MYSQL_DATABASE=mda_dev
MYSQL_USER=dev_user
MYSQL_PASSWORD=dev_password

# URL de l'API utilisée par le frontend
API_URL=http://localhost:10001/api

# Clé API pour l'envoi d'emails (optionnel en dev)
RESEND_API_KEY=cle_api_resend
```

> **Note :** La fonctionnalité d'envoi d'e-mail (confirmation d'inscription, réinitialisation de mot de passe) nécessite une vraie clé [Resend](https://resend.com). Sans clé valide, tout le reste fonctionne normalement. Une clé vous sera fournie dans le .zip déposé sur Moodle dans resend_cle.txt à mettre après RESEND_API_KEY=

### Étape 3 — Lancer les conteneurs

```bash
docker compose --env-file .env.dev -f docker-compose.dev.yml up -d
```

Docker va construire et démarrer trois conteneurs :
| Conteneur | Rôle | Port local |
|---|---|---|
| `mda-database-dev` | Base de données MariaDB | `10003` |
| `mda-backend-dev` | API REST C# | `10001` |
| `mda-frontend-dev` | Interface Vue.js (hot-reload) | `10002` |

> Le backend attend que la base de données soit prête avant de démarrer, et le frontend attend que le backend soit prêt. **Le premier démarrage peut prendre 2 à 3 minutes** le temps de compiler le projet C#.

### Étape 4 — Accéder à l'application

| URL | Description |
|---|---|
| http://localhost:10002 | **Frontend** — Interface utilisateur |
| http://localhost:10001/swagger | **Swagger** — Documentation interactive de l'API |

### Arrêter l'application

```bash
docker compose -f docker-compose.dev.yml down
```

> **Attention :** À chaque redémarrage du backend, la base de données est **réinitialisée et repeuplée** avec les données de test. Cela est intentionnel pour faciliter les démonstrations.

---

## 3. Comptes de test (données pré-chargées)

Au démarrage, la base de données est automatiquement peuplée avec des utilisateurs, des annonces, des réservations et des messages.

| Rôle | Email de connexion | Mot de passe | Particularités |
|---|---|---|---|
| **Administrateur** | `noah.faisca@gmail.com` | `MDA-2026` | Accès au panneau d'administration, 9 annonces, 2 justificatifs approuvés |
| **Utilisateur standard** | `contact@antoinemlle.fr` | `MDA-2026` | 2 annonces, réservations et messages existants |
| **Utilisateur standard** | `lucasgonthier2004@gmail.com` | `MDA-2026` | 1 annonce, document rejeté, réservation en attente |
| **Compte en attente** | `sara.terrier@outlook.fr` | `MDA-2026` | Compte PENDING (non vérifié), sans annonces |

### Données pré-chargées

- **12 annonces** réparties dans 4 catégories : Outils, Jardinage, Service, Loisirs — dont une en statut PENDING (modération)
- **3 réservations** à des stades différents du workflow de prêt :
  - **PENDING** — Antoine demande la perceuse à Noah (dans ~4 jours)
  - **CONFIRMED_PHOTO_REQUIRED** — Antoine emprunte la tondeuse à Noah (dans ~3 jours), photo de démarrage attendue
  - **IN_PROGRESS_PHOTO_REQUIRED** — Noah emprunte la scie à Antoine (dans ~1 jour), photo de clôture attendue
- **3 conversations** avec messages échangés, un message de réservation auto-généré dans chacune
- **7 justificatifs** : ceux de Noah et Antoine approuvés, Lucas en attente et celui de Sara rejeté

---

## 4. Parcours de démonstration

### Parcours visiteur (non connecté)

1. Ouvrir http://localhost:10002
2. Parcourir le **catalogue** des annonces (filtre par catégorie, recherche textuelle)
3. Consulter le **détail d'une annonce** (photos, description, type de dépôt, créneaux)
4. Consulter le **profil public** d'un propriétaire d'annonce

### Parcours utilisateur standard

Se connecter avec `contact@antoinemlle.fr` / `MDA-2026` (Antoine)

1. **Créer une annonce** — Menu utilisateur → "Déposer une annonce"
   - Type "Je propose" (objet ou service à prêter)
   - Type "Je cherche" (recherche d'un objet ou d'une aide)
2. **Réserver une annonce** — Depuis le détail d'une annonce → sélectionner des dates → confirmer
3. **Messagerie** — Voir la conversation avec Noah pour la tondeuse (statut CONFIRMED_PHOTO_REQUIRED), envoyer une photo de démarrage de prestation
4. **Profil** — Modifier ses informations, uploader des justificatifs d'identité

Se connecter avec `sara.terrier@outlook.fr` / `MDA-2026` (Sara)

1. **Justificatifs** — Voir le document d'identité rejeté et en soumettre un nouveau

### Parcours administrateur

Se connecter avec `noah.faisca@gmail.com` / `MDA-2026`

1. Accéder au **panneau d'administration** via le menu utilisateur
2. **Gestion des catégories** — Créer, renommer, supprimer des catégories d'annonces
3. **Gestion des annonces** — Valider ou rejeter les annonces en attente de modération (dont le cours de guitare en PENDING)
4. **Gestion des utilisateurs** — Consulter les 4 comptes ; Sara Terrier et Lucas Gonthier sont en statut PENDING (compte non vérifié)
5. **Vérification des justificatifs** — Approuver ou rejeter les documents soumis de Lucas (et document de Sara rejeté visible)
6. **Gestion des avis** — Supprimer des avis inappropriés
7. **Messagerie** — Voir les trois conversations en cours

---

## 5. Documentation de l'API (Swagger)

L'API est intégralement documentée via Swagger, accessible à l'adresse :

**http://localhost:10001/swagger**

Pour tester les endpoints protégés :
1. Utiliser `POST /api/auth/login` avec un des comptes de test
2. Copier le `token` reçu dans la réponse
3. Cliquer sur **Authorize** (cadenas en haut à droite) et coller le token au format : `Bearer <token>`

---

## 6. Workspace API (Yaak)

Le dossier `/api` contient un workspace [Yaak](https://yaak.app/) (alternative open source à Postman) avec l'ensemble des requêtes de l'API pré-configurées. Si vous préférez tester l'API via un client HTTP plutôt que Swagger, importer le dossier `/api` dans Yaak.

---

## 7. Architecture du projet

```
src/
├── backend/          # Projet C# (ASP.NET Core)
├── frontend/         # Projet Vue.js 3 (TypeScript)
├── api/              # Workspace Yaak (requêtes API)
├── docker-compose.dev.yml
├── .env.dev.example
└── README.md
```
