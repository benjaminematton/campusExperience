using CampusExperiences.Domain.Common;
using CampusExperiences.Domain.ValueObjects;

namespace CampusExperiences.Domain.Entities;

public enum PromoType
{
    Percentage,
    FixedAmount
}

public class Promo : BaseEntity
{
    public string Code { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public PromoType Type { get; private set; }
    public decimal Value { get; private set; }
    public Money? MaxDiscountAmount { get; private set; }
    public Money? MinOrderAmount { get; private set; }
    public DateRange ValidityPeriod { get; private set; } = null!;
    public int UsageLimit { get; private set; }
    public int UsedCount { get; private set; } = 0;
    public bool IsActive { get; private set; } = true;

    // Navigation properties
    public Guid? ExperienceId { get; private set; }
    public Experience? Experience { get; private set; }

    public Guid? BusinessId { get; private set; }
    public Business? Business { get; private set; }

    public bool IsValid => IsActive && ValidityPeriod.Contains(DateTime.UtcNow) && UsedCount < UsageLimit;
    public bool IsExpired => DateTime.UtcNow > ValidityPeriod.EndDate;
    public bool IsUsageLimitReached => UsedCount >= UsageLimit;

    private Promo() { } // EF Core constructor

    public static Promo Create(
        string code,
        string description,
        PromoType type,
        decimal value,
        DateRange validityPeriod,
        int usageLimit,
        Money? maxDiscountAmount = null,
        Money? minOrderAmount = null,
        Guid? experienceId = null,
        Guid? businessId = null)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Code cannot be null or empty", nameof(code));

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description cannot be null or empty", nameof(description));

        if (value <= 0)
            throw new ArgumentException("Value must be greater than zero", nameof(value));

        if (type == PromoType.Percentage && value > 100)
            throw new ArgumentException("Percentage value cannot exceed 100", nameof(value));

        if (usageLimit <= 0)
            throw new ArgumentException("Usage limit must be greater than zero", nameof(usageLimit));

        return new Promo
        {
            Code = code.ToUpperInvariant(),
            Description = description,
            Type = type,
            Value = value,
            ValidityPeriod = validityPeriod,
            UsageLimit = usageLimit,
            MaxDiscountAmount = maxDiscountAmount,
            MinOrderAmount = minOrderAmount,
            ExperienceId = experienceId,
            BusinessId = businessId
        };
    }

    public void UpdateDetails(
        string description,
        PromoType type,
        decimal value,
        DateRange validityPeriod,
        int usageLimit,
        Money? maxDiscountAmount = null,
        Money? minOrderAmount = null)
    {
        if (UsedCount > 0)
            throw new InvalidOperationException("Cannot update promo that has been used");

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description cannot be null or empty", nameof(description));

        Description = description;
        Type = type;
        Value = value;
        ValidityPeriod = validityPeriod;
        UsageLimit = usageLimit;
        MaxDiscountAmount = maxDiscountAmount;
        MinOrderAmount = minOrderAmount;
        MarkAsUpdated();
    }

    public Money CalculateDiscount(Money orderAmount)
    {
        if (!IsValid)
            throw new InvalidOperationException("Promo is not valid");

        if (MinOrderAmount != null && orderAmount.Amount < MinOrderAmount.Amount)
            throw new InvalidOperationException($"Order amount must be at least {MinOrderAmount}");

        Money discount;

        if (Type == PromoType.Percentage)
        {
            discount = orderAmount.Multiply(Value / 100);
        }
        else
        {
            discount = Money.Create(Value, orderAmount.Currency);
        }

        // Apply maximum discount limit if specified
        if (MaxDiscountAmount != null && discount.Amount > MaxDiscountAmount.Amount)
        {
            discount = MaxDiscountAmount;
        }

        // Discount cannot exceed order amount
        if (discount.Amount > orderAmount.Amount)
        {
            discount = orderAmount;
        }

        return discount;
    }

    public void Use()
    {
        if (!IsValid)
            throw new InvalidOperationException("Promo is not valid");

        UsedCount++;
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
