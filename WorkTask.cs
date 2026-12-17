class WorkTask : TaskItem {
    public string Company { get; set; }
    public WorkTask(string title, string description, int priority, string company) : base(title, description, priority) {
        Company = company;
    }

    public override string GetDetails() {
        return $"{base.GetDetails()}, Company: {Company}";
    }

    public override string GetTaskType() {
        return "Work";
    }
}