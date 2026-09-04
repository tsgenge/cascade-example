using CascadeEsdm.SharedKernel.Events;
using CascadeEsdm.WriteModel.Hydration;
using Cascade.Example.BuildContext.Domain.Doors.ValueObjects;

namespace Cascade.Example.BuildContext.Domain.Doors.Events;

public record DoorRemoved() : IDomainEvent;

internal class DoorRemovedApplier : IEventApplier<DoorRemoved, DoorAggregate>
{
    public void Apply(DoorAggregate aggregate, DoorRemoved @event, EventEnvelope envelope)
    {
        aggregate.Door.Id = DoorId.Empty;
        aggregate.Door.Name = DoorName.Empty;
        aggregate.Door.IsOpen = false;
    }
}
