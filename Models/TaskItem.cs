using System.ComponentModel.DataAnnotations;

namespace Radzen_ToDoApp.Models;

public class TaskItem
{
    [Required(ErrorMessage = "Uppgiftstext måste anges")]
    [StringLength(100, ErrorMessage = "Uppgiften får max vara 100 tecken")]
    public string Text { get; set; }       // Själva uppgiften
    
    public bool Done { get; set; }

    [NotPastDate(ErrorMessage = "Datumet får inte vara i det förflutna")]
    public DateTime Deadline { get; set; } = DateTime.Today; // Default deadline
    public Priority Priority { get; set; } = Priority.Medium; // Default värde
}

public class NotPastDate : ValidationAttribute
{
    public NotPastDate()
    {
        ErrorMessage = "Deadline kan inte vara i det förflutna.";
    }

    public override bool IsValid(object value)
    {
        if (value is DateTime date)
        {
            return date >= DateTime.Today; // giltigt bara om idag eller framtiden
        }
        return true;
    }
}

public enum Priority
{
    High,
    Medium,
    Low
}
