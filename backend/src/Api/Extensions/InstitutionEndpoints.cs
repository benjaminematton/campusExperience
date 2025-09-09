using CampusExperiences.Api.Models;
using CampusExperiences.Application.Queries.Institutions;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CampusExperiences.Api.Extensions;

public static class InstitutionEndpoints
{
    public static void MapInstitutionEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/institutions")
            .WithTags("Institutions")
            .WithOpenApi();

        group.MapGet("", GetInstitutions)
            .WithName("GetInstitutions")
            .WithSummary("Get list of institutions")
            .Produces<ApiResponse<IReadOnlyList<InstitutionDto>>>();
    }

    private static async Task<IResult> GetInstitutions(
        [FromServices] IMediator mediator,
        [FromQuery] int skip = 0,
        [FromQuery] int take = 50,
        CancellationToken cancellationToken = default)
    {
        var query = new ListInstitutionsQuery(skip, take);
        var result = await mediator.Send(query, cancellationToken);

        if (result.IsSuccess)
        {
            return Results.Ok(ApiResponse.Success(result.Value));
        }

        return Results.BadRequest(ApiResponse.Failure<IReadOnlyList<InstitutionDto>>(result.Error));
    }
}
