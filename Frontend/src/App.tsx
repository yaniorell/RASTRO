import { useState } from "react";
import {
  Menu,
  X,
  Bell,
  UserRound
} from "lucide-react";

import Sidebar from "./components/Sidebar";
import Dashboard from "./components/Dashboard";

const App = () => {

  const [seccionActiva, setSeccionActiva] = useState("inicio");
  const [menuMovil, setMenuMovil] = useState(false);

  const nombresSecciones: Record<string, string> = {
    inicio: "Resumen general",
    atenciones: "Atenciones veterinarias",
    cuidados: "Registro de cuidados",
    alimentacion: "Alimentación",
    recintos: "Gestión de recintos",
    cuidadores: "Personal responsable"
  };

  const cambiarSeccion = (seccion: string) => {
    setSeccionActiva(seccion);
    setMenuMovil(false);
  };

  return (

    <div className="app-container">

      {menuMovil && (
        <div
          className="mobile-overlay"
          onClick={() => setMenuMovil(false)}
        />
      )}

      <div className={`sidebar-wrapper ${menuMovil ? "mobile-open" : ""}`}>
        <Sidebar
          seccionActiva={seccionActiva}
          cambiarSeccion={cambiarSeccion}
        />
      </div>

      <main className="main-container">

        <header className="topbar">

          <button
            className="mobile-menu-button"
            onClick={() => setMenuMovil(!menuMovil)}
          >
            {menuMovil ? <X size={21} /> : <Menu size={21} />}
          </button>

          <div className="topbar-section">
            <span>RASTRO</span>
            <span className="topbar-separator">/</span>
            <span>{nombresSecciones[seccionActiva]}</span>
          </div>

          <div className="topbar-actions">

            <button className="icon-button" aria-label="Notificaciones">
              <Bell size={19} />
            </button>

            <div className="user-profile">

              <div className="user-avatar">
                <UserRound size={19} />
              </div>

              <div className="user-information">
                <strong>Personal</strong>
                <span>Área de atención</span>
              </div>

            </div>

          </div>

        </header>

        {seccionActiva === "inicio" ? (

          <Dashboard cambiarSeccion={cambiarSeccion} />

        ) : (

          <div className="empty-section">

            <span className="panel-overline">GESTIÓN INTERNA</span>

            <h2>{nombresSecciones[seccionActiva]}</h2>

            <p>
              Esta sección estará disponible cuando desarrollemos
              sus funcionalidades.
            </p>

          </div>

        )}

      </main>

    </div>
  );
};

export default App;