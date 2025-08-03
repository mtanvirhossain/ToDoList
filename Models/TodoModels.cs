using System;
using System.Collections.Generic;

namespace PersonalProgram.Models
{
    public class TodoTask
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsCompleted { get; set; }
    }

    public class TodoList
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; }
        public List<TodoTask> Tasks { get; set; } = new List<TodoTask>();
    }
}
