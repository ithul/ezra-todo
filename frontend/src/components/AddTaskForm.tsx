import { useState } from "react"
import { Add } from "@mui/icons-material"
import { Box, Button, Stack, TextField } from "@mui/material"

interface AddTaskFormProps {
  onAddTask: (title: string, description?: string) => void
  isLoading: boolean
}

const TITLE_MAX = 100
const DESCRIPTION_MAX = 500

// Strip HTML tags to prevent XSS in stored data
function sanitize(value: string): string {
  return value.replace(/<[^>]*>/g, '').trim()
}

export default function AddTaskForm({ onAddTask, isLoading }: AddTaskFormProps) {
  const [title, setTitle] = useState('')
  const [description, setDescription] = useState('')
  const [titleTouched, setTitleTouched] = useState(false)

  const titleError = titleTouched && !title.trim() ? 'Title is required' : null
  const isValid = title.trim().length > 0 

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault()
    setTitleTouched(true)
    if (!isValid) return

    // Sanitize inputs before sending to parent handler
    onAddTask(sanitize(title), sanitize(description) || undefined)
    setTitle('')
    setDescription('')
    setTitleTouched(false)
  }

  return (
    <Box component="form" onSubmit={handleSubmit} sx={{ mb: 3 }}>
      <Stack spacing={2}>
        <TextField
          label="Task Title"
          value={title}
          onChange={(e) => setTitle(e.target.value)}
          onBlur={() => setTitleTouched(true)}
          error={!!titleError}
          inputProps={{ maxLength: TITLE_MAX }}
          helperText={titleError || `${title.length}/${TITLE_MAX}`}
          required
          fullWidth
          disabled={isLoading}
          size="small"
        />
        <TextField
          label="Description (optional)"
          value={description}
          onChange={(e) => setDescription(e.target.value)}
          inputProps={{ maxLength: DESCRIPTION_MAX }}
          helperText={`${description.length}/${DESCRIPTION_MAX}`}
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
