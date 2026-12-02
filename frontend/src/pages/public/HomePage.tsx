import { useState } from 'react'
import { HeroSection } from './home/hero-section'
import { MissionSection } from './home/mission-section'
import { OrganizationsSection } from './home/organizations-section'
import { StoriesSection } from './home/stories-section'
import { CampaignsSection } from './home/campaigns-section'
import { ImpactSection } from './home/impact-section'
import { ParticipateSection } from './home/participate-section'
import { ReportInfoModal } from './home/report-info-modal'

/** Landing pública: solo compone secciones; cada una vive en su propio archivo. */
export default function HomePage() {
  const [reportOpen, setReportOpen] = useState(false)
  const openReport = () => setReportOpen(true)

  return (
    <>
      <HeroSection onReport={openReport} />
      <MissionSection />
      <OrganizationsSection />
      <StoriesSection />
      <CampaignsSection />
      <ImpactSection />
      <ParticipateSection onReport={openReport} />
      <ReportInfoModal open={reportOpen} onOpenChange={setReportOpen} />
    </>
  )
}
