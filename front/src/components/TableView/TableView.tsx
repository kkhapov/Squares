import type { Ref } from 'react'
import type { Table } from '../../state/table'
import { Color } from '../../state/color'
import Square from '../Square/Square.tsx'

interface TablePreview {
  table: Table
  row: number
  column: number
}

export interface TableProps {
  table: Table
  cellSize: number
  preview?: TablePreview | null
  tableRef?: Ref<HTMLDivElement>
  color?: string
}

function renderCells(table: Table, cellSize: number, color?: string) {
  return table.cells.map((row, rowIndex) =>
    row.map((cell, columnIndex) => (
      <Square
        key={`${rowIndex}-${columnIndex}`}
        height={cellSize}
        width={cellSize}
        color={color ?? Color[cell.color]}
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

function renderGrid(table: Table, cellSize: number, color?: string) {
  return (
    <div
      style={{
        display: 'grid',
        gridTemplateColumns: `repeat(${table.cells[0]?.length ?? 0}, ${cellSize}px)`,
      }}
    >
      {renderCells(table, cellSize, color)}
    </div>
  )
}

function renderPreview(
  placement: TablePreview,
  cellSize: number,
  color?: string,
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
      <TableView
        table={placement.table}
        cellSize={cellSize}
        color={color}
      />
    </div>
  )
}

function TableView({
  table,
  cellSize,
  preview,
  tableRef,
  color,
}: TableProps) {
  return (
    <div
      ref={tableRef}
      style={{
        position: 'relative',
        width: 'fit-content',
      }}
    >
      {renderGrid(table, cellSize, color)}
      {preview && renderPreview(preview, cellSize, color)}
      {renderGridOverlay(cellSize)}
    </div>
  )
}

export default TableView
