import { Color } from '../../../state/color'
import Square from '../../Square/Square'
import './Player.css'

export interface PlayerProps {
  color: Color
  active?: boolean
}

function Player({ color, active = false }: PlayerProps) {
  return (
    <div className="player">
      <span className="player__marker">
        {active && <Square height={12} width={12} color={Color[color]} />}
      </span>
      <span>{Color[color]}</span>
    </div>
  )
}

export default Player
