using Starter.Api.Domain;
using Starter.Api.Features.Todos;

namespace Starter.Tests.Features.Todos;

public class TodoDeadlinesTests
{
    [Fact]
    [Trait("Krav", "AK-1.1")]
    public void A_todo_due_today_is_not_overdue_at_nine()
    {
        var todo = new Todo { DueDate = new DateOnly(2026, 12, 19) };
        var today = new DateOnly(2026, 12, 19);

        Assert.False(TodoDeadlines.IsOverdue(todo, today));
    }
    [Fact]
    [Trait("Krav", "AK-1.2")]
    public void A_todo_was_overdue_yesterday()
    {
        var todo = new Todo { DueDate = new DateOnly(2026, 12, 19) };
        var today = new DateOnly(2026, 12, 20);

        Assert.True(TodoDeadlines.IsOverdue(todo, today));
    }
    [Fact]
    [Trait("Krav", "AK-1.3")]
    public void A_todo_was_finished_but_overdue()
    {
        // hur ska jag veta vart jag hittar uppgiften?

        var todo = new Todo { DueDate = new DateOnly(2026, 12, 19), IsDone = true };
        var today = new DateOnly(2026, 12, 20);

        Assert.False(TodoDeadlines.IsOverdue(todo, today));
    }
    [Fact]
    [Trait("Krav", "AK-1.4")]
    public void A_todo_has_no_duedate()
    {
        var todo = new Todo { DueDate = null };
        var today = new DateOnly(2026, 12, 20);

        Assert.False(TodoDeadlines.IsOverdue(todo, today));
    }
}
