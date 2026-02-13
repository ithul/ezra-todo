import { useState } from "react"
import { Add } from "@mui/icons-material"
import { Box, Button, Stack, TextField } from "@mui/material"

interface AddTaskFormProps {
  onAddTask: (title: string, description?: string) => void
  isLoading: boolean
}

export default function AddTaskForm({ onAddTask, isLoading }: AddTaskFormProps) {
  const [title, setTitle] = useState('')
  const [description, setDescription] = useState('')

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault()
    if (title.trim()) {
      onAddTask(title.trim(), description.trim() || undefined)
      setTitle('')
      setDescription('')
    }
  }

  return (
    <Box component="form" onSubmit={handleSubmit} sx={{ mb: 3 }}>
      <Stack spacing={2}>
        <TextField
          label="Task Title"
          value={title}
          onChange={(e) => setTitle(e.target.value)}
          required
          fullWidth
          disabled={isLoading}
          size="small"
        />
        <TextField
          label="Description (optional)"
          value={description}
          onChange={(e) => setDescription(e.target.value)}
          fullWidth
          disabled={isLoading}
          size="small"
          multiline
          rows={2}
        />
        <Button 
          type="submit" 
          variant="contained"
          startIcon={<Add />} 
          color="primary" 
          disabled={!title.trim() || isLoading}
          sx={{ alignSelf: 'flex-start' }}
        >
          Add Task
        </Button>
      </Stack>
    </Box>
  )
}
