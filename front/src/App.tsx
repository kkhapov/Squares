import type { MouseEvent } from 'react'
import Game from './components/Game/Game.tsx'

function App() {
  if (window.location.pathname === '/game') {
    return <Game />
  }

  async function handlePlay(event: MouseEvent<HTMLAnchorElement>) {
    event.preventDefault()

    try {
      const response = await fetch('/check')
      const result = await response.json()
      console.log('check:', result)
    } catch (error) {
      console.error('check request failed:', error)
    }

    window.location.assign('/game')
  }

  return (
    <a href="/game" onClick={handlePlay}>
      Play
    </a>
  )
}

export default App
