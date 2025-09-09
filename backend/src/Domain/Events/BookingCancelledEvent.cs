using CampusExperiences.Domain.Common;

namespace CampusExperiences.Domain.Events;

public record BookingCancelledEvent(
    Guid BookingId,
    Guid ExperienceId,
    Guid StudentId,
    int Quantity,
    string Reason) : BaseDomainEvent;
