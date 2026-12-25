using Cascade.Example.BuildContext.Domain.Doors.Events;
using Cascade.Example.BuildContext.Domain.Doors.ValueObjects;
using CascadeEsdm.Contracts.Events;
using CascadeEsdm.SharedKernel.Security;
using CascadeEsdm.Contracts.ValueObjects;
using CascadeEsdm.Contracts.Commands;
using CascadeEsdm.WriteModel.CommandHandling;
using CascadeEsdm.WriteModel.Exceptions;

namespace Cascade.Example.BuildContext.Domain.Doors.Commands;

public record RemoveDoor(DoorId DoorId) : ICommand
{
    public Subject GetSubject(ICommandEnvelope envelope) =>
        Subject.ForAggregate<DoorAggregate>(DoorId.Value);
}

internal class RemoveDoorExecutor : ICommandExecutor<RemoveDoor, DoorAggregate>
{
    public async IAsyncEnumerable<EventEnvelope> ExecuteAsync(
        ICommandEnvelope<RemoveDoor> envelope, DoorAggregate aggregate)
    {
        if (!aggregate.Door.Exists)
            throw new NotFoundException("Door not found");

        yield return envelope.CreateEvent(new DoorRemoved(), aggregate);

        await Task.CompletedTask;
    }

    public Task<ISecurityDescriptor?> GetSecurityDescriptorAsync(
        ICommandEnvelope<RemoveDoor> envelope, DoorAggregate aggregate) =>
        Task.FromResult<ISecurityDescriptor?>(null);
}
