class TaskItem {
    public string Title { get; set; }
    public string Description { get; set; }
    public int Priority { get; set; }
    public bool IsCompleted { get; private set; }

    public TaskItem(string title, string description, int priority) {
        Title = title;
        Description = description;
        Priority = priority;
        IsCompleted = false;
    }

    public void MarkAsCompleted() {
        IsCompleted = true;
    }

    public void MarkAsIncomplete() {
        IsCompleted = false;
    }
}