/// <reference types="vite/client" />

interface ImportMetaEnv {
  readonly VITE_CARD_API_BASE_URL: string;
  readonly VITE_REWARDS_API_BASE_URL: string;
  readonly VITE_APPLICATION_API_BASE_URL?: string;
}

interface ImportMeta {
  readonly env: ImportMetaEnv;
}
