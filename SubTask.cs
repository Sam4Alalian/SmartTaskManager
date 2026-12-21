class SubTask : ICompletable {
    public bool IsCompleted { get; private set; }
    public string Title { get; private set; }
    public SubTask(string title) {
        Title = title;
    }

    public void MarkAsCompleted() {
        IsCompleted = true;
    }

    public void MarkAsIncomplete() {
        IsCompleted = false;
    }
}