using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using DataAccess.Models;
using DataAccess.Repositories.MemberRepository;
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
        using (var beforeScope = _factory.Services.CreateScope())
        {
            var beforeDb = beforeScope.ServiceProvider.GetRequiredService<VisionlabContext>();
            var before = await beforeDb.Members.FindAsync(memberId);
            Assert.Equal("relation-test", before!.Slug);
        }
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
        Assert.Equal("relation-test", member!.Slug);
        Assert.True(await db.PublicationAuthorRelations.AnyAsync(r => r.MemberId == memberId));
    }

    [Fact]
    public async Task Public_member_response_does_not_expose_email()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/Member");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.DoesNotContain(
            "email",
            await response.Content.ReadAsStringAsync(),
            StringComparison.OrdinalIgnoreCase
        );
    }

    [Fact]
    public async Task Only_admins_can_register_accounts()
    {
        var editor = await _factory.CreateAuthenticatedClientAsync(
            "editor@example.com",
            "Password123!",
            "Editor"
        );
        var admin = await _factory.CreateAuthenticatedClientAsync();
        var body = new
        {
            email = $"new-{Guid.NewGuid():N}@x.io",
            password = "Password123!",
            name = "New Editor",
        };

        var forbidden = await editor.PostAsJsonAsync("/api/Account/register", body);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);

        var created = await admin.PostAsJsonAsync("/api/Account/register", body);
        var token = admin.DefaultRequestHeaders.Authorization!.Parameter!;
        var jwt = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler().ReadJwtToken(token);
        var claims = string.Join(",", jwt.Claims.Select(cl => $"{cl.Type}={cl.Value}"));
        Assert.True(created.StatusCode == HttpStatusCode.OK, $"{created.StatusCode} claims: {claims}");
    }

    [Fact]
    public async Task Failed_publication_create_leaves_no_partial_row()
    {
        var (memberId, _) = await _factory.SeedMemberWithPublicationAsync();
        var client = await _factory.CreateAuthenticatedClientAsync();
        Guid typeId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VisionlabContext>();
            typeId = (await db.PublicationTypes.FirstAsync()).Id;
        }

        var title = $"tx-{Guid.NewGuid():N}";
        await client.PostAsJsonAsync(
            "/api/Publication",
            new
            {
                title,
                authors = "Nobody",
                publicationTypeId = typeId,
                authorDetails = new[]
                {
                    new { memberId, authorOrder = 1, isCorrespondingAuthor = false, isEqualContribution = false },
                    new { memberId, authorOrder = 2, isCorrespondingAuthor = false, isEqualContribution = false },
                },
                keywords = Array.Empty<string>(),
            }
        );

        using var checkScope = _factory.Services.CreateScope();
        var checkDb = checkScope.ServiceProvider.GetRequiredService<VisionlabContext>();
        Assert.False(await checkDb.Publications.AnyAsync(x => x.Title == title));
    }

    [Fact]
    public async Task Comment_ownership_is_enforced_and_token_is_not_exposed()
    {
        var newsId = await _factory.SeedNewsAsync();
        var author = await _factory.CreateAuthenticatedClientAsync("author@example.com", "Password123!", "Editor");
        var other = await _factory.CreateAuthenticatedClientAsync("other@example.com", "Password123!", "Editor");
        var admin = await _factory.CreateAuthenticatedClientAsync();

        var created = await author.PostAsJsonAsync("/api/Comment", new { newsId, content = "hello" });
        var createdBody = await created.Content.ReadFromJsonAsync<JsonElement>();
        var commentId = createdBody.GetProperty("data").GetGuid();

        var listed = await author.GetAsync($"/api/Comment/news/{newsId}?page=1&pageSize=1");
        var listedBody = await listed.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(1, listedBody.GetProperty("data").GetProperty("items").GetArrayLength());
        Assert.Equal(1, listedBody.GetProperty("data").GetProperty("pageSize").GetInt32());

        using (var afterCreate = _factory.Services.CreateScope())
        {
            var db = afterCreate.ServiceProvider.GetRequiredService<VisionlabContext>();
            Assert.Equal(1, (await db.News.FindAsync(newsId))!.CommentsCount);
        }

        var updateByOther = await other.PutAsJsonAsync($"/api/Comment/{commentId}", new { content = "hijacked" });
        Assert.Equal(HttpStatusCode.Forbidden, updateByOther.StatusCode);

        var deleteByOther = await other.DeleteAsync($"/api/Comment/{commentId}");
        Assert.Equal(HttpStatusCode.Forbidden, deleteByOther.StatusCode);

        var updateByAuthor = await author.PutAsJsonAsync($"/api/Comment/{commentId}", new { content = "edited" });
        Assert.Equal(HttpStatusCode.OK, updateByAuthor.StatusCode);

        var read = await author.GetAsync($"/api/Comment/{commentId}");
        Assert.DoesNotContain("token", (await read.Content.ReadAsStringAsync()).ToLowerInvariant());

        var deleteByAdmin = await admin.DeleteAsync($"/api/Comment/{commentId}");
        Assert.Equal(HttpStatusCode.OK, deleteByAdmin.StatusCode);

        using (var afterDelete = _factory.Services.CreateScope())
        {
            var db = afterDelete.ServiceProvider.GetRequiredService<VisionlabContext>();
            Assert.Equal(0, (await db.News.FindAsync(newsId))!.CommentsCount);
        }

        var deleteAgain = await admin.DeleteAsync($"/api/Comment/{commentId}");
        Assert.Equal(HttpStatusCode.NotFound, deleteAgain.StatusCode);
    }

    [Fact]
    public async Task Refresh_tokens_rotate_and_revoke()
    {
        await _factory.SeedAccountAsync();
        var client = _factory.CreateClient();

        var login = await client.PostAsJsonAsync(
            "/api/Account/login",
            new { email = "admin@example.com", password = "Password123!" }
        );
        var body = await login.Content.ReadFromJsonAsync<JsonElement>();
        var refresh = body.GetProperty("data").GetProperty("refreshToken").GetString();

        var rotated = await client.PostAsJsonAsync("/api/Account/refresh", new { refreshToken = refresh });
        Assert.Equal(HttpStatusCode.OK, rotated.StatusCode);
        var rotatedBody = await rotated.Content.ReadFromJsonAsync<JsonElement>();
        var newRefresh = rotatedBody.GetProperty("data").GetProperty("refreshToken").GetString();
        Assert.NotEqual(refresh, newRefresh);

        var reused = await client.PostAsJsonAsync("/api/Account/refresh", new { refreshToken = refresh });
        Assert.Equal(HttpStatusCode.Unauthorized, reused.StatusCode);

        var logout = await client.PostAsJsonAsync("/api/Account/logout", new { refreshToken = newRefresh });
        Assert.Equal(HttpStatusCode.OK, logout.StatusCode);

        var afterLogout = await client.PostAsJsonAsync("/api/Account/refresh", new { refreshToken = newRefresh });
        Assert.Equal(HttpStatusCode.Unauthorized, afterLogout.StatusCode);
    }

    [Fact]
    public async Task News_list_is_paginated()
    {
        await _factory.SeedNewsAsync();
        await _factory.SeedNewsAsync();
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/News?page=1&pageSize=1");
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        var data = body.GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(1, data.GetProperty("items").GetArrayLength());
        Assert.Equal(1, data.GetProperty("page").GetInt32());
        Assert.Equal(1, data.GetProperty("pageSize").GetInt32());
        Assert.True(data.GetProperty("total").GetInt32() >= 2);
    }

    [Fact]
    public async Task Logout_all_revokes_the_access_token()
    {
        await _factory.SeedAccountAsync();
        var client = _factory.CreateClient();
        var login = await client.PostAsJsonAsync(
            "/api/Account/login",
            new { email = "admin@example.com", password = "Password123!" }
        );
        var body = await login.Content.ReadFromJsonAsync<JsonElement>();
        var access = body.GetProperty("data").GetProperty("token").GetString();
        var refresh = body.GetProperty("data").GetProperty("refreshToken").GetString();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", access);

        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/Member")).StatusCode);
        var newsId = await _factory.SeedNewsAsync();
        Assert.Equal(
            HttpStatusCode.OK,
            (await client.PostAsJsonAsync("/api/Comment", new { newsId, content = "before logout" })).StatusCode
        );
        Assert.Equal(HttpStatusCode.OK, (await client.PostAsync("/api/Account/logout-all", null)).StatusCode);
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VisionlabContext>();
            Assert.Equal(1, await db.Accounts.Where(a => a.Email == "admin@example.com").Select(a => a.TokenVersion).FirstAsync());
        }
        Assert.Equal(
            HttpStatusCode.Unauthorized,
            (await client.PostAsJsonAsync("/api/Comment", new { newsId, content = "after logout" })).StatusCode
        );
        Assert.Equal(
            HttpStatusCode.Unauthorized,
            (await client.PostAsJsonAsync("/api/Account/refresh", new { refreshToken = refresh })).StatusCode
        );
    }

    [Fact]
    public async Task Member_list_is_paginated()
    {
        await _factory.SeedMembersAsync("Faculty", 3);
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/Member?page=1&pageSize=2");
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        var data = body.GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2, data.GetProperty("items").GetArrayLength());
        Assert.True(data.GetProperty("total").GetInt32() >= 3);
    }

    [Fact]
    public async Task Product_list_is_paginated()
    {
        await _factory.SeedProductsAsync(3);
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/Product?page=1&pageSize=2");
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        var data = body.GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2, data.GetProperty("items").GetArrayLength());
        Assert.True(data.GetProperty("total").GetInt32() >= 3);
    }

    [Fact]
    public async Task Member_type_list_is_paginated()
    {
        await _factory.SeedMembersAsync("Faculty", 3);
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/Member/type/Faculty?page=1&pageSize=2");
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        var data = body.GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2, data.GetProperty("items").GetArrayLength());
        Assert.Equal(2, data.GetProperty("pageSize").GetInt32());
        Assert.True(data.GetProperty("total").GetInt32() >= 3);
    }

    [Fact]
    public async Task Concurrent_member_edits_are_rejected()
    {
        var (memberId, _) = await _factory.SeedMemberWithPublicationAsync();
        using var first = _factory.Services.CreateScope();
        using var second = _factory.Services.CreateScope();
        var firstRepo = first.ServiceProvider.GetRequiredService<IMemberRepository>();
        var secondRepo = second.ServiceProvider.GetRequiredService<IMemberRepository>();
        var firstCopy = await firstRepo.Get(memberId);
        var secondCopy = await secondRepo.Get(memberId);

        firstCopy!.FullName = "First writer";
        await firstRepo.Update(firstCopy);

        secondCopy!.FullName = "Second writer";
        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => secondRepo.Update(secondCopy));
    }

    [Fact]
    public async Task Publication_list_is_paginated()
    {
        await _factory.SeedMemberWithPublicationAsync();
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/Publication?page=1&pageSize=1");
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        var data = body.GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(1, data.GetProperty("items").GetArrayLength());
        Assert.True(data.GetProperty("total").GetInt32() >= 1);
    }

    [Fact]
    public async Task Login_is_rate_limited()
    {
        using var factory = new VisionLabApiFactory();
        await factory.SeedAccountAsync();
        var client = factory.CreateClient();

        HttpStatusCode last = HttpStatusCode.OK;
        for (var i = 0; i < 11; i++)
        {
            var response = await client.PostAsJsonAsync(
                "/api/Account/login",
                new { email = "admin@example.com", password = "wrong-password" }
            );
            last = response.StatusCode;
        }

        Assert.Equal(HttpStatusCode.TooManyRequests, last);
    }
}
