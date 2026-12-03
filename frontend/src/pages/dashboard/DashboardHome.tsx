import { PageHeader } from '@/components/shared/page-header'
import { SampleDataBadge } from '@/components/shared/sample-data-badge'
import { useOutletContext } from 'react-router-dom'
import type { UsuarioSesion } from '@/types/auth'
import { ActivityChart } from './home/activity-chart'
import { AnimalsUnderCare } from './home/animals-under-care'
import { KpiCards } from './home/kpi-cards'
import { QuickAccess } from './home/quick-access'
import { RecentActivity } from './home/recent-activity'
import { TasksPanel } from './home/tasks-panel'

function greeting() {
  const h = new Date().getHours()
  return h < 12 ? 'Buenos días' : h < 19 ? 'Buenas tardes' : 'Buenas noches'
}

/** Panel general de demostración. Cada bloque vive en ./home/ y usará su servicio real más adelante. */
export default function DashboardHome() {
  const { user } = useOutletContext<{ user: UsuarioSesion }>()
  const firstName = user.nombre.split(' ')[0]
  return (
    <>
      <PageHeader
        title={`${greeting()}, ${firstName}`}
        description="Así está hoy el refugio."
        meta={<SampleDataBadge />}
      />
      <div className="flex flex-col gap-6">
        <KpiCards />
        <QuickAccess />
        <div className="grid grid-cols-1 gap-6 xl:grid-cols-12">
          <div className="xl:col-span-7">
            <ActivityChart />
          </div>
          <div className="xl:col-span-5">
            <TasksPanel />
          </div>
          <div className="xl:col-span-7">
            <AnimalsUnderCare />
          </div>
          <div className="xl:col-span-5">
            <RecentActivity />
          </div>
        </div>
      </div>
    </>
  )
}
