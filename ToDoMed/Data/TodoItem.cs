using System;

namespace CetTodoApp.Data;

public class TodoItem
{
    public string Title { get; set; }
    public DateTime DueDate { get; set; }
    public bool IsComplete { get; set; }
    public bool IsOverdue => !IsComplete && DueDate.Date < DateTime.Today;
}
