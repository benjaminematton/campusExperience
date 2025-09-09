using CampusExperiences.Api.Models;
using CampusExperiences.Application.Commands.Businesses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CampusExperiences.Api.Extensions;

public static class BusinessEndpoints
{
    public static void MapBusinessEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/businesses")
            .WithTags("Businesses")
            .WithOpenApi();

        group.MapPost("", CreateBusiness)
            .WithName("CreateBusiness")
            .WithSummary("Create a new business")
            .Produces<ApiResponse<Guid>>(201)
            .Produces<ApiResponse<Guid>>(400);

        group.MapPost("{id:guid}/approve", ApproveBusiness)
            .WithName("ApproveBusiness")
            .WithSummary("Approve a business (Admin only)")
            .RequireAuthorization("Admin")
            .Produces<ApiResponse<object>>(200)
            .Produces<ApiResponse<object>>(400)
            .Produces(401)
            .Produces(403);
    }

    private static async Task<IResult> CreateBusiness(
        [FromBody] CreateBusinessRequest request,
        [FromServices] IMediator mediator,
        CancellationToken cancellationToken)
    {
        var command = new CreateBusinessCommand(
            request.Name,
            request.Description,
            request.ContactEmail,
            request.ContactPhone,
            request.InstitutionId,
            request.Website,
            request.LogoUrl);

        var result = await mediator.Send(command, cancellationToken);

        if (result.IsSuccess)
        {
            return Results.Created($"/api/v1/businesses/{result.Value}", 
                ApiResponse.Success(result.Value));
        }

        return Results.BadRequest(ApiResponse.Failure<Guid>(result.Error));
    }

    private static async Task<IResult> ApproveBusiness(
        [FromRoute] Guid id,
        [FromServices] IMediator mediator,
        ClaimsPrincipal user,
        CancellationToken cancellationToken)
    {
        var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            return Results.BadRequest(ApiResponse.Failure<object>("Invalid user ID"));
        }

        var command = new ApproveBusinessCommand(id, userId);
        var result = await mediator.Send(command, cancellationToken);

        if (result.IsSuccess)
        {
            return Results.Ok(ApiResponse.Success<object>(new { Message = "Business approved successfully" }));
        }

        return Results.BadRequest(ApiResponse.Failure<object>(result.Error));
    }
}
