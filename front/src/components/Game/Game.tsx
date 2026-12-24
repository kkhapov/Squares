import { useCallback, useEffect, useRef, useState } from 'react'
import type { PointerEvent as ReactPointerEvent } from 'react'
import TableView from '../TableView/TableView.tsx'
import { Color } from '../../state/color'
import type { Table as TableModel } from '../../state/table'
import ProposedObjectsView from '../ProposedObjectsView/ProposedObjectsView.tsx'
import Panel from './../common/Panel/Panel'
import Header from '../common/Header/Header'
import Footer from '../common/Footer/Footer'
import TurnIndicator from '../common/TurnIndicator/TurnIndicator'
import { createGameState, generateObject, recolorTable } from '../../state/gameState.ts'
import type { GameState } from '../../state/gameState.ts'
import './Game.css'

const cellSize = 64
const gameId = 'squares'

async function startSession(): Promise<string | null> {
  try {
    const response = await fetch(`/session/${gameId}`, { method: 'POST' })
    if (!response.ok) {
      throw new Error(`HTTP ${response.status}`)
    }

    const session = (await response.json()) as { id: string }
    return session.id
  } catch (error) {
    console.error('start session failed:', error)
    return null
  }
}

interface TablePosition {
  table: TableModel
  row: number
  column: number
}

interface DraggedObject {
  table: TableModel
  index: number
  pointerId: number
  clientX: number
  clientY: number
  offsetX: number
  offsetY: number
  placement: TablePosition | null
}

function placeObject(board: TableModel, placement: TablePosition): TableModel {
  return {
    cells: board.cells.map((row, rowIndex) =>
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
  }
}

function Game() {
  const [gameState, setGameState] = useState<GameState>(createGameState)
  const { table, currentPlayer, decks } = gameState
  const [draggedObject, setDraggedObject] = useState<DraggedObject | null>(null)
  const tableElementRef = useRef<HTMLDivElement>(null)
  const activeDragRef = useRef<DraggedObject | null>(null)
  const sessionPromiseRef = useRef<Promise<string | null> | null>(null)
  const [sessionId, setSessionId] = useState<string | null>(null)
  const [finishing, setFinishing] = useState(false)
  const pointerId = draggedObject?.pointerId

  useEffect(() => {
    let cancelled = false

    sessionPromiseRef.current ??= startSession()
    void sessionPromiseRef.current.then((id) => {
      if (!cancelled) {
        setSessionId(id)
      }
    })

    return () => {
      cancelled = true
    }
  }, [])

  async function handleFinish() {
    if (sessionId === null || finishing) return

    setFinishing(true)
    try {
      const response = await fetch(`/session/${sessionId}`, { method: 'DELETE' })
      if (!response.ok) {
        throw new Error(`HTTP ${response.status}`)
      }

      window.location.assign('/')
    } catch (error) {
      console.error('end session failed:', error)
      setFinishing(false)
    }
  }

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

    return { table: recolorTable(dragged.table, currentPlayer), row, column }
  }, [table, currentPlayer])

  function startDragging(
    sourceTable: TableModel,
    sourceIndex: number,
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
      index: sourceIndex,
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
          const newObject = generateObject()

          setGameState((state) => {
            const nextPlayer =
              state.currentPlayer === Color.Red ? Color.Blue : Color.Red

            return {
              ...state,
              table: placeObject(state.table, placement),
              currentPlayer: nextPlayer,
              decks: {
                ...state.decks,
                [state.currentPlayer]: state.decks[state.currentPlayer].map(
                  (item, index) =>
                    index === current.index ? newObject : item,
                ),
              },
            }
          })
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
    <div className="game" data-turn={Color[currentPlayer].toLowerCase()}>
      <Header />
      <Panel>
        <ProposedObjectsView
          tables={decks[currentPlayer]}
          color={Color[currentPlayer]}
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
      <div className="game__right">
        <TurnIndicator currentPlayer={currentPlayer} />
        <button
          type="button"
          className="game__finish"
          onClick={handleFinish}
          disabled={sessionId === null || finishing}
        >
          Finish
        </button>
      </div>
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
          <TableView
            table={draggedObject.table}
            cellSize={cellSize}
            color={Color[currentPlayer]}
          />
        </div>
      )}
      <Footer />
    </div>
  )
}

export default Game
