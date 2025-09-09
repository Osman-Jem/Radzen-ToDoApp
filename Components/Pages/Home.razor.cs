using Microsoft.AspNetCore.Components;
using Radzen;
using Radzen_ToDoApp.Models;
using System.Collections.ObjectModel;
using Newtonsoft.Json;
using System.Text;

namespace Radzen_ToDoApp.Components.Pages;

public partial class Home : ComponentBase
{
    [Inject] NotificationService NotificationService { get; set; }
    [Inject] DialogService DialogService { get; set; }
    
    private string filePath = Path.Combine(AppContext.BaseDirectory, "tasks.json");
    string newTask;
    DateTime newDeadline = DateTime.Today; // default till idag
    Priority selectedPriority = Priority.Medium;

    ObservableCollection<TaskItem> tasks = new ObservableCollection<TaskItem>{}; // så att UI uppdateras automatiskt istället för List<TaskItem>

    protected override async Task OnInitializedAsync()
    {
        if (File.Exists(filePath))
        {
            // Viktigt: läs också explicit som UTF-8
            var json = await File.ReadAllTextAsync(filePath, new UTF8Encoding(false));
            if (!string.IsNullOrWhiteSpace(json))
            {
                var list = JsonConvert.DeserializeObject<List<TaskItem>>(json) ?? new List<TaskItem>();
                tasks.Clear();
                foreach (var item in list)
                    tasks.Add(item);
            }
        }
    }

    private async Task SaveTasks()
    {
        var json = JsonConvert.SerializeObject(tasks, Formatting.Indented);
        await File.WriteAllTextAsync(filePath, json, new UTF8Encoding(false));
    }

    async Task EditTask(TaskItem task)
    {
        var result = await DialogService.OpenAsync<EditTaskDialog>("Redigera uppgift",
            new Dictionary<string, object>
            {
                ["Task"] = task
            },
            new DialogOptions { Width = "500px", Height = "340px" });

        if (result != null)
        {
            var updatedTask = (TaskItem)result;

            var index = tasks.IndexOf(task);
            if (index != -1)
            {
                tasks[index] = updatedTask;
                StateHasChanged();
                await SaveTasks();
                NotificationService.Notify(NotificationSeverity.Success, "Uppgift uppdaterad", updatedTask.Text);
            }
        }
    }

    void AddTask()
    {
        if (!string.IsNullOrWhiteSpace(newTask))
        {
            var item = new TaskItem
            {
                Text = newTask,
                Done = false,
                Deadline = newDeadline,
                Priority = selectedPriority
            };

            tasks.Add(item); // Direkt uppdatering i UI

            // Visa notis
            NotificationService.Notify(NotificationSeverity.Success, "Uppgift tillagd", newTask);

            // Töm
            newTask = string.Empty;
            newDeadline = DateTime.Today;

            SaveTasks();
        }
    }

    void RemoveTask(TaskItem task)
    {
        tasks.Remove(task);
        NotificationService.Notify(NotificationSeverity.Info, "Uppgift borttagen", task.Text);
        SaveTasks();
    } 
}
