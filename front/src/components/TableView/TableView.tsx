import type { Ref } from 'react'
import type { SquaresDeckPiece, SquaresState } from '../../api/generated'
import { SeatHelper } from '../../helpers/SeatHelper'
import Square from '../Square/Square.tsx'
import PieceView from '../PieceView/PieceView.tsx'

interface TablePreview {
  piece: SquaresDeckPiece
  row: number
  column: number
}

export interface TableProps {
  state: SquaresState
  cellSize: number
  preview?: TablePreview | null
  tableRef?: Ref<HTMLDivElement>
}

function renderCells(state: SquaresState, cellSize: number) {
  return state.board.map((row, rowIndex) =>
    row.map((cell, columnIndex) => (
      <Square
        key={`${rowIndex}-${columnIndex}`}
        height={cellSize}
        width={cellSize}
        color={SeatHelper.color(cell)}
      />
    )),
  )
}

function renderGridOverlay(cellSize: number) {
  const lineStart = cellSize - 1

  return (
    <div
      aria-hidden="true"
      style={{
        position: 'absolute',
        inset: 0,
        pointerEvents: 'none',
        backgroundImage:
          `repeating-linear-gradient(to right, transparent 0, transparent ${lineStart}px, #000 ${lineStart}px, #000 ${cellSize}px), repeating-linear-gradient(to bottom, transparent 0, transparent ${lineStart}px, #000 ${lineStart}px, #000 ${cellSize}px)`,
      }}
    />
  )
}

function renderGrid(state: SquaresState, cellSize: number) {
  return (
    <div
      style={{
        display: 'grid',
        gridTemplateColumns: `repeat(${state.board[0]?.length ?? 0}, ${cellSize}px)`,
      }}
    >
      {renderCells(state, cellSize)}
    </div>
  )
}

function renderPreview(
  placement: TablePreview,
  cellSize: number,
) {
  return (
    <div
      style={{
        position: 'absolute',
        left: placement.column * cellSize,
        top: placement.row * cellSize,
        pointerEvents: 'none',
      }}
    >
      <PieceView piece={placement.piece} cellSize={cellSize} />
    </div>
  )
}

function TableView({
  state,
  cellSize,
  preview,
  tableRef,
}: TableProps) {
  return (
    <div
      ref={tableRef}
      style={{
        position: 'relative',
        width: 'fit-content',
      }}
    >
      {renderGrid(state, cellSize)}
      {preview && renderPreview(preview, cellSize)}
      {renderGridOverlay(cellSize)}
    </div>
  )
}

export default TableView
