import { useEffect, useState } from 'react'

function App() {
  const [apiStatus, setApiStatus] = useState<string>('checking...')

  useEffect(() => {
    fetch(`${import.meta.env.VITE_API_URL}/health`)
      .then(res => res.json())
      .then(data => setApiStatus(data.status))
      .catch(() => setApiStatus('unreachable'))
  }, [])

  return (
    <div style={{ padding: '2rem' }}>
      <h1>Ezra Todo</h1>
      <p>API status: <strong>{apiStatus}</strong></p>
    </div>
  )
}

export default App