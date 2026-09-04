using System;
using CascadeEsdm.SharedKernel.Events;

namespace Cascade.Example.BuildContext.Schema.Doors.Events;
public record DoorRemoved() : IDomainEvent;