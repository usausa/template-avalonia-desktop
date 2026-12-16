namespace Template.DesktopApp.Views.Tasks;

using Avalonia;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Xaml.Interactions.DragAndDrop;

using Template.DesktopApp.Models;

public sealed class TaskBoardDropHandler : DropHandlerBase
{
    private const string DropClass = "drop";

    public override void Enter(object? sender, DragEventArgs e, object? sourceContext, object? targetContext)
    {
        base.Enter(sender, e, sourceContext, targetContext);
        Highlight(sender, CanMove(sourceContext, targetContext));
    }

    public override void Over(object? sender, DragEventArgs e, object? sourceContext, object? targetContext)
    {
        base.Over(sender, e, sourceContext, targetContext);
        Highlight(sender, CanMove(sourceContext, targetContext));
    }

    public override void Leave(object? sender, RoutedEventArgs e)
    {
        base.Leave(sender, e);
        Highlight(sender, false);
    }

    public override void Drop(object? sender, DragEventArgs e, object? sourceContext, object? targetContext)
    {
        base.Drop(sender, e, sourceContext, targetContext);
        Highlight(sender, false);
    }

    public override bool Validate(object? sender, DragEventArgs e, object? sourceContext, object? targetContext, object? state) =>
        CanMove(sourceContext, targetContext);

    public override bool Execute(object? sender, DragEventArgs e, object? sourceContext, object? targetContext, object? state)
    {
        if ((sourceContext is not TaskItem item) || (targetContext is not TaskLane lane) || !lane.CanAccept(item))
        {
            return false;
        }

        lane.Accept(item);
        return true;
    }

    private static bool CanMove(object? sourceContext, object? targetContext) =>
        (sourceContext is TaskItem item) && (targetContext is TaskLane lane) && lane.CanAccept(item);

    private static void Highlight(object? sender, bool value)
    {
        if (sender is StyledElement element)
        {
            element.Classes.Set(DropClass, value);
        }
    }
}
