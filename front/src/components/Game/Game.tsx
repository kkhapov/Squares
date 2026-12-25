import { useCallback, useEffect, useMemo, useRef, useState } from 'react'
import type { PointerEvent as ReactPointerEvent } from 'react'
import TableView from '../TableView/TableView.tsx'
import { Color } from '../../state/color'
import type { Table as TableModel } from '../../state/table'
import ProposedObjectsView from '../ProposedObjectsView/ProposedObjectsView.tsx'
import Panel from './../common/Panel/Panel'
import Header from '../common/Header/Header'
import Footer from '../common/Footer/Footer'
import TurnIndicator from '../common/TurnIndicator/TurnIndicator'
import { Configuration, ResponseError, SessionApi } from '../../api/generated'
import type { SquaresDeckPiece, SquaresState } from '../../api/generated'
import { pieceToTable, recolorTable, seatToColor, stateToTable } from '../../state/gameState.ts'
import './Game.css'

const cellSize = 64
const gameId = 'squares'

const sessionApi = new SessionApi(new Configuration({ basePath: '' }))

interface SessionStart {
  id: string
  gameState: SquaresState
}

async function startSession(): Promise<SessionStart | null> {
  try {
    const session = await sessionApi.sessionGameIdPost({ gameId })
    if (!session.id || !session.gameState) {
      throw new Error('Session response has no id or gameState')
    }

    return {
      id: session.id,
      gameState: session.gameState as SquaresState,
    }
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

function Game() {
  const [gameState, setGameState] = useState<SquaresState | null>(null)
  const [draggedObject, setDraggedObject] = useState<DraggedObject | null>(null)
  const tableElementRef = useRef<HTMLDivElement>(null)
  const activeDragRef = useRef<DraggedObject | null>(null)
  const sessionPromiseRef = useRef<Promise<SessionStart | null> | null>(null)
  const [sessionId, setSessionId] = useState<string | null>(null)
  const [finishing, setFinishing] = useState(false)
  const pointerId = draggedObject?.pointerId

  const boardTable = useMemo(
    () => (gameState ? stateToTable(gameState) : null),
    [gameState],
  )

  const currentColor = gameState
    ? seatToColor[gameState.currentPlayer]
    : Color.Red

  const deckTables = useMemo(
    () =>
      gameState
        ? (gameState.decks[gameState.currentPlayer] ?? []).map(pieceToTable)
        : [],
    [gameState],
  )

  useEffect(() => {
    let cancelled = false

    sessionPromiseRef.current ??= startSession()
    void sessionPromiseRef.current.then((session) => {
      if (!cancelled && session) {
        setSessionId(session.id)
        setGameState(session.gameState)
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
      await sessionApi.sessionSessionIdDelete({ sessionId })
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
    if (!bounds || !boardTable) return null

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
    const rowCount = boardTable.cells.length
    const columnCount = boardTable.cells[0]?.length ?? 0

    if (
      row < 0 ||
      column < 0 ||
      row + dragged.table.cells.length > rowCount ||
      column + (dragged.table.cells[0]?.length ?? 0) > columnCount
    ) {
      return null
    }

    return { table: recolorTable(dragged.table, currentColor), row, column }
  }, [boardTable, currentColor])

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

    async function submitMove(
      currentSessionId: string,
      seat: number,
      piece: SquaresDeckPiece,
      placement: TablePosition,
    ) {
      try {
        const newState = await sessionApi.sessionSessionIdMovesPost({
          sessionId: currentSessionId,
          squaresMove: {
            seat,
            x: placement.column,
            y: placement.row,
            height: piece.height,
            width: piece.width,
          },
        })

        setGameState(newState)
      } catch (error) {
        if (error instanceof ResponseError && error.response.status === 400) {
          console.error('Bad request: move is not allowed', await error.response.text())
        } else {
          console.error('Move request failed:', error)
        }
      }
    }

    function finishDragging(event: PointerEvent, shouldPlace: boolean) {
      const current = activeDragRef.current
      if (!current || event.pointerId !== current.pointerId) return

      if (shouldPlace && sessionId && gameState) {
        const placement = getPlacement(current, event.clientX, event.clientY)
        const piece = gameState.decks[gameState.currentPlayer]?.[current.index]

        if (placement && piece) {
          void submitMove(sessionId, gameState.currentPlayer, piece, placement)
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
  }, [getPlacement, pointerId, sessionId, gameState])

  if (gameState === null || boardTable === null) {
    return (
      <div className="game">
        <Header />
        <Panel>Loading...</Panel>
        <Footer />
      </div>
    )
  }

  return (
    <div className="game" data-turn={Color[currentColor].toLowerCase()}>
      <Header />
      <Panel>
        <ProposedObjectsView
          tables={deckTables}
          color={Color[currentColor]}
          onDragStart={startDragging}
        />
      </Panel>
      <Panel>
        <div className="game__board">
          <TableView
            table={boardTable}
            cellSize={cellSize}
            tableRef={tableElementRef}
            preview={draggedObject?.placement}
          />
        </div>
      </Panel>
      <div className="game__right">
        <TurnIndicator currentPlayer={currentColor} />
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
            color={Color[currentColor]}
          />
        </div>
      )}
      <Footer />
    </div>
  )
}

export default Game
