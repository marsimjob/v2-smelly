using Starter.Api.Domain;
namespace Starter.Api.Features.Todos;

public static class TodoDeadlines
{
    // En funktion som kollar om en Todo uppgift är försenad eller inte och returnerar bool
    public static bool IsOverdue(Todo todo, DateOnly now)
    {
        return todo.DueDate != null && todo.DueDate < now && !todo.IsDone;
    }
}
