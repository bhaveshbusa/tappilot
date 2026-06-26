import { NavLink, Outlet } from "react-router-dom";

export function ShellLayout() {
  return (
    <div className="shell">
      <header className="shell__header">
        <div className="shell__header-inner">
          <NavLink to="/" className="shell__brand">
            TapPilot
          </NavLink>
          <nav className="shell__nav">
            <NavLink
              to="/"
              end
              className={({ isActive }) =>
                isActive ? "shell__nav-link shell__nav-link--active" : "shell__nav-link"
              }
            >
              Home
            </NavLink>
            <NavLink
              to="/apply"
              className={({ isActive }) =>
                isActive ? "shell__nav-link shell__nav-link--active" : "shell__nav-link"
              }
            >
              Apply
            </NavLink>
            <NavLink
              to="/application-status"
              className={({ isActive }) =>
                isActive ? "shell__nav-link shell__nav-link--active" : "shell__nav-link"
              }
            >
              Application Status
            </NavLink>
            <NavLink
              to="/spend"
              className={({ isActive }) =>
                isActive ? "shell__nav-link shell__nav-link--active" : "shell__nav-link"
              }
            >
              Spend &amp; Rewards
            </NavLink>
          </nav>
        </div>
      </header>
      <main className="shell__main">
        <Outlet />
      </main>
    </div>
  );
}
