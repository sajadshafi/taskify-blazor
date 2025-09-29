namespace Taskify.Domain.Entities;

public enum ProjectStatus
{
    Planning = 0,
    Active = 1,
    OnHold = 2,
    Completed = 3,
    Cancelled = 4
}

public enum ProjectMemberRole
{
    Member = 0,
    Developer = 1,
    Tester = 2,
    TeamLead = 3,
    ProjectManager = 4
}
