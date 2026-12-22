using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace VisionLab.Api.Tests;

public class ApiIntegrationTests : IClassFixture<VisionLabApiFactory>
{
    private readonly VisionLabApiFactory _factory;

    public ApiIntegrationTests(VisionLabApiFactory factory) => _factory = factory;

    [Fact]
    public async Task Protected_endpoint_rejects_anonymous_requests()
    {
        await _factory.EnsureDatabaseAsync();
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/api/Member",
            new { fullName = "Anonymous", memberType = "Student" }
        );

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_returns_a_token_that_can_read_members()
    {
        await _factory.SeedAccountAsync();
        var client = _factory.CreateClient();

        var login = await client.PostAsJsonAsync(
            "/api/Account/login",
            new { email = "admin@example.com", password = "Password123!" }
        );
        var body = await login.Content.ReadFromJsonAsync<JsonElement>();
        var token = body.GetProperty("data").GetProperty("token").GetString();

        Assert.False(string.IsNullOrEmpty(token));

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var members = await client.GetAsync("/api/Member");
        Assert.Equal(HttpStatusCode.OK, members.StatusCode);
    }

    [Fact]
    public async Task Changing_member_type_keeps_slug_and_publication_relations()
    {
        var (memberId, _) = await _factory.SeedMemberWithPublicationAsync();
        var client = await _factory.CreateAuthenticatedClientAsync();

        var response = await client.PutAsJsonAsync(
            $"/api/Member/{memberId}",
            new
            {
                fullName = "Renamed Member",
                memberType = "Student",
                studentDetails = new { studentType = "Ph.D. Courses" },
            }
        );

        Assert.True(
            response.StatusCode == HttpStatusCode.OK,
            $"{response.StatusCode}: {await response.Content.ReadAsStringAsync()}"
        );

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<VisionlabContext>();
        var member = await db.Members.FindAsync(memberId);
        Assert.NotNull(member);
        Assert.False(string.IsNullOrEmpty(member!.Slug));
        Assert.True(await db.PublicationAuthorRelations.AnyAsync(r => r.MemberId == memberId));
    }
}
