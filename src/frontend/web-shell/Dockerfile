FROM node:20-alpine AS build
WORKDIR /app

COPY src/frontend/package.json src/frontend/package-lock.json ./
COPY src/frontend/shared-ui/package.json ./shared-ui/
COPY src/frontend/mfe-onboarding/package.json ./mfe-onboarding/
COPY src/frontend/mfe-spend/package.json ./mfe-spend/
COPY src/frontend/web-shell/package.json ./web-shell/

COPY src/frontend/shared-ui ./shared-ui
COPY src/frontend/web-shell ./web-shell

RUN npm ci

ARG VITE_ONBOARDING_REMOTE=http://localhost:5174/assets/remoteEntry.js
ARG VITE_SPEND_REMOTE=http://localhost:5175/assets/remoteEntry.js
ENV VITE_ONBOARDING_REMOTE=$VITE_ONBOARDING_REMOTE
ENV VITE_SPEND_REMOTE=$VITE_SPEND_REMOTE

RUN npm run build:shared-ui && npm run build:shell

FROM nginx:1.27-alpine AS final

COPY src/frontend/web-shell/nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/web-shell/dist /usr/share/nginx/html

EXPOSE 80

HEALTHCHECK --interval=30s --timeout=5s --start-period=10s --retries=5 \
    CMD wget --no-verbose --tries=1 --spider http://127.0.0.1/ || exit 1
