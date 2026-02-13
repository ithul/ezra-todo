import type { Task } from "../types/task";

const Base_Url = import.meta.env.VITE_API_URL

// Fetch all tasks
export async function fetchTasks(): Promise<Task[]> {
  const res = await fetch(`${Base_Url}/tasks`)
  if (!res.ok) {
    throw new Error('Failed to fetch tasks')
  }
  return res.json()
}

// Create a new task
export async function createTask(data: { title: string; description?: string }): Promise<Task> {
  const res = await fetch(`${Base_Url}/tasks`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
    },
    body: JSON.stringify(data),
  })
  if (!res.ok) {
    throw new Error('Failed to create task')
  }
  return res.json()
}

// Update an existing task
export async function updateTask(id: number, data: Partial<Task>): Promise<Task> {
  const res = await fetch(`${Base_Url}/tasks/${id}`, {
    method: 'PUT',
    headers: {
      'Content-Type': 'application/json',
    },
    body: JSON.stringify(data),
  })
  if (!res.ok) {
    throw new Error('Failed to update task')
  }
  return res.json()
}

// Delete a task
export async function deleteTask(id: number): Promise<void> {
  const res = await fetch(`${Base_Url}/tasks/${id}`, {
    method: 'DELETE',
  })
  if (!res.ok) {
    throw new Error('Failed to delete task')
  }
}