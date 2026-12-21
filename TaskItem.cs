abstract class TaskItem : ICompletable {
    public string Title { get; set; }
    public string Description { get; set; }
    private int _priority = 1;
    public int Priority {
        get {
            return _priority;
        }
        set {
            if (value > 0 && value < 6) {
                _priority = value;
            }
        }
    }
    public bool IsCompleted { get; private set; }
    private static int _nextId = 1;
    public int Id { get; }

    public List<SubTask> SubTasks { get; } = new List<SubTask>();

    protected TaskItem(string title, string description, int priority) {
        Title = title;
        Description = description;
        Priority = priority;
        IsCompleted = false;
        Id = _nextId;
        _nextId++;
    }

    public void MarkAsCompleted() {
        IsCompleted = true;
    }

    public void MarkAsIncomplete() {
        IsCompleted = false;
    }

    public virtual string GetDetails() {
        return $"Type: {GetTaskType()}, ID: {Id}, Title: {Title}, Description: {Description}, Priority: {Priority}, IsCompleted: {IsCompleted}";
    }

    public void AddSubTask(SubTask subTask) {
        SubTasks.Add(subTask);
    }

    public abstract string GetTaskType();
}