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
import { useNotification } from './hooks/useNotification'
import NotificationSnackbar from './components/NotificationSnackbar'

export default function App() {
  const [filter, setFilter] = useState<FilterType>('all')
  const queryClient = useQueryClient()
  const { notification, notify, handleClose } = useNotification()

  // Fetch tasks using React Query
  const { data: tasks = [], isLoading, isError } = useQuery({
    queryKey: ['tasks'],
    queryFn: fetchTasks,
  })

  // Mutation for adding a task
  const addTaskMutation = useMutation({
    mutationFn: createTask,
  onSuccess: () => {
    queryClient.invalidateQueries({ queryKey: ['tasks'] })
    notify('Task added', 'success')
  },
  onError: () => notify('Failed to add task', 'error'),
})

  // Mutation for editing a task
  const editTaskMutation = useMutation({
    mutationFn: ({ id, title, description }: { id: number; title: string; description?: string }) =>
    updateTask(id, { title, description }),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['tasks'] })
      notify('Task updated', 'success')
    },
    onError: () => notify('Failed to update task', 'error'),
  })

  // Mutation for updating a task
  const updateTaskMutation = useMutation({
    mutationFn: (task: Task) => updateTask(task.id, { isCompleted: !task.isCompleted }),
    onMutate: async (task: Task) => {
      await queryClient.cancelQueries({ queryKey: ['tasks'] })
      const previous = queryClient.getQueryData<Task[]>(['tasks'])
      queryClient.setQueryData<Task[]>(['tasks'], old =>
        old?.map(t => t.id === task.id ? { ...t, isCompleted: !t.isCompleted } : t) ?? []
      )
      return { previous }
    },
    onError: (_err, _task, context) => {
      if (context?.previous) {
        queryClient.setQueryData(['tasks'], context.previous)
      }
      notify('Failed to update task', 'error')
    },
    onSettled: () => queryClient.invalidateQueries({ queryKey: ['tasks'] }),
  })

  // Mutation for deleting a task
  const deleteTaskMutation = useMutation({
    mutationFn: deleteTask,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['tasks'] })
      notify('Task deleted', 'success')
    },
    onError: () => notify('Failed to delete task', 'error'),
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
      <NotificationSnackbar
        open={notification.open}
        message={notification.message}
        severity={notification.severity}
        onClose={handleClose}
      />
    </Container>
  )
}
