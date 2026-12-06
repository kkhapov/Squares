import Panel from '../Panel/Panel'
import TurnIndicator from './TurnIndicator'
import Player from './Player'
import './Players.css'

function Players() {
  return (
    <Panel>
      <div className="players">
        <TurnIndicator />
        <Player name="Red" />
        <Player name="Blue" />
      </div>
    </Panel>
  )
}

export default Players
