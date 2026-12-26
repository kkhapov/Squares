import type { PointerEvent as ReactPointerEvent } from 'react'
import type { SquaresDeckPiece } from '../../api/generated'
import PieceView from '../PieceView/PieceView.tsx'

export interface ProposedObjectsViewProps {
  pieces: SquaresDeckPiece[]
  gap?: number
  onDragStart: (
    piece: SquaresDeckPiece,
    index: number,
    event: ReactPointerEvent<HTMLDivElement>,
  ) => void
}

function ProposedObjectsView({
  pieces,
  gap = 16,
  onDragStart,
}: ProposedObjectsViewProps) {
  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap }}>
      {pieces.map((piece, pieceIndex) => (
        <div
          key={pieceIndex}
          onPointerDown={(event) => onDragStart(piece, pieceIndex, event)}
          style={{ width: 'fit-content', touchAction: 'none' }}
        >
          <PieceView piece={piece} cellSize={32} />
        </div>
      ))}
    </div>
  )
}

export default ProposedObjectsView
