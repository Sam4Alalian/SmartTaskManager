List<TaskItem> allTasks = new List<TaskItem>();

int option = 0;
string? optionStr;

while (option != 7) {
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
            AddSubTask(allTasks);
            break;
        case 7:
            Console.WriteLine("Goodbye!");
            break;
        default:
            Console.WriteLine("Invalid option!");
            break;
    }
}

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

    string[] menuOptions = { "Add a task", "View tasks", "Delete a task", "Edit a task", "Toggle task completion", "Add a subtask", "Exit" };
    for (int i = 0; i < menuOptions.Length; i++) {
        Console.WriteLine($"{i + 1}. {menuOptions[i]}");
    }
}

void AddTask(List<TaskItem> allTasks) {
    Console.WriteLine("Select task type:");

    string[] taskMenuOptions = { "Regular task", "Work task", "Personal task", "Exit" };
    for (int i = 0; i < taskMenuOptions.Length; i++) {
        Console.WriteLine($"{i + 1}. {taskMenuOptions[i]}");
    }

    int taskOption = 0;
    string? taskOptionStr;

    taskOptionStr = Console.ReadLine();
    int.TryParse(taskOptionStr, out taskOption);
    if (taskOption == 4) {
        return;
    }
    if (taskOption > 3 || taskOption < 1) {
        Console.WriteLine("Invalid option!");

        return;
    }

    Console.Write("Enter title: ");
    string? newTitle = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(newTitle)) {
        Console.Write("Enter description: ");
        string? newDesc = Console.ReadLine();
        int newPriority = GetPriority();

        switch (taskOption) {
            case 1:
                TaskItem taskItem = new RegularTask(newTitle, newDesc ?? "", newPriority);
                allTasks.Add(taskItem);

                return;
            case 2:
                Console.Write("Enter a company: ");
                string? newCompany = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(newCompany)) {
                    TaskItem companyTaskItem = new WorkTask(newTitle, newDesc ?? "", newPriority, newCompany);
                    allTasks.Add(companyTaskItem);
                } else {
                    Console.WriteLine("Please enter a company!");
                }

                return;
            case 3:
                Console.Write("Enter a category: ");
                string? newPersonal = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(newPersonal)) {
                    TaskItem personalTaskItem = new PersonalTask(newTitle, newDesc ?? "", newPriority, newPersonal);
                    allTasks.Add(personalTaskItem);
                } else {
                    Console.WriteLine("Please enter a category!");
                }
                return;
            default:
                Console.WriteLine("Invalid option!");

                return;
        }
    } else {
        Console.WriteLine("Invalid title!");

        return;
    }

}

void ShowTasks(List<TaskItem> allTasks) {
    for (int i = 0; i < allTasks.Count; i++) {
        Console.WriteLine(allTasks[i].GetDetails());
        foreach (SubTask subtask in allTasks[i].SubTasks) {
            Console.WriteLine($"\t - {subtask.Title} | Completed: {subtask.IsCompleted}");
        }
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

void AddSubTask(List<TaskItem> allTasks) {
    Console.Write("Enter ID: ");
    int id;
    bool success = int.TryParse(Console.ReadLine(), out id);
    if (success) {
        TaskItem? foundTask = allTasks.Find(t => t.Id == id);

        if (foundTask != null) {
            Console.Write("Enter the subtask title: ");

            string? newTitle = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newTitle)) {
                SubTask subTask = new SubTask(newTitle);
                foundTask.AddSubTask(subTask);
                Console.WriteLine("Subtask added!");
            } else {
                Console.WriteLine("Invalid Title!");
            }
        } else {
            Console.WriteLine("Task not found!");
        }
    } else {
        Console.WriteLine("Invalid ID!");
    }
}