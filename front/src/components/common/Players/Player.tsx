export interface PlayerProps {
  name: string
}

function Player({ name }: PlayerProps) {
  return <div>{name}</div>
}

export default Player
