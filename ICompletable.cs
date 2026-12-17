interface ICompletable {
    bool IsCompleted { get; }

    void MarkAsCompleted();
    void MarkAsIncomplete();
}