//bool completed = false;
List<string> taskTitles = new List<string>();

int option = 0;
string optionStr;

while (option != 5) {
    ShowMenu();
    optionStr = Console.ReadLine();
    int.TryParse(optionStr, out option);
    switch (option) {
        case 1:
            AddTask();
            break;
        case 2:
            ShowTasks(taskTitles);
            break;
        case 3:
            DeleteTask(taskTitles);
            break;
        case 4:
            EditTask(taskTitles);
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

        string priorityStr = Console.ReadLine();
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

    string[] menuOptions = { "Add a title", "View titles", "Delete a title", "Edit a title", "Exit" };
    for (int i = 0; i < menuOptions.Length; i++) {
        Console.WriteLine($"{i + 1}. {menuOptions[i]}");
    }
}

void AddTask() {
    TaskItem taskItems = new TaskItem();

    Console.Write("Enter title: ");
    string? tempTitle = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(tempTitle)) {
        taskItems.Title = tempTitle;
    } else {
        Console.WriteLine("Invalid title!");
        return;
    }
    Console.Write("Enter description: ");
    string tempDesc = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(tempDesc)) {
        taskItems.Description = tempDesc;
    }
    taskItems.Priority = GetPriority();

    Console.WriteLine($"Title: {taskItems.Title}, Description: {taskItems.Description}, Priority: {taskItems.Priority}, IsCompleted: {taskItems.IsCompleted}");
}

void ShowTasks(List<string> taskTitles) {
    foreach (string title in taskTitles) {
        Console.WriteLine(title);
    }
    Console.WriteLine($"Count: {taskTitles.Count}");
}

void DeleteTask(List<string> taskTitles) {
    string temp;
    Console.Write("Enter title: ");
    temp = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(temp)) {
        if (taskTitles.Remove(temp)) {
            Console.Write("Task deleted!\n");
        } else {
            Console.Write("Task not found!\n");
        }
    }
}

void EditTask(List<string> taskTitles) {
    string temp;
    Console.Write("Enter title: ");
    temp = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(temp)) {
        int oldTitle = taskTitles.IndexOf(temp);
        if (oldTitle != -1) {
            Console.Write("Enter a new title: ");
            string newTitle = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newTitle)) {
                taskTitles[oldTitle] = newTitle;
                Console.Write("Task Updated!\n");
            } else {
                Console.Write("Invalid input!\n");
            }
        } else {
            Console.Write("Task not found!\n");
        }
    }
}