using System;
using CascadeEsdm.Contracts.Events;

namespace Cascade.Example.BuildContext.Schema.Doors.Events;
public record DoorAdded(Guid DoorId, string Name) : IDomainEvent;