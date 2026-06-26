import { StrictMode } from "react";
import { createRoot } from "react-dom/client";
import { BrowserRouter, Route, Routes } from "react-router-dom";
import "shared-ui/styles.css";
import SpendPage from "./SpendPage";
import "./standalone.css";

createRoot(document.getElementById("root")!).render(
  <StrictMode>
    <BrowserRouter>
      <div className="standalone">
        <header className="standalone__header">
          <span className="standalone__brand">
            TapPilot Spend &amp; Rewards (standalone)
          </span>
        </header>
        <main className="standalone__main">
          <Routes>
            <Route path="*" element={<SpendPage />} />
          </Routes>
        </main>
      </div>
    </BrowserRouter>
  </StrictMode>,
);
