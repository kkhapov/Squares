import type { CSSProperties } from 'react'

export interface SquareProps {
  height: CSSProperties['height']
  width: CSSProperties['width']
  color?: string
}

function Square({ height, width, color = '#fff' }: SquareProps) {
  return (
    <svg
      xmlns="http://www.w3.org/2000/svg"
      width={width}
      height={height}
      viewBox="0 0 16 16"
      style={{ display: 'block' }}
    >
      <rect width="16" height="16" fill={color} />
    </svg>
  )
}

export default Square
