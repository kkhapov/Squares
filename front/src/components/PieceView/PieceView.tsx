import type { SquaresDeckPiece } from '../../api/generated'
import { SeatHelper } from '../../helpers/SeatHelper'
import Square from '../Square/Square.tsx'

export interface PieceViewProps {
  piece: SquaresDeckPiece
  cellSize: number
}

function PieceView({ piece, cellSize }: PieceViewProps) {
  const color = SeatHelper.color(piece.seat)

  return (
    <div
      style={{
        position: 'relative',
        display: 'grid',
        gridTemplateColumns: `repeat(${piece.width}, ${cellSize}px)`,
        width: 'fit-content',
      }}
    >
      {Array.from({ length: piece.height }).flatMap((_, row) =>
        Array.from({ length: piece.width }).map((_, column) => (
          <Square
            key={`${row}-${column}`}
            height={cellSize}
            width={cellSize}
            color={color}
          />
        )),
      )}
      <div
        aria-hidden="true"
        style={{
          position: 'absolute',
          inset: 0,
          pointerEvents: 'none',
          backgroundImage:
            `repeating-linear-gradient(to right, transparent 0, transparent ${cellSize - 1}px, #000 ${cellSize - 1}px, #000 ${cellSize}px), repeating-linear-gradient(to bottom, transparent 0, transparent ${cellSize - 1}px, #000 ${cellSize - 1}px, #000 ${cellSize}px)`,
        }}
      />
    </div>
  )
}

export default PieceView
