// src/hooks/useSession.ts
import { useState, useEffect } from 'react'
import { v4 as uuidv4 } from 'uuid'

export const useSession = () => {
  const [sessionId, setSessionId] = useState<string | null>(null)

  useEffect(() => {
    let id = localStorage.getItem('sessionId')
    if (!id) {
      id = uuidv4() // Generate random UUID for session
      localStorage.setItem('sessionId', id)
    }
    setSessionId(id)
  }, [])

  return sessionId
}