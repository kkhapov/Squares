import { Color } from '../../../state/color'
import Panel from '../Panel/Panel'
import './TurnIndicator.css'
import Player from "./Player.tsx";

export interface TurnIndicatorProps {
  currentPlayer: Color
}

function TurnIndicator({ currentPlayer }: TurnIndicatorProps) {
  return (
    <Panel>
      <div className="turn-indicator">
        <Player color={Color.Red} active={currentPlayer === Color.Red} />
        <Player color={Color.Blue} active={currentPlayer === Color.Blue} />
      </div>
    </Panel>
  )
}

export default TurnIndicator
