import { useState } from "react"
import {
  Checkbox, IconButton, ListItem, ListItemText, 
  Typography, TextField, Button, Stack
} from "@mui/material"
import type { Task } from "../types/task"
import { Delete } from "@mui/icons-material"
import { Edit } from "@mui/icons-material"

interface TaskItemProps {
  task: Task
  onToggle: (task: Task) => void
  onDelete: (id: number) => void
  onEdit: (id: number, title: string, description?: string) => void
}

export default function TaskItem({ task, onToggle, onDelete, onEdit }: TaskItemProps) {
  const [isEditing, setIsEditing] = useState(false)
  const [editTitle, setEditTitle] = useState(task.title)
  const [editDescription, setEditDescription] = useState(task.description ?? '')

  const handleSave = () => {
    if(!editTitle.trim()) return // prevent saving empty title
    onEdit(task.id, editTitle.trim(), editDescription.trim() || undefined)
    setIsEditing(false)
  }

  const handleCancel = () => {
    setEditTitle(task.title)
    setEditDescription(task.description ?? '')
    setIsEditing(false)
  }

  const handleKeyDown = (e: React.KeyboardEvent) => {
    if (e.key === 'Enter') {
      e.preventDefault()
      handleSave()
    } else if (e.key === 'Escape') {
      e.preventDefault()
      handleCancel()
    }
  }

  if (isEditing) {
    const isValid = editTitle.trim().length > 0
    const titleError = !isValid ? 'Title is required' : null

    return (
      <ListItem disablePadding sx={styles.editListItem}>
        <Stack spacing={1} width="100%">
          <TextField value={editTitle} size="small" fullWidth autoFocus required
            label="Title"
            onKeyDown={handleKeyDown}
            onChange={e => setEditTitle(e.target.value)}
            error={!!titleError}
            helperText={titleError || `${editTitle.length}/100`}
            inputProps={{ maxLength: 100 }}
          />
          <TextField value={editDescription} size="small" fullWidth multiline rows={2}
            label="Description (optional)" 
            onKeyDown={handleKeyDown}
            onChange={e => setEditDescription(e.target.value)}
            helperText={`${editDescription.length}/500`}
            inputProps={{ maxLength: 500 }}
            
          />
          <Stack direction="row" spacing={1}>
            <Button size="small" variant="contained" onClick={handleSave} disabled={!isValid}>
              Save
            </Button>
            <Button size="small" variant="outlined" onClick={handleCancel}>
              Cancel
            </Button>
          </Stack>
        </Stack>
      </ListItem>
    )
  }

  return (
    <ListItem
      disablePadding
      sx={styles.listItem}
      secondaryAction={
        <Stack direction="row">
          <IconButton
            edge="end"
            onClick={() => setIsEditing(true)}
            aria-label={`edit-${task.id}`}
          >
            <Edit />
          </IconButton>
          <IconButton
            edge="end"
            onClick={() => onDelete(task.id)}
            aria-label={`delete-${task.id}`}
          >
            <Delete />
          </IconButton>
        </Stack>
      }
    >
      <Checkbox
        color="primary"
        checked={task.isCompleted}
        onChange={() => onToggle(task)}
        aria-label={`complete-${task.id}`}
      />
      
      <ListItemText
        primary={
          <Typography
            sx={styles.listItemText(task.isCompleted)}
          >
            {task.title}
          </Typography>
        }
        secondary={task.description}
      />
    </ListItem>
  )
}

// styles for TaskItem component
const styles = {
  listItem: {
    borderRadius: 1,
    mb: 0.5,
    px: 1,
    '&:hover': { backgroundColor: 'action.hover' },
  },
  editListItem: {
    borderRadius: 1,
    mb: 0.5,
    px: 1,
    py: 1,
  },
  checkbox: {
    color: 'primary.main',
  },
  listItemText: (isCompleted: boolean) => ({
    textDecoration: isCompleted ? 'line-through' : 'none',
    color: isCompleted ? 'text.disabled' : 'text.primary',
  })
}
