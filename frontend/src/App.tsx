import { useState } from 'react'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import {
  Container, Paper, Typography, Tabs, Tab, Divider,
  Alert, CircularProgress, Box
} from '@mui/material'
import AddTaskForm from './components/AddTaskForm'
import TaskList from './components/TaskList'
import { fetchTasks, createTask, updateTask, deleteTask } from './api/tasks'
import type { Task, FilterType } from './types/task'

export default function App() {
  const [filter, setFilter] = useState<FilterType>('all')
  const queryClient = useQueryClient()

  // Fetch tasks using React Query
  const { data: tasks = [], isLoading, isError } = useQuery({
    queryKey: ['tasks'],
    queryFn: fetchTasks,
  })

  // Mutation for adding a task
  const addTaskMutation = useMutation({
    mutationFn: createTask,
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['tasks'] }),
  })

  // Mutation for editing a task
  const editTaskMutation = useMutation({
    mutationFn: ({ id, title, description }: { id: number; title: string; description?: string }) =>
    updateTask(id, { title, description }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['tasks'] }),
  })

  // Mutation for updating a task
  const updateTaskMutation = useMutation({
    mutationFn: (task: Task) => updateTask(task.id, { isCompleted: !task.isCompleted }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['tasks'] }),
  })

  // Mutation for deleting a task
  const deleteTaskMutation = useMutation({
    mutationFn: deleteTask,
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['tasks'] }),
  })

  const isMutating = addTaskMutation.isPending || updateTaskMutation.isPending || deleteTaskMutation.isPending

  return (
    <Container maxWidth="sm" sx={{ py: 4 }}>
      <Paper elevation={2} sx={{ p: 4, borderRadius: 2 }}>
        <Typography variant="h4" component="h1" align="center" gutterBottom fontWeight={600}>
          My Tasks
        </Typography>

        <AddTaskForm 
          onAddTask={(title, description) => addTaskMutation.mutate({ title, description })} 
          isLoading={isMutating}
        />

        <Divider sx={{ my: 3 }} />

        <Tabs
          value={filter}
          onChange={(_, newValue) => setFilter(newValue)}
          sx={{ mb:2 }}
        >
          <Tab label="All" value="all" />
          <Tab label="Active" value="active" />
          <Tab label="Completed" value="completed" />
        </Tabs>

        {isLoading ? (
          <Box display="flex" justifyContent="center" py={4}>
            <CircularProgress />
          </Box>
        ) : isError ? (
          <Alert severity="error">Failed to load tasks. Please try again.</Alert>
        ) : (
          <TaskList
            tasks={tasks}
            filter={filter}
            onToggleTask={(task) => updateTaskMutation.mutate(task)}
            onDeleteTask={(id) => deleteTaskMutation.mutate(id)}
            onEditTask={(id, title, description) => editTaskMutation.mutate({ id, title, description })}
          />
        )}

        {!isLoading && !isError && tasks.length > 0 && (
          <Typography variant="caption" color="text.secondary" align="center" sx={{ mt: 2, display: 'block' }}>
            {tasks.filter(task => task.isCompleted).length} of {tasks.length} tasks completed
          </Typography>
        )}
      </Paper>
    </Container>
  )
}
