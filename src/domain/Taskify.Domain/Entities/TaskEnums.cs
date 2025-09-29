namespace Taskify.Domain.Entities;

public enum TaskType
{
    Task = 0,
    Bug = 1,
    Feature = 2,
    Enhancement = 3,
    Epic = 4
}

public enum TaskStatus
{
    Open = 0,
    InProgress = 1,
    InReview = 2,
    Testing = 3,
    Done = 4,
    Closed = 5,
    Blocked = 6
}

public enum TaskPriority
{
    Lowest = 0,
    Low = 1,
    Medium = 2,
    High = 3,
    Highest = 4
}
