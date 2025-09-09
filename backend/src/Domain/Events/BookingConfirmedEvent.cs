using CampusExperiences.Domain.Common;

namespace CampusExperiences.Domain.Events;

public record BookingConfirmedEvent(
    Guid BookingId,
    Guid ExperienceId,
    Guid StudentId,
    int Quantity) : BaseDomainEvent;
