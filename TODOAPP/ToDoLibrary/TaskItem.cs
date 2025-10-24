using System;

namespace ToDoLibrary
{
    public class TaskItem
    {
        // Private fields
        private int _taskId;
        private string _title;
        private string _description;
        private DateTime _dueDate;
        private bool _isCompleted;

        // Public properties with encapsulation
        public int TaskId
        {
            get { return _taskId; }
            set { _taskId = value; }
        }

        public string Title
        {
            get { return _title; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Title cannot be empty");
                _title = value;
            }
        }

        public string Description
        {
            get { return _description; }
            set { _description = value; }
        }

        public DateTime DueDate
        {
            get { return _dueDate; }
            set { _dueDate = value; }
        }

        public bool IsCompleted
        {
            get { return _isCompleted; }
            set { _isCompleted = value; }
        }

        public TaskItem()
        {
        }

        public TaskItem(int taskId, string title, string description, DateTime dueDate)
        {
            TaskId = taskId;
            Title = title;
            Description = description;
            DueDate = dueDate;
            IsCompleted = false;
        }

        public override string ToString()
        {
            string status = IsCompleted ? "[COMPLETED]" : "[PENDING]";
            return $"{TaskId}: {Title} - Due: {DueDate:yyyy-MM-dd} {status}";
        }
    }
}