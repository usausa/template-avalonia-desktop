namespace Template.DesktopApp.Views.Tasks;

using Template.DesktopApp.Models;
using Template.DesktopApp.Services;

// ReSharper disable once ClassNeverInstantiated.Global
public sealed partial class TaskListViewModel : AppViewModelBase
{
    private readonly TaskService taskService;

    public ObservableCollection<TaskItem> Tasks { get; } = [];

    public IReadOnlyList<Member> Members => taskService.Members;

    public IReadOnlyList<TaskStateFilter> StateFilters { get; } =
    [
        new(null, "All"),
        new(TaskState.Backlog, "Backlog"),
        new(TaskState.InProgress, "In progress"),
        new(TaskState.InReview, "In review"),
        new(TaskState.Done, "Done")
    ];

    public TaskForm Form { get; } = new();

    [ObservableProperty]
    public partial string FilterText { get; set; } = string.Empty;

    [ObservableProperty]
    public partial TaskStateFilter StateFilter { get; set; }

    [ObservableProperty]
    public partial TaskSort Sort { get; set; }

    [ObservableProperty]
    public partial TaskItem? SelectedTask { get; set; }

    [ObservableProperty]
    public partial int OpenCount { get; set; }

    [ObservableProperty]
    public partial bool IsDetailOpen { get; set; }

    public IObserveCommand NewCommand { get; }

    public IObserveCommand SaveCommand { get; }

    public IObserveCommand CancelCommand { get; }

    public IObserveCommand OpenDetailCommand { get; }

    public IObserveCommand CloseDetailCommand { get; }

    public TaskListViewModel(TaskService taskService)
    {
        this.taskService = taskService;
        StateFilter = StateFilters[0];
        Disposables.Add(Form);

        NewCommand = MakeAsyncCommand(() => Navigator.ForwardAsync(ViewId.TaskNew));
        SaveCommand = MakeDelegateCommand(Save);
        CancelCommand = MakeDelegateCommand(Cancel);
        OpenDetailCommand = MakeDelegateCommand<TaskItem?>(OpenDetail);
        CloseDetailCommand = MakeDelegateCommand(CloseDetail);

        SubscribeFilterText(_ => Refresh());
        SubscribeStateFilter(_ => Refresh());
        SubscribeSort(_ => Refresh());
        SubscribeSelectedTask(x =>
        {
            if (x is not null)
            {
                Form.Load(x);
            }
        });

        Refresh();
        SelectedTask = Tasks.FirstOrDefault();
    }

    private void Refresh()
    {
        var selectedId = SelectedTask?.Id;
        var tasks = taskService.QueryTaskList();
        OpenCount = tasks.Count(static x => x.State != TaskState.Done);

        var matched = tasks.AsEnumerable();
        if (!String.IsNullOrWhiteSpace(FilterText))
        {
            var text = FilterText.Trim();
            matched = matched.Where(x => x.Name.Contains(text, StringComparison.CurrentCultureIgnoreCase));
        }

        var list = matched.ToList();
        foreach (var filter in StateFilters)
        {
            filter.Count = filter.State is { } state ? list.Count(x => x.State == state) : list.Count;
        }

        var query = StateFilter.State is { } selected ? list.Where(x => x.State == selected) : list;
        query = Sort switch
        {
            TaskSort.Name => query.OrderBy(static x => x.Name, StringComparer.CurrentCulture),
            TaskSort.Progress => query.OrderByDescending(static x => x.Progress),
            _ => query.OrderBy(static x => x.DueDate)
        };

        Tasks.Clear();
        foreach (var task in query)
        {
            Tasks.Add(task);
        }

        SelectedTask = selectedId is { } id ? Tasks.FirstOrDefault(x => x.Id == id) : null;
    }

    private void Save()
    {
        if ((SelectedTask is not { } task) || !Form.Validate())
        {
            return;
        }

        taskService.UpdateTask(Form.ToItem(task.Id, task.Progress));
        Refresh();
        IsDetailOpen = false;
    }

    private void Cancel()
    {
        if (SelectedTask is { } task)
        {
            Form.Load(task);
        }

        IsDetailOpen = false;
    }

    private void OpenDetail(TaskItem? item)
    {
        if (item is not null)
        {
            IsDetailOpen = true;
        }
    }

    private void CloseDetail()
    {
        IsDetailOpen = false;
    }
}
