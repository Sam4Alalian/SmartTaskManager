class TaskItem {
    public string Title;
    public string Description;
    public int Priority;
    public bool IsCompleted;

    public TaskItem(string title, string description, int priority) {
        Title = title;
        Description = description;
        Priority = priority;
        IsCompleted = false;
    }
}