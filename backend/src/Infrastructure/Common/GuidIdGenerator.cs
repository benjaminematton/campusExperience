using CampusExperiences.Domain.Interfaces;

namespace CampusExperiences.Infrastructure.Common;

public class GuidIdGenerator : IIdGenerator
{
    public Guid NewId() => Guid.NewGuid();

    public string NewStringId() => Guid.NewGuid().ToString("N");
}
