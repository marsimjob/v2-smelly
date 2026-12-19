using Starter.Api.Domain;
using Starter.Api.Features.Todos;

namespace Starter.Tests.Features.Todos;

public class TodoDeadlinesTests
{
    [Fact]
    [Trait("Krav", "AK-1.1")]
    public void A_todo_due_today_is_not_overdue_at_nine()
    {
        var todo = new Todo { DueDate = new DateTime(2026, 12, 19)};
        var now = new DateTime(2026, 12, 19, 9, 0, 0);

        Assert.False(TodoDeadlines.IsOverdue(todo, now));
    }
}
