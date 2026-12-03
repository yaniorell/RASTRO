import {
  PawPrint,
  Stethoscope,
  HeartPulse,
  ClipboardList,
  ArrowUpRight,
  Clock3,
  CalendarDays,
  Utensils,
  Plus,
  ChevronRight
} from "lucide-react";

interface DashboardProps {
  cambiarSeccion: (seccion: string) => void;
}

const Dashboard = ({ cambiarSeccion }: DashboardProps) => {

  const actividades = [
    {
      animal: "Jaguar",
      codigo: "ANI-001",
      actividad: "Control veterinario",
      responsable: "Personal veterinario",
      hora: "09:30",
      estado: "Completado"
    },
    {
      animal: "Mono araña",
      codigo: "ANI-014",
      actividad: "Registro de alimentación",
      responsable: "Personal cuidador",
      hora: "10:15",
      estado: "Completado"
    },
    {
      animal: "Oso andino",
      codigo: "ANI-008",
      actividad: "Evaluación de salud",
      responsable: "Personal veterinario",
      hora: "11:00",
      estado: "Pendiente"
    }
  ];

  return (
    <div className="dashboard">

      {/* ENCABEZADO */}

      <header className="page-heading">

        <div>
          <div className="breadcrumb">
            Gestión interna <span>/</span> Atención y cuidado
          </div>

          <h2>Resumen general</h2>

          <p>
            Seguimiento de las actividades de atención y cuidado animal.
          </p>
        </div>

        <div className="heading-date">
          <CalendarDays size={17} />
          <span>
            {new Date().toLocaleDateString("es-BO", {
              day: "numeric",
              month: "long",
              year: "numeric"
            })}
          </span>
        </div>

      </header>

      {/* BIENVENIDA */}

      <section className="welcome-section">

        <div className="welcome-content">
          <span className="welcome-label">PANEL DE CONTROL</span>

          <h3>El cuidado comienza con un buen seguimiento.</h3>

          <p>
            Consulta los registros, supervisa las actividades
            y mantén organizada la atención de los animales.
          </p>
        </div>

        <div className="welcome-decoration">
          <PawPrint size={100} strokeWidth={0.8} />
        </div>

      </section>

      {/* INDICADORES */}

      <section className="metrics-grid">

        <article className="metric-card">

          <div className="metric-top">
            <span>Animales bajo cuidado</span>
            <PawPrint size={19} />
          </div>

          <div className="metric-number">24</div>

          <span className="metric-description">
            Animales registrados
          </span>

        </article>

        <article className="metric-card">

          <div className="metric-top">
            <span>Atenciones veterinarias</span>
            <Stethoscope size={19} />
          </div>

          <div className="metric-number">18</div>

          <span className="metric-description">
            Registros realizados
          </span>

        </article>

        <article className="metric-card">

          <div className="metric-top">
            <span>Cuidados registrados</span>
            <HeartPulse size={19} />
          </div>

          <div className="metric-number">12</div>

          <span className="metric-description">
            Actividades registradas
          </span>

        </article>

        <article className="metric-card metric-highlight">

          <div className="metric-top">
            <span>Registros pendientes</span>
            <ClipboardList size={19} />
          </div>

          <div className="metric-number">06</div>

          <span className="metric-description">
            Requieren seguimiento
          </span>

        </article>

      </section>

      {/* CONTENIDO PRINCIPAL */}

      <div className="dashboard-columns">

        <section className="content-panel activity-panel">

          <div className="panel-heading">

            <div>
              <span className="panel-overline">SEGUIMIENTO</span>
              <h3>Actividad reciente</h3>
            </div>

            <button className="text-button">
              Ver historial <ArrowUpRight size={16} />
            </button>

          </div>

          <div className="activity-table">

            <div className="table-header">
              <span>ANIMAL</span>
              <span>ACTIVIDAD</span>
              <span>HORA</span>
              <span>ESTADO</span>
            </div>

            {actividades.map((actividad, index) => (

              <div className="activity-row" key={index}>

                <div className="animal-cell">
                  <strong>{actividad.animal}</strong>
                  <span>{actividad.codigo}</span>
                </div>

                <div className="activity-cell">
                  {actividad.actividad}
                  <span>{actividad.responsable}</span>
                </div>

                <span className="activity-time">
                  <Clock3 size={14} />
                  {actividad.hora}
                </span>

                <span className={`status ${
                  actividad.estado === "Completado"
                    ? "status-completed"
                    : "status-pending"
                }`}>
                  {actividad.estado}
                </span>

              </div>

            ))}

          </div>

        </section>

        {/* ACCESOS RÁPIDOS */}

        <section className="content-panel shortcuts-panel">

          <div className="panel-heading">
            <div>
              <span className="panel-overline">GESTIÓN</span>
              <h3>Accesos rápidos</h3>
            </div>
          </div>

          <button
            className="shortcut-item"
            onClick={() => cambiarSeccion("atenciones")}
          >
            <div className="shortcut-icon">
              <Stethoscope size={19} />
            </div>

            <div>
              <strong>Atención veterinaria</strong>
              <span>Consultar y registrar atenciones</span>
            </div>

            <ChevronRight size={18} />
          </button>

          <button
            className="shortcut-item"
            onClick={() => cambiarSeccion("cuidados")}
          >
            <div className="shortcut-icon">
              <HeartPulse size={19} />
            </div>

            <div>
              <strong>Registrar cuidados</strong>
              <span>Actividades de cuidado animal</span>
            </div>

            <ChevronRight size={18} />
          </button>

          <button
            className="shortcut-item"
            onClick={() => cambiarSeccion("alimentacion")}
          >
            <div className="shortcut-icon">
              <Utensils size={19} />
            </div>

            <div>
              <strong>Alimentación</strong>
              <span>Consultar registros alimenticios</span>
            </div>

            <ChevronRight size={18} />
          </button>

          <button
            className="shortcut-item"
            onClick={() => cambiarSeccion("recintos")}
          >
            <div className="shortcut-icon">
              <Plus size={19} />
            </div>

            <div>
              <strong>Gestionar recintos</strong>
              <span>Consultar espacios asignados</span>
            </div>

            <ChevronRight size={18} />
          </button>

        </section>

      </div>

      {/* PIE DE PÁGINA */}

      <footer className="dashboard-footer">
        <span>RASTRO · Atención y cuidado animal</span>
        <span>Sistema de gestión interna</span>
      </footer>

    </div>
  );
};

export default Dashboard;