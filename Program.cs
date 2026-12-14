//bool completed = false;
List<TaskItem> allTasks = new List<TaskItem>();

int option = 0;
string? optionStr;

while (option != 5) {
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
    Console.Write("Task manager, choose an option: \n");

    string[] menuOptions = { "Add a task", "View tasks", "Delete a task", "Edit a task", "Exit" };
    for (int i = 0; i < menuOptions.Length; i++) {
        Console.WriteLine($"{i + 1}. {menuOptions[i]}");
    }
}

void AddTask(List<TaskItem> allTasks) {
    TaskItem taskItem = new TaskItem();

    Console.Write("Enter title: ");
    string? newTitle = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(newTitle)) {
        taskItem.Title = newTitle;
    } else {
        Console.WriteLine("Invalid title!");
        return;
    }
    Console.Write("Enter description: ");
    string? newDesc = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(newDesc)) {
        taskItem.Description = newDesc;
    }
    taskItem.Priority = GetPriority();

    allTasks.Add(taskItem);
}

void ShowTasks(List<TaskItem> allTasks) {
    for (int i = 0; i < allTasks.Count; i++) {
        Console.WriteLine($"Title: {allTasks[i].Title}, Description: {allTasks[i].Description}, Priority: {allTasks[i].Priority}, IsCompleted: {allTasks[i].IsCompleted}");
    }
    Console.WriteLine($"Count: {allTasks.Count}");
}

void DeleteTask(List<TaskItem> allTasks) {
    Console.Write("Enter title: ");
    string? title = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(title)) {
        TaskItem? foundTitle = allTasks.Find(t => t.Title == title);
        if (foundTitle != null) {
            allTasks.Remove(foundTitle);
            Console.Write("Task deleted!\n");
        } else {
            Console.Write("Task not found!\n");
        }
    }
}

void EditTask(List<TaskItem> allTasks) {
    Console.Write("Enter title: ");
    string? title = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(title)) {
        TaskItem? foundTitle = allTasks.Find(t => t.Title == title);
        if (foundTitle != null) {
            Console.Write("Enter a new title: ");
            string? newTitle = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newTitle)) {
                foundTitle.Title = newTitle;
            } else {
                Console.WriteLine("Invalid title!");
                return;
            }
            Console.Write("Enter a new description: ");
            string? newDesc = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newDesc)) {
                foundTitle.Description = newDesc;
            }
            foundTitle.Priority = GetPriority();
            Console.Write("Task updated!\n");
        } else {
            Console.Write("Task not found!\n");
        }
    }
}