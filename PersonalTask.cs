class PersonalTask : TaskItem {
    public string Category { get; set; }
    public PersonalTask(string title, string description, int priority, string category) : base(title, description, priority) {
        Category = category;
    }

    public override string GetDetails() {
        return $"{base.GetDetails()}, Category: {Category}";
    }

    public override string GetTaskType() {
        return "Personal";
    }
}