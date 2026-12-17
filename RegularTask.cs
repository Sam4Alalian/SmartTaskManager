class RegularTask : TaskItem {
    public RegularTask(string title, string description, int priority) : base(title, description, priority) {
    }

    public override string GetTaskType() {
        return "Regular";
    }
}