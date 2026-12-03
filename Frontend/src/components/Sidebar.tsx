import {
  LayoutDashboard,
  Stethoscope,
  HeartPulse,
  Utensils,
  Warehouse,
  Users,
  PawPrint,
  Leaf
} from "lucide-react";

interface SidebarProps {
  seccionActiva: string;
  cambiarSeccion: (seccion: string) => void;
}

const Sidebar = ({ seccionActiva, cambiarSeccion }: SidebarProps) => {

  const opciones = [
    { id: "inicio", nombre: "Resumen", icono: LayoutDashboard },
    { id: "atenciones", nombre: "Atenciones", icono: Stethoscope },
    { id: "cuidados", nombre: "Cuidados", icono: HeartPulse },
    { id: "alimentacion", nombre: "Alimentación", icono: Utensils },
    { id: "recintos", nombre: "Recintos", icono: Warehouse },
    { id: "cuidadores", nombre: "Personal", icono: Users }
  ];

  return (
    <aside className="sidebar">

      <div className="sidebar-brand">
        <div className="brand-icon">
          <Leaf size={23} />
        </div>

        <div>
          <h1>RASTRO</h1>
          <span>Gestión y conservación</span>
        </div>
      </div>

      <div className="sidebar-divider"></div>

      <div className="sidebar-section">
        <span className="section-label">GESTIÓN INTERNA</span>

        <nav className="sidebar-nav">
          {opciones.map((opcion) => {
            const Icono = opcion.icono;

            return (
              <button
                key={opcion.id}
                className={`nav-item ${
                  seccionActiva === opcion.id ? "active" : ""
                }`}
                onClick={() => cambiarSeccion(opcion.id)}
              >
                <Icono size={19} strokeWidth={1.7} />
                <span>{opcion.nombre}</span>
              </button>
            );
          })}
        </nav>
      </div>

      <div className="sidebar-bottom">

        <div className="sidebar-info">
          <PawPrint size={19} />
          <div>
            <strong>Atención animal</strong>
            <span>Módulo de gestión</span>
          </div>
        </div>

        <div className="sidebar-version">
          RASTRO · Sistema interno
        </div>

      </div>

    </aside>
  );
};

export default Sidebar;