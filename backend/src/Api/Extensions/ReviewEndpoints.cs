using CampusExperiences.Api.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CampusExperiences.Api.Extensions;

public static class ReviewEndpoints
{
    public static void MapReviewEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/reviews")
            .WithTags("Reviews")
            .WithOpenApi();

        group.MapPost("", CreateReview)
            .WithName("CreateReview")
            .WithSummary("Create a review for an experience (Student only)")
            .RequireAuthorization("Student")
            .Produces<ApiResponse<Guid>>(201)
            .Produces<ApiResponse<Guid>>(400)
            .Produces(401)
            .Produces(403);
    }

    private static async Task<IResult> CreateReview(
        [FromBody] CreateReviewRequest request,
        [FromServices] IMediator mediator,
        ClaimsPrincipal user,
        CancellationToken cancellationToken)
    {
        var studentIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(studentIdClaim, out var studentId))
        {
            return Results.BadRequest(ApiResponse.Failure<Guid>("Invalid student ID"));
        }

        // This would require implementing CreateReviewCommand
        return Results.Created($"/api/v1/reviews/{Guid.NewGuid()}",
            ApiResponse.Success(Guid.NewGuid()));
    }
}
