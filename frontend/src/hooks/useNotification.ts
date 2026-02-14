import { useState, useCallback } from 'react'

export type NotificationSeverity = 'success' | 'error' | 'warning' | 'info'

interface Notification {
  message: string
  severity: NotificationSeverity
  open: boolean
}

export function useNotification() {
  const [notification, setNotification] = useState<Notification>({
    message: '',
    severity: 'info',
    open: false,
  })

  const notify = useCallback((message: string, severity: NotificationSeverity = 'info') => {
    setNotification({ message, severity, open: true })
  }, [])

  const handleClose = useCallback(() => {
    setNotification(prev => ({ ...prev, open: false }))
  }, [])

  return { notification, notify, handleClose }
}