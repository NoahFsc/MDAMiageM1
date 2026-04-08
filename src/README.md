Code source composé de quatre sections :

## 1. Docker Compose
Permet de lancer le projet indépendamment de son système et de ses outils installés. Uniquement Docker est nécessaire.
Une fois dans le dossier /src, deux modes sont possibles :

### Mode Développement (avec hot-reload)
Penser à copier le `.env.dev.example` en `.env.dev` et remplir les informations associées.

```bash
docker compose --env-file .env.dev -f docker-compose.dev.yml up -d
```
Les modifications sont visibles instantanément
### Mode Production

Docker réalisé pour fonctionner sur un serveur possédant le reverse-proxy `Traefic` et un conteneur `MariaDB` pour rendre disponible le frontend.
Penser à copier le `.env.example` en `.env` et remplir les informations associées.

```bash
docker compose up -d --build --remove-orphans
```
Image déployée en production (sans hot-reload)

Pour arrêter : `docker compose down`

### URLs (dev):
- http://localhost:10001 - API Backend (cf. Swagger/Yaak)
- http://localhost:10002 - Frontend Vue.JS de développement
- http://localhost:10003 - MariaDB

### URLs (simili "prod"):
- https://mda.devnest.fr/ - Frontend
- https://api-mda.devnest.fr/ - API Backend (`/swagger` pour voir la documentation)

## 2. API
Ce dossier permet le partage de workspace API via [Yaak](https://yaak.app/) (= Postman open source/léger). Les configurations, appels et contenus sont partagés.

## 3. Backend
Dossier du projet backend en C#. Sert d'API et de lien avec la base de données.

## 4. Frontend
Dossier du projet frontend en Vue.JS. Permet de naviguer sur le site.
