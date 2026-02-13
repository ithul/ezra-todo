import { test, expect, Page } from '@playwright/test'

const API_URL = 'http://localhost:5232'

async function resetDatabase(page: Page) {
  await page.request.post(`${API_URL}/testing/reset`)
}

// Helper to add a task via the UI
async function addTask(page: Page, title: string, description?: string) {
  await page.getByLabel('Task title').fill(title)
  if (description) {
    await page.getByLabel('Description (optional)').fill(description)
  }
  await page.getByRole('button', { name: 'Add Task' }).click()
  // Wait for the task to appear in the list
  await expect(page.getByText(title)).toBeVisible()
}

test.beforeEach(async ({ page }) => {
  await resetDatabase(page)
  await page.goto('/')
})

test.describe('Adding tasks', () => {
  test('should add a new task and display it in the list', async ({ page }) => {
    await addTask(page, 'My first task')
    await expect(page.getByText('My first task')).toBeVisible()
    await expect(page.getByText('0 of 1 tasks completed')).toBeVisible()
  })

  test('should add a task with a description', async ({ page }) => {
    await addTask(page, 'Task with description', 'This is the description')
    await expect(page.getByText('Task with description')).toBeVisible()
    await expect(page.getByText('This is the description')).toBeVisible()
  })

  test('should clear the form after adding a task', async ({ page }) => {
    await addTask(page, 'Temporary task')
    await expect(page.getByLabel('Task title')).toHaveValue('')
  })

  test('should disable the Add Task button when title is empty', async ({ page }) => {
    const button = page.getByRole('button', { name: 'Add Task' })
    await expect(button).toBeDisabled()
  })
})

test.describe('Completing tasks', () => {
  test('should mark a task as complete', async ({ page }) => {
    await addTask(page, 'Task to complete')

    const checkbox = page.getByRole('checkbox').first()
    await checkbox.click()

    await expect(page.getByText('1 of 1 tasks completed')).toBeVisible()
  })

  test('should show completed task with strikethrough styling', async ({ page }) => {
    await addTask(page, 'Strikethrough task')

    await page.getByRole('checkbox').first().click()

    const taskText = page.getByText('Strikethrough task')
    await expect(taskText).toHaveCSS('text-decoration-line', 'line-through')
  })

  test('should toggle a task back to incomplete', async ({ page }) => {
    await addTask(page, 'Toggle task')

    const checkbox = page.getByRole('checkbox').first()
    await checkbox.click() // complete
    await expect(page.getByText('1 of 1 tasks completed')).toBeVisible()

    await checkbox.click() // back to incomplete
    await expect(page.getByText('0 of 1 tasks completed')).toBeVisible()
  })
})

test.describe('Deleting tasks', () => {
  test('should delete a task', async ({ page }) => {
    await addTask(page, 'Task to delete')

    await page.getByRole('button', { name: /delete-/i }).first().click()

    await expect(page.getByText('Task to delete')).not.toBeVisible()
    await expect(page.getByText('No tasks to display.')).toBeVisible()
  })
})

test.describe('Editing tasks', () => {
  test('should edit a task title and description', async ({ page }) => {
    await addTask(page, 'Original title', 'Original description')

    await page.getByRole('button', { name: /edit-/i }).first().click()

    // Scope to the edit form specifically to avoid collision with AddTaskForm
    const editForm = page.getByRole('textbox', { name: 'Title', exact: true })
    await editForm.clear()
    await editForm.fill('Updated title')

    const descField = page.getByRole('textbox', { name: 'Description (optional)' }).last()
    await descField.clear()
    await descField.fill('Updated description')

    await page.getByRole('button', { name: 'Save' }).click()

    await expect(page.getByText('Updated title')).toBeVisible()
    await expect(page.getByText('Updated description')).toBeVisible()
    await expect(page.getByText('Original title')).not.toBeVisible()
  })

  test('should discard changes when cancel is clicked', async ({ page }) => {
    await addTask(page, 'Task to cancel edit')

    await page.getByRole('button', { name: /edit-/i }).first().click()

    const editForm = page.getByRole('textbox', { name: 'Title', exact: true })
    await editForm.clear()
    await editForm.fill('This should not save')

    await page.getByRole('button', { name: 'Cancel' }).click()

    await expect(page.getByText('Task to cancel edit')).toBeVisible()
    await expect(page.getByText('This should not save')).not.toBeVisible()
  })
})

test.describe('Filtering tasks', () => {
  test.beforeEach(async ({ page }) => {
    // Set up a mix of complete and incomplete tasks
    await addTask(page, 'Active task')
    await addTask(page, 'Completed task')
    await page.getByRole('checkbox').first().click()
    await expect(page.getByText('1 of 2 tasks completed')).toBeVisible()
  })

  test('should show only active tasks when Active filter is selected', async ({ page }) => {
    await page.getByRole('tab', { name: 'Active' }).click()

    await expect(page.getByText('Active task')).toBeVisible()
    await expect(page.getByText('Completed task')).not.toBeVisible()
  })

  test('should show only completed tasks when Completed filter is selected', async ({ page }) => {
    await page.getByRole('tab', { name: 'Completed' }).click()

    await expect(page.getByText('Completed task')).toBeVisible()
    await expect(page.getByText('Active task')).not.toBeVisible()
  })

  test('should show all tasks when All filter is selected', async ({ page }) => {
    await page.getByRole('tab', { name: 'Active' }).click()
    await page.getByRole('tab', { name: 'All' }).click()

    await expect(page.getByText('Active task')).toBeVisible()
    await expect(page.getByText('Completed task')).toBeVisible()
  })
})