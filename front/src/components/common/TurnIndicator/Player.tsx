import Square from '../../Square/Square'
import { SeatHelper } from '../../../helpers/SeatHelper'
import './Player.css'

export interface PlayerProps {
  seat: number
  active?: boolean
}

function Player({ seat, active = false }: PlayerProps) {
  const color = SeatHelper.color(seat)

  return (
    <div className="player">
      <span className="player__marker">
        {active && <Square height={12} width={12} color={color} />}
      </span>
      <span>{color}</span>
    </div>
  )
}

export default Player
