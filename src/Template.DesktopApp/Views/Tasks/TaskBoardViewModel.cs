namespace Template.DesktopApp.Views.Tasks;

using Template.DesktopApp.Models;
using Template.DesktopApp.Services;

// ReSharper disable once ClassNeverInstantiated.Global
public sealed class TaskBoardViewModel : AppViewModelBase
{
    private readonly TaskService taskService;

    public IReadOnlyList<TaskLane> Lanes { get; }

    public IObserveCommand NewCommand { get; }

    public TaskBoardViewModel(TaskService taskService)
    {
        this.taskService = taskService;
        Lanes =
        [
            new(TaskState.Backlog, "Backlog", Move),
            new(TaskState.InProgress, "In progress", Move),
            new(TaskState.InReview, "In review", Move),
            new(TaskState.Done, "Done", Move)
        ];

        NewCommand = MakeAsyncCommand(() => Navigator.ForwardAsync(ViewId.TaskNew));

        Refresh();
    }

    private void Move(TaskItem item, TaskState state)
    {
        taskService.UpdateTask(item with { State = state });
        Refresh();
    }

    private void Refresh()
    {
        var tasks = taskService.QueryTaskList();
        foreach (var lane in Lanes)
        {
            lane.Items.Clear();
            foreach (var task in tasks.Where(x => x.State == lane.State).OrderBy(static x => x.DueDate))
            {
                lane.Items.Add(task);
            }
        }
    }
}
