# Stage 1: Build
FROM node:22-alpine AS builder
WORKDIR /app
COPY package*.json ./
RUN npm ci --legacy-peer-deps

# Copie des sources et build de l'application
COPY . .
ARG VITE_API_URL
ENV VITE_API_URL=$VITE_API_URL
RUN npm run build

# Stage 2: Production avec Nginx
FROM nginx:alpine AS production
COPY nginx.conf /etc/nginx/conf.d/default.conf

# Copie les fichiers buildés depuis le stage builder
COPY --from=builder /app/dist /usr/share/nginx/html

# Création d'un utilisateur non-root pour exécuter Nginx
RUN addgroup -g 1001 -S nodejs && \
    adduser -S nodejs -u 1001 && \
    chown -R nodejs:nodejs /usr/share/nginx/html && \
    chown -R nodejs:nodejs /var/cache/nginx && \
    chown -R nodejs:nodejs /var/log/nginx && \
    touch /var/run/nginx.pid && \
    chown -R nodejs:nodejs /var/run/nginx.pid

# Utiliser l'utilisateur non-root
USER nodejs
EXPOSE 8080

# Démarrer nginx
CMD ["nginx", "-g", "daemon off;"]