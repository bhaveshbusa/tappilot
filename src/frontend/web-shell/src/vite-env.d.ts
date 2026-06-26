/// <reference types="vite/client" />

interface ImportMetaEnv {
  readonly VITE_ONBOARDING_REMOTE?: string;
  readonly VITE_SPEND_REMOTE?: string;
}

interface ImportMeta {
  readonly env: ImportMetaEnv;
}

declare module "onboarding/ApplyPage" {
  import type { ComponentType } from "react";
  const ApplyPage: ComponentType;
  export default ApplyPage;
}

declare module "onboarding/ApplicationStatusPage" {
  import type { ComponentType } from "react";
  const ApplicationStatusPage: ComponentType;
  export default ApplicationStatusPage;
}

declare module "spend/SpendPage" {
  import type { ComponentType } from "react";
  const SpendPage: ComponentType;
  export default SpendPage;
}
