using Cascade.Example.BuildContext.Domain.Doors.Events;
using Cascade.Example.BuildContext.Domain.Doors.ValueObjects;
using CascadeEsdm.Contracts.Events;
using CascadeEsdm.SharedKernel.Security;
using CascadeEsdm.Contracts.ValueObjects;
using CascadeEsdm.Contracts.Commands;
using CascadeEsdm.WriteModel.CommandHandling;
using CascadeEsdm.WriteModel.Exceptions;

namespace Cascade.Example.BuildContext.Domain.Doors.Commands;

public record OpenDoor(DoorId DoorId) : ICommand
{
    public Subject GetSubject(ICommandEnvelope envelope) =>
        Subject.ForAggregate<DoorAggregate>(DoorId.Value);
}

internal class OpenDoorExecutor : ICommandExecutor<OpenDoor, DoorAggregate>
{
    public async IAsyncEnumerable<EventEnvelope> ExecuteAsync(
        ICommandEnvelope<OpenDoor> envelope, DoorAggregate aggregate)
    {
        if (!aggregate.Door.Exists)
            throw new NotFoundException("Door not found");

        if (!aggregate.Door.IsOpen)
            yield return envelope.CreateEvent(new DoorOpened(), aggregate);

        await Task.CompletedTask;
    }

    public Task<ISecurityDescriptor?> GetSecurityDescriptorAsync(
        ICommandEnvelope<OpenDoor> envelope, DoorAggregate aggregate) =>
        Task.FromResult<ISecurityDescriptor?>(null);
}
