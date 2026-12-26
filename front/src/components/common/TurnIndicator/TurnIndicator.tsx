import Panel from '../Panel/Panel'
import { SeatHelper } from '../../../helpers/SeatHelper'
import './TurnIndicator.css'
import Player from "./Player.tsx";

export interface TurnIndicatorProps {
  currentPlayer: number
}

function TurnIndicator({ currentPlayer }: TurnIndicatorProps) {
  return (
    <Panel>
      <div className="turn-indicator">
        <Player
          seat={SeatHelper.RedSeat}
          active={SeatHelper.isSeat(currentPlayer, SeatHelper.RedSeat)}
        />
        <Player
          seat={SeatHelper.BlueSeat}
          active={SeatHelper.isSeat(currentPlayer, SeatHelper.BlueSeat)}
        />
      </div>
    </Panel>
  )
}

export default TurnIndicator
