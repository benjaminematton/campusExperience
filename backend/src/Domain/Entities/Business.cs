using CampusExperiences.Domain.Common;
using CampusExperiences.Domain.Events;

namespace CampusExperiences.Domain.Entities;

public enum BusinessStatus
{
    Pending,
    Approved,
    Rejected
}

public class Business : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string ContactEmail { get; private set; } = string.Empty;
    public string ContactPhone { get; private set; } = string.Empty;
    public string? Website { get; private set; }
    public string? LogoUrl { get; private set; }
    public BusinessStatus Status { get; private set; } = BusinessStatus.Pending;
    public string? StripeAccountId { get; private set; }
    public string? RejectionReason { get; private set; }
    public DateTime? ApprovedAt { get; private set; }
    public Guid? ApprovedBy { get; private set; }

    // Navigation properties
    public Guid InstitutionId { get; private set; }
    public Institution Institution { get; private set; } = null!;

    private readonly List<Experience> _experiences = new();
    public IReadOnlyCollection<Experience> Experiences => _experiences.AsReadOnly();

    private Business() { } // EF Core constructor

    public static Business Create(
        string name,
        string description,
        string contactEmail,
        string contactPhone,
        Guid institutionId,
        string? website = null,
        string? logoUrl = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be null or empty", nameof(name));

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description cannot be null or empty", nameof(description));

        if (string.IsNullOrWhiteSpace(contactEmail))
            throw new ArgumentException("Contact email cannot be null or empty", nameof(contactEmail));

        if (string.IsNullOrWhiteSpace(contactPhone))
            throw new ArgumentException("Contact phone cannot be null or empty", nameof(contactPhone));

        if (institutionId == Guid.Empty)
            throw new ArgumentException("Institution ID cannot be empty", nameof(institutionId));

        return new Business
        {
            Name = name,
            Description = description,
            ContactEmail = contactEmail,
            ContactPhone = contactPhone,
            InstitutionId = institutionId,
            Website = website,
            LogoUrl = logoUrl,
            Status = BusinessStatus.Pending
        };
    }

    public void UpdateDetails(
        string name,
        string description,
        string contactEmail,
        string contactPhone,
        string? website = null,
        string? logoUrl = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be null or empty", nameof(name));

        Name = name;
        Description = description;
        ContactEmail = contactEmail;
        ContactPhone = contactPhone;
        Website = website;
        LogoUrl = logoUrl;
        MarkAsUpdated();
    }

    public void Approve(Guid approvedBy)
    {
        if (Status == BusinessStatus.Approved)
            throw new InvalidOperationException("Business is already approved");

        Status = BusinessStatus.Approved;
        ApprovedAt = DateTime.UtcNow;
        ApprovedBy = approvedBy;
        RejectionReason = null;
        MarkAsUpdated();

        AddDomainEvent(new BusinessApprovedEvent(Id, Name));
    }

    public void Reject(string reason, Guid rejectedBy)
    {
        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Rejection reason cannot be null or empty", nameof(reason));

        if (Status == BusinessStatus.Rejected)
            throw new InvalidOperationException("Business is already rejected");

        Status = BusinessStatus.Rejected;
        RejectionReason = reason;
        ApprovedAt = null;
        ApprovedBy = rejectedBy;
        MarkAsUpdated();
    }

    public void SetStripeAccountId(string stripeAccountId)
    {
        if (string.IsNullOrWhiteSpace(stripeAccountId))
            throw new ArgumentException("Stripe account ID cannot be null or empty", nameof(stripeAccountId));

        if (Status != BusinessStatus.Approved)
            throw new InvalidOperationException("Business must be approved before setting Stripe account");

        StripeAccountId = stripeAccountId;
        MarkAsUpdated();
    }

    public bool CanCreateExperiences()
    {
        return Status == BusinessStatus.Approved && !string.IsNullOrEmpty(StripeAccountId);
    }

    public void AddExperience(Experience experience)
    {
        if (!CanCreateExperiences())
            throw new InvalidOperationException("Business cannot create experiences in current state");

        _experiences.Add(experience);
        MarkAsUpdated();
    }
}
