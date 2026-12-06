import type { ReactNode } from 'react'
import './Panel.css'

export interface PanelProps {
  children: ReactNode
}

function Panel({ children }: PanelProps) {
  return <div className="panel">{children}</div>
}

export default Panel
