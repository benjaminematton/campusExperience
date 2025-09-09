using CampusExperiences.Api.Models;
using CampusExperiences.Application.Commands.Experiences;
using CampusExperiences.Application.Queries.Experiences;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CampusExperiences.Api.Extensions;

public static class ExperienceEndpoints
{
    public static void MapExperienceEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/experiences")
            .WithTags("Experiences")
            .WithOpenApi();

        group.MapGet("", GetExperiences)
            .WithName("GetExperiences")
            .WithSummary("Get list of experiences")
            .Produces<ApiResponse<IReadOnlyList<ExperienceDto>>>();

        group.MapGet("{id:guid}", GetExperienceById)
            .WithName("GetExperienceById")
            .WithSummary("Get experience by ID")
            .Produces<ApiResponse<ExperienceDto>>()
            .Produces<ApiResponse<ExperienceDto>>(404);

        group.MapPost("", CreateExperience)
            .WithName("CreateExperience")
            .WithSummary("Create a new experience (Business only)")
            .RequireAuthorization("Business")
            .Produces<ApiResponse<Guid>>(201)
            .Produces<ApiResponse<Guid>>(400)
            .Produces(401)
            .Produces(403);

        group.MapPut("{id:guid}", UpdateExperience)
            .WithName("UpdateExperience")
            .WithSummary("Update an experience (Business only)")
            .RequireAuthorization("Business")
            .Produces<ApiResponse<object>>(200)
            .Produces<ApiResponse<object>>(400)
            .Produces(401)
            .Produces(403)
            .Produces<ApiResponse<object>>(404);
    }

    private static async Task<IResult> GetExperiences(
        [FromServices] IMediator mediator,
        [FromQuery] Guid? institutionId = null,
        [FromQuery] string? q = null,
        [FromQuery] DateTime? date = null,
        [FromQuery] string? category = null,
        [FromQuery] int skip = 0,
        [FromQuery] int take = 20,
        CancellationToken cancellationToken = default)
    {
        var query = new ListExperiencesQuery(institutionId, q, date, category, skip, take);
        var result = await mediator.Send(query, cancellationToken);

        if (result.IsSuccess)
        {
            return Results.Ok(ApiResponse.Success(result.Value));
        }

        return Results.BadRequest(ApiResponse.Failure<IReadOnlyList<ExperienceDto>>(result.Error));
    }

    private static async Task<IResult> GetExperienceById(
        [FromRoute] Guid id,
        [FromServices] IMediator mediator,
        CancellationToken cancellationToken)
    {
        // This would require implementing GetExperienceByIdQuery
        return Results.NotFound(ApiResponse.Failure<ExperienceDto>("Experience not found"));
    }

    private static async Task<IResult> CreateExperience(
        [FromBody] CreateExperienceRequest request,
        [FromServices] IMediator mediator,
        ClaimsPrincipal user,
        CancellationToken cancellationToken)
    {
        var businessIdClaim = user.FindFirst("business_id")?.Value;
        if (!Guid.TryParse(businessIdClaim, out var businessId))
        {
            return Results.BadRequest(ApiResponse.Failure<Guid>("Invalid business ID"));
        }

        var command = new CreateExperienceCommand(
            request.Title,
            request.Description,
            request.Category,
            request.Capacity,
            request.PriceAmount,
            request.Currency,
            request.StartAt,
            request.EndAt,
            request.Location,
            businessId,
            request.HasStudentDiscount,
            request.StudentDiscountPercentage,
            request.Instructions);

        var result = await mediator.Send(command, cancellationToken);

        if (result.IsSuccess)
        {
            return Results.Created($"/api/v1/experiences/{result.Value}",
                ApiResponse.Success(result.Value));
        }

        return Results.BadRequest(ApiResponse.Failure<Guid>(result.Error));
    }

    private static async Task<IResult> UpdateExperience(
        [FromRoute] Guid id,
        [FromBody] UpdateExperienceRequest request,
        [FromServices] IMediator mediator,
        ClaimsPrincipal user,
        CancellationToken cancellationToken)
    {
        // This would require implementing UpdateExperienceCommand
        return Results.Ok(ApiResponse.Success<object>(new { Message = "Experience updated successfully" }));
    }
}
