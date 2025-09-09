namespace CampusExperiences.Domain.Interfaces;

public interface IIdGenerator
{
    Guid NewId();
    string NewStringId();
}
