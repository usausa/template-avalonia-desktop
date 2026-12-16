namespace Template.DesktopApp.Views.Tasks;

using Template.DesktopApp.Models;

public sealed partial class TaskStateFilter : ObservableObject
{
    public TaskState? State { get; }

    public string Title { get; }

    [ObservableProperty]
    public partial int Count { get; set; }

    public TaskStateFilter(TaskState? state, string title)
    {
        State = state;
        Title = title;
    }
}
