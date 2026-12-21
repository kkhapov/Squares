import { Color } from './color.ts'
import type { Table } from './table.ts'

export type PlayerColor = Color.Red | Color.Blue

export const boardSize = 10
export const deckSize = 3

function randomSize(): number {
  return 1 + Math.floor(Math.random() * 4)
}

function generateEmptyTable(n: number, m: number): Table {
  return {
    cells: Array.from({ length: n }, () =>
      Array.from({ length: m }, () => ({ color: Color.White })),
    ),
  }
}

export function generateObject(): Table {
  return generateEmptyTable(randomSize(), randomSize())
}

function generateDeck(): Table[] {
  return Array.from({ length: deckSize }, () => generateObject())
}

export function recolorTable(table: Table, color: Color): Table {
  return {
    cells: table.cells.map((row) => row.map(() => ({ color }))),
  }
}

export interface GameState {
  table: Table
  currentPlayer: PlayerColor
  decks: Record<PlayerColor, Table[]>
}

export function createGameState(): GameState {
  return {
    table: generateEmptyTable(boardSize, boardSize),
    currentPlayer: Color.Red,
    decks: {
      [Color.Red]: generateDeck(),
      [Color.Blue]: generateDeck(),
    },
  }
}
