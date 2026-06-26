import { StrictMode } from "react";
import { createRoot } from "react-dom/client";
import { BrowserRouter, Link, Route, Routes } from "react-router-dom";
import "shared-ui/styles.css";
import ApplyPage from "./ApplyPage";
import ApplicationStatusPage from "./ApplicationStatusPage";
import "./standalone.css";

createRoot(document.getElementById("root")!).render(
  <StrictMode>
    <BrowserRouter>
      <div className="standalone">
        <header className="standalone__header">
          <span className="standalone__brand">TapPilot Onboarding (standalone)</span>
          <nav className="standalone__nav">
            <Link to="/">Apply</Link>
            <Link to="/status">Status lookup</Link>
          </nav>
        </header>
        <main className="standalone__main">
          <Routes>
            <Route path="/" element={<ApplyPage />} />
            <Route path="/status" element={<ApplicationStatusPage />} />
            <Route
              path="/application-status/:id"
              element={<ApplicationStatusPage />}
            />
          </Routes>
        </main>
      </div>
    </BrowserRouter>
  </StrictMode>,
);
