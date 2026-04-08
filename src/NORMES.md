# 📘 Normes de Développement et Workflow Git

Ce document recense les standards à respecter pour garantir la maintenabilité et la cohérence du projet.

## 1. Git & Workflow

### Branches
* **Format :** `<Type><NumIssue>-<NomIssue>`
* **Exemple :** `BE31-ControleurBooking`

### Commits
* **Format :** `<verbe>/<action>`
* **Exemples :**
  * `fix/format des labels`
  * `feature/création de l'entité`

### Pull Requests (PR)
1. **Description :** Lier l'issue concernée et ajouter la PR dans le champ *Development* de l'issue.
2. **Reviewers :** Toute l'équipe doit review les PR, cela permet de suivre l'avancée globale du projet.
3. **Corrections :** Doivent être effectuées par l'auteur de la PR.

---

## 2. Standards de Code (Global)

* **Langue du code :** Anglais (Fonctions, variables, classes).
* **Langue des commentaires :** Français.
* **Documentation :**
  * Obligatoire pour toute nouvelle fonction (params, return, but).
  * **API Controllers :** Annotation Swagger obligatoire.

---

## 3. Conventions C# (Backend)

| Élément | Convention | Exemple |
| :--- | :--- | :--- |
| **Classes, Interfaces** | PascalCase | `BookingController`, `IUserService` |
| **Méthodes, Propriétés** | PascalCase | `GetBookingById`, `UserId` |
| **Variables, Paramètres** | camelCase | `bookingList`, `userId` |
| **Champs privés** | camelCase avec `_` prefix | `_userRepository` |
| **Constantes** | SCREAMING_SNAKE | `MAX_RETRY_COUNT` |

---

## 4. Conventions VueJS (Frontend)

| Élément | Convention | Exemple |
| :--- | :--- | :--- |
| **Fichiers Composants** | PascalCase | `UserProfile.vue` |
| **Variables / Refs** | camelCase | `isLoading`, `userData` |
| **Fonctions** | camelCase | `fetchData()` |
| **Composables** | camelCase avec `use` prefix | `useAuth`, `useWindowSize` |
| **Constantes** | SCREAMING_SNAKE | `API_BASE_URL` |
| **CSS Custom** | kebab-case | `.user-profile-card` |
