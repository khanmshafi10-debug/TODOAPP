using System;
using System.Drawing;
using System.Windows.Forms;
using ToDoLibrary;

namespace ToDoApp
{
    public partial class Form1 : Form
    {
        private TaskManager _taskManager;

        public Form1()
        {
            InitializeComponent();
            _taskManager = new TaskManager();
            SetupEventHandlers();
            RefreshTaskList();
            UpdateDateDisplay();
        }

        private void SetupEventHandlers()
        {
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnMarkComplete.Click += btnMarkComplete_Click;
            lstTasks.SelectedIndexChanged += lstTasks_SelectedIndexChanged;
            lstTasks.DrawItem += LstTasks_DrawItem;
            lstTasks.MeasureItem += LstTasks_MeasureItem;

            // Set drawing style for custom listbox
            lstTasks.DrawMode = DrawMode.OwnerDrawVariable;
        }

        private void LstTasks_MeasureItem(object sender, MeasureItemEventArgs e)
        {
            e.ItemHeight = 35; // Set fixed height for each item
        }

        private void LstTasks_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            e.DrawBackground();

            if ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
            {
                e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(220, 237, 253)), e.Bounds);
            }
            else
            {
                e.Graphics.FillRectangle(new SolidBrush(Color.White), e.Bounds);
            }

            TaskItem task = (TaskItem)lstTasks.Items[e.Index];

            // Task title
            Font titleFont = new Font("Segoe UI", 10F, FontStyle.Bold);
            Color titleColor = task.IsCompleted ? Color.Gray : Color.FromArgb(52, 73, 94);

            // Status indicator
            Color statusColor = task.IsCompleted ?
                Color.FromArgb(46, 204, 113) : // Green for completed
                Color.FromArgb(230, 126, 34);   // Orange for pending

            // Draw status circle
            Rectangle statusRect = new Rectangle(e.Bounds.X + 5, e.Bounds.Y + 10, 12, 12);
            e.Graphics.FillEllipse(new SolidBrush(statusColor), statusRect);

            // Draw task title
            Rectangle textRect = new Rectangle(e.Bounds.X + 25, e.Bounds.Y + 5, e.Bounds.Width - 30, 20);
            e.Graphics.DrawString(task.Title, titleFont, new SolidBrush(titleColor), textRect);

            // Draw due date
            Font dateFont = new Font("Segoe UI", 8F, FontStyle.Regular);
            string dueText = $"Due: {task.DueDate:MMM dd, yyyy}";
            Rectangle dateRect = new Rectangle(e.Bounds.X + 25, e.Bounds.Y + 20, e.Bounds.Width - 30, 15);
            e.Graphics.DrawString(dueText, dateFont, new SolidBrush(Color.Gray), dateRect);

            e.DrawFocusRectangle();
        }

        private void UpdateDateDisplay()
        {
            dtpDueDate.Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtTitle.Text))
                {
                    ShowMessage("Please enter a task title.", "Validation Error", MessageType.Warning);
                    txtTitle.Focus();
                    return;
                }

                TaskItem newTask = new TaskItem
                {
                    Title = txtTitle.Text.Trim(),
                    Description = txtDescription.Text.Trim(),
                    DueDate = dtpDueDate.Value
                };

                _taskManager.AddTask(newTask);
                ClearInputs();
                RefreshTaskList();
                ShowMessage("Task added successfully!", "Success", MessageType.Success);
            }
            catch (Exception ex)
            {
                ShowMessage($"Error adding task: {ex.Message}", "Error", MessageType.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (lstTasks.SelectedItem == null)
                {
                    ShowMessage("Please select a task to update.", "Selection Required", MessageType.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtTitle.Text))
                {
                    ShowMessage("Please enter a task title.", "Validation Error", MessageType.Warning);
                    txtTitle.Focus();
                    return;
                }

                TaskItem selectedTask = (TaskItem)lstTasks.SelectedItem;

                TaskItem updatedTask = new TaskItem
                {
                    TaskId = selectedTask.TaskId,
                    Title = txtTitle.Text.Trim(),
                    Description = txtDescription.Text.Trim(),
                    DueDate = dtpDueDate.Value,
                    IsCompleted = selectedTask.IsCompleted
                };

                bool success = _taskManager.UpdateTask(selectedTask.TaskId, updatedTask);

                if (success)
                {
                    ClearInputs();
                    RefreshTaskList();
                    ShowMessage("Task updated successfully!", "Success", MessageType.Success);
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error updating task: {ex.Message}", "Error", MessageType.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lstTasks.SelectedItem == null)
            {
                ShowMessage("Please select a task to delete.", "Selection Required", MessageType.Warning);
                return;
            }

            TaskItem selectedTask = (TaskItem)lstTasks.SelectedItem;

            DialogResult result = MessageBox.Show(
                $"Are you sure you want to delete '{selectedTask.Title}'?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2
            );

            if (result == DialogResult.Yes)
            {
                bool success = _taskManager.DeleteTask(selectedTask.TaskId);

                if (success)
                {
                    ClearInputs();
                    RefreshTaskList();
                    ShowMessage("Task deleted successfully!", "Success", MessageType.Success);
                }
            }
        }

        private void btnMarkComplete_Click(object sender, EventArgs e)
        {
            if (lstTasks.SelectedItem == null)
            {
                ShowMessage("Please select a task to mark as completed.", "Selection Required", MessageType.Warning);
                return;
            }

            TaskItem selectedTask = (TaskItem)lstTasks.SelectedItem;

            if (selectedTask.IsCompleted)
            {
                ShowMessage("This task is already completed!", "Information", MessageType.Info);
                return;
            }

            bool success = _taskManager.MarkAsCompleted(selectedTask.TaskId);

            if (success)
            {
                RefreshTaskList();
                ShowMessage("Task marked as completed!", "Success", MessageType.Success);
            }
        }

        private void lstTasks_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstTasks.SelectedItem != null)
            {
                TaskItem selectedTask = (TaskItem)lstTasks.SelectedItem;
                txtTitle.Text = selectedTask.Title;
                txtDescription.Text = selectedTask.Description;
                dtpDueDate.Value = selectedTask.DueDate;

                // Update button states
                btnMarkComplete.Enabled = !selectedTask.IsCompleted;
                btnMarkComplete.Text = selectedTask.IsCompleted ? "Already Completed" : "Mark Complete";
            }
        }

        private void RefreshTaskList()
        {
            lstTasks.BeginUpdate();
            lstTasks.DataSource = null;
            lstTasks.DataSource = _taskManager.GetAllTasks();
            lstTasks.EndUpdate();
        }

        private void ClearInputs()
        {
            txtTitle.Clear();
            txtDescription.Clear();
            dtpDueDate.Value = DateTime.Now;
            lstTasks.ClearSelected();
            btnMarkComplete.Enabled = true;
            btnMarkComplete.Text = "Mark Complete";
            txtTitle.Focus();
        }

        private void ShowMessage(string message, string title, MessageType type)
        {
            MessageBoxIcon icon = MessageBoxIcon.Information;

            switch (type)
            {
                case MessageType.Error:
                    icon = MessageBoxIcon.Error;
                    break;
                case MessageType.Warning:
                    icon = MessageBoxIcon.Warning;
                    break;
                case MessageType.Success:
                    icon = MessageBoxIcon.Information;
                    break;
                case MessageType.Info:
                    icon = MessageBoxIcon.Information;
                    break;
            }

            MessageBox.Show(message, title, MessageBoxButtons.OK, icon);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Set minimum date to today
            dtpDueDate.MinDate = DateTime.Today;

            // Add some sample tasks for demonstration
            AddSampleTasks();
        }

        private void AddSampleTasks()
        {
            // Add a few sample tasks to demonstrate the application
            if (_taskManager.GetAllTasks().Count == 0)
            {
                _taskManager.AddTask(new TaskItem
                {
                    Title = "Complete C# Assignment",
                    Description = "Finish the To-Do List Management System",
                    DueDate = DateTime.Today.AddDays(2)
                });

                _taskManager.AddTask(new TaskItem
                {
                    Title = "Buy Groceries",
                    Description = "Milk, Eggs, Bread, Fruits",
                    DueDate = DateTime.Today.AddDays(1)
                });

                RefreshTaskList();
            }
        }
    }

    public enum MessageType
    {
        Success,
        Error,
        Warning,
        Info
    }
}