namespace Radzen_ToDoApp.Models;

public class TaskItem
{
    public string Text { get; set; }       // Själva uppgiften
    public bool Done { get; set; }         // Om uppgiften är klar
    public DateTime Deadline { get; set; } = DateTime.Today; // Default deadline
    public Priority Priority { get; set; } = Priority.Medium; // Default värde
}

public enum Priority
{
    High,
    Medium,
    Low
}


