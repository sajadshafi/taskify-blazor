using MediatR;

namespace Taskify.SharedKernel.Domain;

public interface IDomainEvent : INotification
{
  Guid Id { get; }
  DateTime OccurredOn { get; }
}
