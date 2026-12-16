namespace Template.DesktopApp.Views.Tasks;

using Template.DesktopApp.Models;

public sealed class TaskLane
{
    private readonly Action<TaskItem, TaskState> move;

    public TaskState State { get; }

    public string Title { get; }

    public ObservableCollection<TaskItem> Items { get; } = [];

    public TaskLane(TaskState state, string title, Action<TaskItem, TaskState> move)
    {
        State = state;
        Title = title;
        this.move = move;
    }

    public bool CanAccept(TaskItem item) => item.State != State;

    public void Accept(TaskItem item) => move(item, State);
}
