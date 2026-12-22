using System.Text;

using API.Middleware;

using BusinessObject.Services.AccountServices;
using BusinessObject.Services.TokenServices;
using BusinessObject.Helpers;
using BusinessObject.Services.CommentReactionServices;
using BusinessObject.Services.CommentServices;
using BusinessObject.Services.MemberServices;
using BusinessObject.Services.NewsCategoryServices;
using BusinessObject.Services.NewsServices;
using BusinessObject.Services.ProductServices;
using BusinessObject.Services.PublicationServices;
using BusinessObject.Services.PublicationTypeServices;
using BusinessObject.Services.ReactionServices;
using BusinessObject.Services.ReplyServices;
using BusinessObject.Services.SearchServices;
using BusinessObject.Utilities.StorageService;

using DataAccess.Models;
using DataAccess.Repositories.AccountRepository;
using DataAccess.Repositories.CommentReactionRepository;
using DataAccess.Repositories.CommentRepository;
using DataAccess.Repositories.MemberRepository;
using DataAccess.Repositories.NewsCategoryRepository;
using DataAccess.Repositories.NewsRepository;
using DataAccess.Repositories.ProductRepository;
using DataAccess.Repositories.PublicationRepository;
using DataAccess.Repositories.PublicationTypeRepository;
using DataAccess.Repositories.ReactionRepository;
using DataAccess.Repositories.ReplyRepository;
using DataAccess.Repositories.RefreshTokenRepository;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.HttpOverrides;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
// Configure Swagger/OpenAPI
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "Lab.API",
        Description = "Laboratory Management API"
    });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "JWT Authorization header using the Bearer scheme. " +
                            "\n\nEnter your token in the text input below. " +
                              "\n\nExample: '12345abcde'",
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        BearerFormat = "JWT",
        Scheme = "bearer"
    });

    c.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = new List<string>()
    });
});

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(builder =>
    {
        builder.WithOrigins("http://localhost:3000", "http://localhost:8081", "https://visionlab-client.vercel.app", "https://visionlab.ai.vn", "https://visionlab-client.lhuyhoang18903.workers.dev")
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials()
                .WithExposedHeaders("Content-Disposition");
    });
});

builder.Services.AddDbContext<VisionlabContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    options.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 0)), options =>
    {
        options.EnableRetryOnFailure(
            maxRetryCount: 3,
            maxRetryDelay: TimeSpan.FromSeconds(30),
            errorNumbersToAdd: null);
        options.CommandTimeout(120); // Tăng timeout lên 120 giây
    });
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
            ValidAudience = builder.Configuration["JwtSettings:Audience"],
            ClockSkew = TimeSpan.Zero,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:SecretKey"] ?? throw new InvalidOperationException("JWT Secret Key is not configured.")))
        };
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                var db = context.HttpContext.RequestServices.GetRequiredService<VisionlabContext>();
                var id = context.Principal?.FindFirst("userid")?.Value;
                var version = context.Principal?.FindFirst("ver")?.Value;
                if (!Guid.TryParse(id, out var accountId) || !int.TryParse(version, out var tokenVersion))
                {
                    context.Fail("Unauthorized");
                    return;
                }
                var current = await db.Accounts
                    .Where(a => a.Id == accountId)
                    .Select(a => (int?)a.TokenVersion)
                    .FirstOrDefaultAsync();
                if (current == null || current != tokenVersion) context.Fail("Unauthorized");
            }
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Admin", policy => policy.RequireClaim("role", "Admin"));
});

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    // Caddy is the only public entry point; trust private Docker addresses, not the internet.
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
    foreach (var network in new[]
    {
        new System.Net.IPNetwork(System.Net.IPAddress.Loopback, 8),
        new System.Net.IPNetwork(System.Net.IPAddress.Parse("10.0.0.0"), 8),
        new System.Net.IPNetwork(System.Net.IPAddress.Parse("172.16.0.0"), 12),
        new System.Net.IPNetwork(System.Net.IPAddress.Parse("192.168.0.0"), 16),
    })
    {
        options.KnownIPNetworks.Add(network);
    }
});

builder.Services.AddRateLimiter(options =>
{    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("login", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(15),
                QueueLimit = 0
            }));
});
var storageSettings = builder.Configuration.GetSection("StorageSettings").Get<StorageSettings>();
if (storageSettings == null)
{
    throw new InvalidOperationException("StorageSettings is not configured in appsettings.json");
}
builder.Services.AddSingleton(storageSettings);
builder.Services.AddSingleton<IStorageService, R2StorageService>();

// Add Services
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
builder.Services.AddScoped<IAccountServices, AccountServices>();
builder.Services.AddScoped<INewsServices, NewsServices>();
builder.Services.AddScoped<IPublicationServices, PublicationServices>();
builder.Services.AddScoped<IPublicationTypeServices, PublicationTypeServices>();
builder.Services.AddScoped<IMemberServices, MemberServices>();
builder.Services.AddScoped<INewsCategoryServices, NewsCategoryServices>();
builder.Services.AddScoped<ISearchServices, SearchServices>();
builder.Services.AddScoped<IProductServices, ProductServices>();
builder.Services.AddScoped<ICommentServices, CommentServices>();
builder.Services.AddScoped<IReplyServices, ReplyServices>();
builder.Services.AddScoped<IReactionServices, ReactionServices>();
builder.Services.AddScoped<ICommentReactionServices, CommentReactionServices>();
// Add Repositories  
builder.Services.AddTransient<IAccountRepository, AccountRepository>();
builder.Services.AddTransient<INewsRepository, NewsRepository>();
builder.Services.AddTransient<IPublicationRepository, PublicationRepository>();
builder.Services.AddTransient<IPublicationTypeRepository, PublicationTypeRepository>();
builder.Services.AddTransient<IMemberRepository, MemberRepository>();
builder.Services.AddTransient<INewsCategoryRepository, NewsCategoryRepository>();
builder.Services.AddTransient<IProductRepository, ProductRepository>();
builder.Services.AddTransient<ICommentRepository, CommentRepository>();
builder.Services.AddTransient<IReplyRepository, ReplyRepository>();
builder.Services.AddTransient<IReactionRepository, ReactionRepository>();
builder.Services.AddTransient<ICommentReactionRepository, CommentReactionRepository>();
builder.Services.AddTransient<IRefreshTokenRepository, RefreshTokenRepository>();
// Configure logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

var app = builder.Build();

app.UseForwardedHeaders();
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(
        c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "Lab.API");
            c.RoutePrefix = string.Empty;
        }
    );
}

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

app.MapControllers();

app.Run();


public partial class Program { }
