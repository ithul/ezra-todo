import {Checkbox, IconButton, ListItem, ListItemText, Typography } from "@mui/material"
import type { Task } from "../types/task"
import { Delete } from "@mui/icons-material"

interface TaskItemProps {
  task: Task
  onToggle: (task: Task) => void
  onDelete: (id: number) => void
}

export default function TaskItem({ task, onToggle, onDelete }: TaskItemProps) {
  return (
    <ListItem
      disablePadding
      sx={styles.listItem}
      secondaryAction={
        <IconButton edge="end" aria-label="delete" onClick={() => onDelete(task.id)}>
          <Delete />
        </IconButton>
      }
    >
      <Checkbox
        color="primary"
        checked={task.isCompleted}
        onChange={() => onToggle(task)}
        slotProps={{ input: { 'aria-label': `Mark ${task.title} as complete` } }}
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
  checkbox: {
    color: 'primary.main',
  },
  listItemText: (isCompleted: boolean) => ({
    textDecoration: isCompleted ? 'line-through' : 'none',
    color: isCompleted ? 'text.disabled' : 'text.primary',
  }),

}