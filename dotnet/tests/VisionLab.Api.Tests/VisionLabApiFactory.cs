using BusinessObject.Utilities;
using DataAccess.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace VisionLab.Api.Tests;

public class VisionLabApiFactory : WebApplicationFactory<Program>
{
    public static readonly string ConnectionString =
        Environment.GetEnvironmentVariable("VISIONLAB_TEST_MYSQL")
        ?? "Server=127.0.0.1;Port=33077;Database=visionlab_review;User=root;Password=visionlab-review-local;Charset=utf8mb4;";

    public static readonly string JwtSecret =
        Environment.GetEnvironmentVariable("VISIONLAB_TEST_JWT")
        ?? "integration-test-secret-with-32-bytes!!";

    private static bool _databaseReady;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, config) =>
            config.AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["ConnectionStrings:DefaultConnection"] = ConnectionString,
                    ["JwtSettings:SecretKey"] = JwtSecret,
                    ["JwtSettings:Issuer"] = "visionlab-test",
                    ["JwtSettings:Audience"] = "visionlab-test",
                }
            )
        );
    }

    public async Task EnsureDatabaseAsync()
    {
        if (_databaseReady) return;
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<VisionlabContext>();
        await db.Database.EnsureDeletedAsync();
        await db.Database.MigrateAsync();
        _databaseReady = true;
    }

    public async Task SeedAccountAsync(
        string email = "admin@example.com",
        string password = "Password123!",
        string role = "Admin"
    )
    {
        await EnsureDatabaseAsync();
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<VisionlabContext>();
        if (await db.Accounts.AnyAsync(a => a.Email == email)) return;

        var hashed = Encoder.CreateHashPassword(password);
        db.Accounts.Add(
            new Account
            {
                Id = Guid.NewGuid(),
                Email = email,
                Name = "Test Admin",
                Password = hashed.HashedPassword,
                Salt = hashed.Salt,
                Role = role,
            }
        );
        await db.SaveChangesAsync();
    }

    public async Task<HttpClient> CreateAuthenticatedClientAsync(
        string email = "admin@example.com",
        string password = "Password123!",
        string role = "Admin"
    )
    {
        await SeedAccountAsync(email, password, role);
        var client = CreateClient();
        var login = await client.PostAsJsonAsync(
            "/api/Account/login",
            new { email, password }
        );
        var body = await login.Content.ReadFromJsonAsync<JsonElement>();
        var token = body.GetProperty("data").GetProperty("token").GetString();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    public async Task<Guid> SeedNewsAsync()
    {
        await EnsureDatabaseAsync();
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<VisionlabContext>();
        var news = new News
        {
            Id = Guid.NewGuid(),
            Title = "Comment Target",
            Content = "Body",
            PublishedDate = DateTime.Now,
            CreatedAt = DateTime.Now,
        };
        db.News.Add(news);
        await db.SaveChangesAsync();
        return news.Id;
    }

    public async Task SeedProductsAsync(int count)
    {
        await EnsureDatabaseAsync();
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<VisionlabContext>();
        for (var i = 0; i < count; i++)
        {
            db.Products.Add(new Product
            {
                Id = Guid.NewGuid(),
                Title = $"Product {Guid.NewGuid():N}",
                Slug = $"product-{Guid.NewGuid():N}",
                CreatedAt = DateTime.Now,
            });
        }
        await db.SaveChangesAsync();
    }

    public async Task SeedMembersAsync(string memberType, int count)
    {
        await EnsureDatabaseAsync();
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<VisionlabContext>();
        for (var i = 0; i < count; i++)
        {
            db.Members.Add(new Member
            {
                Id = Guid.NewGuid(),
                FullName = $"Seed {memberType} {Guid.NewGuid():N}",
                MemberType = memberType,
                Slug = $"seed-{Guid.NewGuid():N}",
                CreatedAt = DateTime.Now,
            });
        }
        await db.SaveChangesAsync();
    }

    public async Task<(Guid MemberId, Guid PublicationId)> SeedMemberWithPublicationAsync()
    {
        await EnsureDatabaseAsync();
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<VisionlabContext>();

        var member = new Member
        {
            Id = Guid.NewGuid(),
            FullName = "Relation Test",
            MemberType = "Faculty",
            Slug = "relation-test",
            CreatedAt = DateTime.Now,
        };
        var type = new PublicationType { Id = Guid.NewGuid(), TypeName = "Journal" };
        var publication = new Publication
        {
            Id = Guid.NewGuid(),
            Title = "Relation Publication",
            Authors = "Relation Test",
            PublicationTypeId = type.Id,
            CreatedAt = DateTime.Now,
        };

        db.Members.Add(member);
        db.PublicationTypes.Add(type);
        db.Publications.Add(publication);
        db.PublicationAuthorRelations.Add(
            new PublicationAuthorRelation
            {
                PublicationId = publication.Id,
                MemberId = member.Id,
                AuthorOrder = 1,
            }
        );
        await db.SaveChangesAsync();
        return (member.Id, publication.Id);
    }
}
