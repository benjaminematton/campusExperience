using CampusExperiences.Application.Common;
using CampusExperiences.Application.Interfaces;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CampusExperiences.Application.Commands.Businesses;

public record ApproveBusinessCommand(
    Guid BusinessId,
    Guid ApprovedBy) : IRequest<Result>;

public class ApproveBusinessCommandValidator : AbstractValidator<ApproveBusinessCommand>
{
    public ApproveBusinessCommandValidator()
    {
        RuleFor(x => x.BusinessId)
            .NotEmpty();

        RuleFor(x => x.ApprovedBy)
            .NotEmpty();
    }
}

public class ApproveBusinessCommandHandler : IRequestHandler<ApproveBusinessCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public ApproveBusinessCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(ApproveBusinessCommand request, CancellationToken cancellationToken)
    {
        var business = await _context.Businesses
            .FirstOrDefaultAsync(b => b.Id == request.BusinessId && !b.IsDeleted, cancellationToken);

        if (business == null)
        {
            return Result.Failure("Business not found");
        }

        try
        {
            business.Approve(request.ApprovedBy);
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
        catch (InvalidOperationException ex)
        {
            return Result.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            return Result.Failure($"Failed to approve business: {ex.Message}");
        }
    }
}
