using CampusExperiences.Domain.Common;

namespace CampusExperiences.Domain.Entities;

public class Institution : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string Address { get; private set; } = string.Empty;
    public string City { get; private set; } = string.Empty;
    public string State { get; private set; } = string.Empty;
    public string Country { get; private set; } = string.Empty;
    public string PostalCode { get; private set; } = string.Empty;
    public string? Website { get; private set; }
    public string? LogoUrl { get; private set; }
    public bool IsActive { get; private set; } = true;

    // Navigation properties
    private readonly List<Business> _businesses = new();
    public IReadOnlyCollection<Business> Businesses => _businesses.AsReadOnly();

    private readonly List<Student> _students = new();
    public IReadOnlyCollection<Student> Students => _students.AsReadOnly();

    private Institution() { } // EF Core constructor

    public static Institution Create(
        string name,
        string description,
        string address,
        string city,
        string state,
        string country,
        string postalCode,
        string? website = null,
        string? logoUrl = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be null or empty", nameof(name));

        if (string.IsNullOrWhiteSpace(address))
            throw new ArgumentException("Address cannot be null or empty", nameof(address));

        if (string.IsNullOrWhiteSpace(city))
            throw new ArgumentException("City cannot be null or empty", nameof(city));

        if (string.IsNullOrWhiteSpace(state))
            throw new ArgumentException("State cannot be null or empty", nameof(state));

        if (string.IsNullOrWhiteSpace(country))
            throw new ArgumentException("Country cannot be null or empty", nameof(country));

        return new Institution
        {
            Name = name,
            Description = description,
            Address = address,
            City = city,
            State = state,
            Country = country,
            PostalCode = postalCode,
            Website = website,
            LogoUrl = logoUrl
        };
    }

    public void UpdateDetails(
        string name,
        string description,
        string address,
        string city,
        string state,
        string country,
        string postalCode,
        string? website = null,
        string? logoUrl = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be null or empty", nameof(name));

        Name = name;
        Description = description;
        Address = address;
        City = city;
        State = state;
        Country = country;
        PostalCode = postalCode;
        Website = website;
        LogoUrl = logoUrl;
        MarkAsUpdated();
    }

    public void Deactivate()
    {
        IsActive = false;
        MarkAsUpdated();
    }

    public void Activate()
    {
        IsActive = true;
        MarkAsUpdated();
    }
}
