using CampusExperiences.Domain.Common;

namespace CampusExperiences.Domain.Events;

public record BusinessApprovedEvent(
    Guid BusinessId,
    string BusinessName) : BaseDomainEvent;
