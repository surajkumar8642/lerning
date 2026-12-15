import { useState } from 'react';

export default function App() {
  const [message, setMessage] = useState('');
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');

  async function loadMessage() {
    setLoading(true);
    setError('');

    try {
      const response = await fetch('http://localhost:5000/api/hello');
      if (!response.ok) throw new Error('API request failed');
      const data = await response.json();
      setMessage(data.message);
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setLoading(false);
    }
  }

  return (
    <main>
      <h1>React API Demo</h1>
      <button onClick={loadMessage} disabled={loading}>
        {loading ? 'Loading...' : 'Call API'}
      </button>
      <p>{message}</p>
      <p>{error}</p>
    </main>
  );
}
