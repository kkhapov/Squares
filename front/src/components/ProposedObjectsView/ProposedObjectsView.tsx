import type { PointerEvent as ReactPointerEvent } from 'react'
import type { Table } from '../../state/table'
import TableView from '../TableView/TableView.tsx'

export interface ProposedObjectsViewProps {
  tables: Table[]
  color: string
  gap?: number
  onDragStart: (
    table: Table,
    index: number,
    event: ReactPointerEvent<HTMLDivElement>,
  ) => void
}

function ProposedObjectsView({
  tables,
  color,
  gap = 16,
  onDragStart,
}: ProposedObjectsViewProps) {
  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap }}>
      {tables.map((table, tableIndex) => (
        <div
          key={tableIndex}
          onPointerDown={(event) => onDragStart(table, tableIndex, event)}
          style={{ width: 'fit-content', touchAction: 'none' }}
        >
          <TableView table={table} cellSize={32} color={color} />
        </div>
      ))}
    </div>
  )
}

export default ProposedObjectsView
