import { useCallback, useEffect, useRef, useState } from 'react'
import type { PointerEvent as ReactPointerEvent } from 'react'
import TableView from '../TableView/TableView.tsx'
import { Color } from '../../state/color'
import type { Table as TableModel } from '../../state/table'
import ProposedObjectsView from '../ProposedObjectsView/ProposedObjectsView.tsx'
import Panel from './../common/Panel/Panel'
import Header from '../common/Header/Header'
import Footer from '../common/Footer/Footer'
import Players from '../common/Players/Players'
import './Game.css'

const cellSize = 64

interface TablePosition {
  table: TableModel
  row: number
  column: number
}

interface DraggedObject {
  table: TableModel
  pointerId: number
  clientX: number
  clientY: number
  offsetX: number
  offsetY: number
  placement: TablePosition | null
}

function generateRandomTable(n: number, m: number): TableModel {
  const colors = [Color.Red, Color.Blue]

  return {
    cells: Array.from({ length: n }, () =>
      Array.from({ length: m }, () => ({
        color: colors[Math.floor(Math.random() * colors.length)],
      })),
    ),
  }
}

function generateProposedTables(): TableModel[] {
  return [generateRandomTable(1, 3), generateRandomTable(2, 2)]
}

function Game() {
  const [table, setTable] = useState(() => generateRandomTable(10, 10))
  const [proposedTables] = useState(generateProposedTables)
  const [draggedObject, setDraggedObject] = useState<DraggedObject | null>(null)
  const tableElementRef = useRef<HTMLDivElement>(null)
  const activeDragRef = useRef<DraggedObject | null>(null)
  const pointerId = draggedObject?.pointerId

  const getPlacement = useCallback((
    dragged: DraggedObject,
    clientX: number,
    clientY: number,
  ): TablePosition | null => {
    const bounds = tableElementRef.current?.getBoundingClientRect()
    if (!bounds) return null

    const pointerIsOverTable =
      clientX >= bounds.left &&
      clientX < bounds.right &&
      clientY >= bounds.top &&
      clientY < bounds.bottom
    if (!pointerIsOverTable) return null

    const column = Math.round(
      (clientX - dragged.offsetX - bounds.left) / cellSize,
    )
    const row = Math.round(
      (clientY - dragged.offsetY - bounds.top) / cellSize,
    )
    const rowCount = table.cells.length
    const columnCount = table.cells[0]?.length ?? 0

    if (
      row < 0 ||
      column < 0 ||
      row + dragged.table.cells.length > rowCount ||
      column + (dragged.table.cells[0]?.length ?? 0) > columnCount
    ) {
      return null
    }

    return { table: dragged.table, row, column }
  }, [table])

  function startDragging(
    sourceTable: TableModel,
    event: ReactPointerEvent<HTMLDivElement>,
  ) {
    if (event.button !== 0) return

    event.preventDefault()

    const bounds = event.currentTarget.getBoundingClientRect()
    const draggedTable: TableModel = {
      cells: sourceTable.cells.map((row) => row.map((cell) => ({ ...cell }))),
    }
    const drag: DraggedObject = {
      table: draggedTable,
      pointerId: event.pointerId,
      clientX: event.clientX,
      clientY: event.clientY,
      offsetX: (event.clientX - bounds.left) * (cellSize / 32),
      offsetY: (event.clientY - bounds.top) * (cellSize / 32),
      placement: null,
    }

    activeDragRef.current = drag
    setDraggedObject(drag)
  }

  useEffect(() => {
    if (pointerId === undefined) return

    function handlePointerMove(event: PointerEvent) {
      const current = activeDragRef.current
      if (!current || event.pointerId !== current.pointerId) return

      const updated: DraggedObject = {
        ...current,
        clientX: event.clientX,
        clientY: event.clientY,
        placement: getPlacement(current, event.clientX, event.clientY),
      }

      activeDragRef.current = updated
      setDraggedObject(updated)
    }

    function finishDragging(event: PointerEvent, shouldPlace: boolean) {
      const current = activeDragRef.current
      if (!current || event.pointerId !== current.pointerId) return

      if (shouldPlace) {
        const placement = getPlacement(current, event.clientX, event.clientY)
        if (placement) {
          setTable((existingTable) => ({
            cells: existingTable.cells.map((row, rowIndex) =>
              row.map((cell, columnIndex) => {
                const objectRow = rowIndex - placement.row
                const objectColumn = columnIndex - placement.column

                if (
                  objectRow < 0 ||
                  objectRow >= placement.table.cells.length ||
                  objectColumn < 0 ||
                  objectColumn >= (placement.table.cells[objectRow]?.length ?? 0)
                ) {
                  return cell
                }

                return { ...placement.table.cells[objectRow][objectColumn] }
              }),
            ),
          }))
        }
      }

      activeDragRef.current = null
      setDraggedObject(null)
    }

    function handlePointerUp(event: PointerEvent) {
      finishDragging(event, true)
    }

    function handlePointerCancel(event: PointerEvent) {
      finishDragging(event, false)
    }

    window.addEventListener('pointermove', handlePointerMove)
    window.addEventListener('pointerup', handlePointerUp)
    window.addEventListener('pointercancel', handlePointerCancel)

    return () => {
      window.removeEventListener('pointermove', handlePointerMove)
      window.removeEventListener('pointerup', handlePointerUp)
      window.removeEventListener('pointercancel', handlePointerCancel)
    }
  }, [getPlacement, pointerId])

  return (
    <div className="game">
      <Header />
      <Panel>
        <ProposedObjectsView
          tables={proposedTables}
          onDragStart={startDragging}
        />
      </Panel>
      <Panel>
        <div className="game__board">
          <TableView
            table={table}
            cellSize={cellSize}
            tableRef={tableElementRef}
            preview={draggedObject?.placement}
          />
        </div>
      </Panel>
      <Players />
      {draggedObject && !draggedObject.placement && (
        <div
          aria-hidden="true"
          style={{
            position: 'fixed',
            left: draggedObject.clientX - draggedObject.offsetX,
            top: draggedObject.clientY - draggedObject.offsetY,
            zIndex: 1000,
            pointerEvents: 'none',
          }}
        >
          <TableView table={draggedObject.table} cellSize={cellSize} />
        </div>
      )}
      <Footer />
    </div>
  )
}

export default Game
