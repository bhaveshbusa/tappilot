import { lazy, Suspense } from "react";
import { Navigate, Route, Routes } from "react-router-dom";
import { LoadingState } from "shared-ui";
import { RemoteErrorBoundary } from "./components/RemoteErrorBoundary";
import { ShellLayout } from "./layout/ShellLayout";
import { HomePage } from "./pages/HomePage";

const ApplyPage = lazy(() => import("onboarding/ApplyPage"));
const ApplicationStatusPage = lazy(
  () => import("onboarding/ApplicationStatusPage"),
);

function RemoteRoute({
  remoteName,
  children,
}: {
  remoteName: string;
  children: React.ReactNode;
}) {
  return (
    <RemoteErrorBoundary remoteName={remoteName}>
      <Suspense fallback={<LoadingState message={`Loading ${remoteName}…`} />}>
        {children}
      </Suspense>
    </RemoteErrorBoundary>
  );
}

export function App() {
  return (
    <Routes>
      <Route element={<ShellLayout />}>
        <Route path="/" element={<HomePage />} />
        <Route
          path="/apply"
          element={
            <RemoteRoute remoteName="onboarding (Apply)">
              <ApplyPage />
            </RemoteRoute>
          }
        />
        <Route
          path="/application-status"
          element={
            <RemoteRoute remoteName="onboarding (Status)">
              <ApplicationStatusPage />
            </RemoteRoute>
          }
        />
        <Route
          path="/application-status/:id"
          element={
            <RemoteRoute remoteName="onboarding (Status)">
              <ApplicationStatusPage />
            </RemoteRoute>
          }
        />
        <Route path="*" element={<Navigate to="/" replace />} />
      </Route>
    </Routes>
  );
}
