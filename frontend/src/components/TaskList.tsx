import {List, Typography} from '@mui/material'
import type { Task, FilterType } from '../types/task'
import TaskItem from './TaskItem'

interface TaskListProps {
  tasks: Task[]
  filter: FilterType
  onToggleTask: (task: Task) => void
  onDeleteTask: (id: number) => void
  onEditTask: (id: number, title: string, description?: string) => void
}

export default function TaskList({ tasks, filter, onToggleTask, onDeleteTask, onEditTask }: TaskListProps) {
  const filteredTasks = tasks.filter(task => {
    if (filter === 'active') return !task.isCompleted
    if (filter === 'completed') return task.isCompleted
    return true
  })

  if (filteredTasks.length === 0) {
    return (
      <Typography variant="body1" color="text.secondary" align="center" sx={{ mt: 4 }}>
        No tasks to display.
      </Typography>
    )
  }

  return (
    <List disablePadding>
      {filteredTasks.map(task => (
        <TaskItem 
          key={task.id} 
          task={task} 
          onToggle={onToggleTask} 
          onDelete={onDeleteTask} 
          onEdit={onEditTask} 
        />
      ))}
    </List>
  )
}