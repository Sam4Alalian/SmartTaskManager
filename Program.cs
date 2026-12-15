//bool completed = false;
List<TaskItem> allTasks = new List<TaskItem>();

int option = 0;
string? optionStr;

while (option != 6) {
    ShowMenu();
    optionStr = Console.ReadLine();
    int.TryParse(optionStr, out option);
    switch (option) {
        case 1:
            AddTask(allTasks);
            break;
        case 2:
            ShowTasks(allTasks);
            break;
        case 3:
            DeleteTask(allTasks);
            break;
        case 4:
            EditTask(allTasks);
            break;
        case 5:
            ToggleTaskCompletion(allTasks);
            break;
        case 6:
            Console.WriteLine("Goodbye");
            break;
        default:
            Console.WriteLine("Invalid option");
            break;
    }
}

//Console.Write("Enter description: ");
//string? description = Console.ReadLine();

//int? priority = GetPriority();

//Console.WriteLine($"Title: {title}\nDescription: {description}\nPriority: {priority}\nCompleted: {completed}");

bool IsValidPriority(int num) {
    return num < 6 && num > 0;
}

int GetPriority() {
    int priority;
    while (true) {
        Console.Write("Enter priority: ");

        string? priorityStr = Console.ReadLine();
        bool success = int.TryParse(priorityStr, out priority);
        if (success && IsValidPriority(priority)) {
            return priority;
        } else {
            Console.WriteLine("Invalid priority!");
        }
    }
}

void ShowMenu() {
    Console.WriteLine("Task manager, choose an option:");

    string[] menuOptions = { "Add a task", "View tasks", "Delete a task", "Edit a task", "Toggle task completion", "Exit" };
    for (int i = 0; i < menuOptions.Length; i++) {
        Console.WriteLine($"{i + 1}. {menuOptions[i]}");
    }
}

void AddTask(List<TaskItem> allTasks) {
    Console.Write("Enter title: ");
    string? newTitle = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(newTitle)) {
        Console.Write("Enter description: ");
        string? newDesc = Console.ReadLine();
        int newPriority = GetPriority();
        TaskItem taskItem = new TaskItem(newTitle, newDesc ?? "", newPriority);
        allTasks.Add(taskItem);
    } else {
        Console.WriteLine("Invalid title!");
        return;
    }
}

void ShowTasks(List<TaskItem> allTasks) {
    for (int i = 0; i < allTasks.Count; i++) {
        Console.WriteLine($"ID: {allTasks[i].Id}, Title: {allTasks[i].Title}, Description: {allTasks[i].Description}, Priority: {allTasks[i].Priority}, IsCompleted: {allTasks[i].IsCompleted}");
    }
    Console.WriteLine($"Count: {allTasks.Count}");
}

void DeleteTask(List<TaskItem> allTasks) {
    Console.Write("Enter ID: ");
    int id;
    bool success = int.TryParse(Console.ReadLine(), out id);
    if (success) {
        TaskItem? foundTask = allTasks.Find(t => t.Id == id);
        if (foundTask != null) {
            allTasks.Remove(foundTask);
            Console.WriteLine("Task deleted!");
        } else {
            Console.WriteLine("Task not found!");
        }
    } else {
        Console.WriteLine("Invalid ID!");
    }
}

void EditTask(List<TaskItem> allTasks) {
    Console.Write("Enter ID: ");
    int id;
    bool success = int.TryParse(Console.ReadLine(), out id);
    if (success) {
        TaskItem? foundTask = allTasks.Find(t => t.Id == id);
        if (foundTask != null) {
            Console.Write("Enter a new title: ");
            string? newTitle = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newTitle)) {
                foundTask.Title = newTitle;
            } else {
                Console.WriteLine("Invalid title!");
                return;
            }
            Console.Write("Enter a new description: ");
            string? newDesc = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newDesc)) {
                foundTask.Description = newDesc;
            }
            foundTask.Priority = GetPriority();
            Console.WriteLine("Task updated!");
        } else {
            Console.WriteLine("Task not found!");
        }
    } else {
        Console.WriteLine("Invalid ID!");
    }
}

void ToggleTaskCompletion(List<TaskItem> allTasks) {
    Console.Write("Enter ID: ");
    int id;
    bool success = int.TryParse(Console.ReadLine(), out id);
    if (success) {
        TaskItem? foundTask = allTasks.Find(t => t.Id == id);
        if (foundTask != null && !foundTask.IsCompleted) {
            foundTask.MarkAsCompleted();
            Console.WriteLine("Task completed!");
        } else if (foundTask != null && foundTask.IsCompleted) {
            foundTask.MarkAsIncomplete();
            Console.WriteLine("Task marked as incomplete!");
        } else {
            Console.WriteLine("Task not found!");
        }
    } else {
        Console.WriteLine("Invalid ID!");
    }
}