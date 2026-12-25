import { Color } from './color.ts'
import type { Table } from './table.ts'
import type { SquaresDeckPiece, SquaresState } from '../api/generated'

export const seatToColor: Record<number, Color> = {
  0: Color.Red,
  1: Color.Blue,
}

function createEmptyTable(rows: number, columns: number): Table {
  return {
    cells: Array.from({ length: rows }, () =>
      Array.from({ length: columns }, () => ({ color: Color.White })),
    ),
  }
}

export function stateToTable(state: SquaresState): Table {
  const rows = state.board.length
  const columns = state.board[0]?.length ?? 0
  const table = createEmptyTable(rows, columns)

  for (let row = 0; row < rows; row++) {
    for (let column = 0; column < columns; column++) {
      const color = seatToColor[state.board[row][column]]
      if (color !== undefined) {
        table.cells[row][column].color = color
      }
    }
  }

  return table
}

export function pieceToTable(piece: SquaresDeckPiece): Table {
  return createEmptyTable(piece.height, piece.width)
}

export function recolorTable(table: Table, color: Color): Table {
  return {
    cells: table.cells.map((row) => row.map(() => ({ color }))),
  }
}
