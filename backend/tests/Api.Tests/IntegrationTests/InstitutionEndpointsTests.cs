using CampusExperiences.Api.Models;
using CampusExperiences.Application.Queries.Institutions;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Text.Json;
using Xunit;

namespace CampusExperiences.Api.Tests.IntegrationTests;

public class InstitutionEndpointsTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public InstitutionEndpointsTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task GetInstitutions_ShouldReturnOkWithEmptyList()
    {
        // Act
        var response = await _client.GetAsync("/api/v1/institutions");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var content = await response.Content.ReadAsStringAsync();
        var apiResponse = JsonSerializer.Deserialize<ApiResponse<IReadOnlyList<InstitutionDto>>>(
            content, 
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        apiResponse.Should().NotBeNull();
        apiResponse!.Success.Should().BeTrue();
        apiResponse.Data.Should().NotBeNull();
        apiResponse.Data.Should().BeEmpty();
    }

    [Fact]
    public async Task GetInstitutions_WithPagination_ShouldReturnOk()
    {
        // Act
        var response = await _client.GetAsync("/api/v1/institutions?skip=0&take=10");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetInstitutions_WithInvalidPagination_ShouldReturnBadRequest()
    {
        // Act
        var response = await _client.GetAsync("/api/v1/institutions?skip=-1&take=0");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
