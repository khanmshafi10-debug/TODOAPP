using System;
using System.Collections.Generic;
using System.Linq;

namespace ToDoLibrary
{
    public class TaskManager
    {
        private List<TaskItem> _tasks;
        private int _nextTaskId;

        public TaskManager()
        {
            _tasks = new List<TaskItem>();
            _nextTaskId = 1;
        }

        public void AddTask(TaskItem task)
        {
            if (task == null)
                throw new ArgumentNullException(nameof(task));

            task.TaskId = _nextTaskId++;
            _tasks.Add(task);
        }

        public bool UpdateTask(int id, TaskItem updatedTask)
        {
            if (updatedTask == null)
                throw new ArgumentNullException(nameof(updatedTask));

            TaskItem existingTask = _tasks.FirstOrDefault(t => t.TaskId == id);

            if (existingTask != null)
            {
                existingTask.Title = updatedTask.Title;
                existingTask.Description = updatedTask.Description;
                existingTask.DueDate = updatedTask.DueDate;
                return true;
            }

            return false;
        }

        public bool DeleteTask(int id)
        {
            TaskItem taskToRemove = _tasks.FirstOrDefault(t => t.TaskId == id);

            if (taskToRemove != null)
            {
                _tasks.Remove(taskToRemove);
                return true;
            }

            return false;
        }

        public List<TaskItem> GetAllTasks()
        {
            return new List<TaskItem>(_tasks);
        }

        public bool MarkAsCompleted(int id)
        {
            TaskItem task = _tasks.FirstOrDefault(t => t.TaskId == id);

            if (task != null)
            {
                task.IsCompleted = true;
                return true;
            }

            return false;
        }

        public TaskItem GetTaskById(int id)
        {
            return _tasks.FirstOrDefault(t => t.TaskId == id);
        }
    }
}
