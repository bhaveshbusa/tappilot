FROM node:20-alpine AS build
WORKDIR /app

COPY src/frontend/package.json src/frontend/package-lock.json ./
COPY src/frontend/shared-ui/package.json ./shared-ui/
COPY src/frontend/mfe-onboarding/package.json ./mfe-onboarding/
COPY src/frontend/mfe-spend/package.json ./mfe-spend/
COPY src/frontend/web-shell/package.json ./web-shell/

COPY src/frontend/shared-ui ./shared-ui
COPY src/frontend/mfe-onboarding ./mfe-onboarding

RUN npm ci

ARG VITE_API_BASE_URL=http://localhost:5001
ENV VITE_API_BASE_URL=$VITE_API_BASE_URL

RUN npm run build:shared-ui && npm run build:onboarding

FROM nginx:1.27-alpine AS final

COPY src/frontend/mfe-onboarding/nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/mfe-onboarding/dist /usr/share/nginx/html

EXPOSE 80

HEALTHCHECK --interval=30s --timeout=5s --start-period=10s --retries=5 \
    CMD wget --no-verbose --tries=1 --spider http://127.0.0.1/ || exit 1
