import Game from './components/Game/Game.tsx'

function App() {
  if (window.location.pathname === '/game') {
    return <Game />
  }

  return <a href="/game">Play</a>
}

export default App
