using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Text;
using BusinessObject.Services.AccountServices;
using DataAccess.Models;
using DataAccess.Repository.AccountRepository;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using BusinessObject.Services.NewsServices;
using DataAccess.Repository.NewsRepository;
using BusinessObject.Utilities.StorageService;
using BusinessObject.Services.PublicationServices;
using DataAccess.Repository.PublicationRepository;
using BusinessObject.Services.PublicationTypeServices;
using DataAccess.Repository.PublicationTypeRepository;
using BusinessObject.Services.MemberServices;
using DataAccess.Repository.MemberRepository;
using BusinessObject.Services.NewsCategoryServices;
using DataAccess.Repository.NewsCategoryRepository;
using BusinessObject.Services.SearchServices;
using DataAccess.Repository.ProductRepository;
using BusinessObject.Services.ProductServices;
using BusinessObject.Services.CommentServices;
using BusinessObject.Services.ReplyServices;
using BusinessObject.Services.ReactionServices;
using DataAccess.Repository.CommentRepository;
using DataAccess.Repository.ReplyRepository;
using DataAccess.Repository.ReactionRepository;
using BusinessObject.Services.CommentReactionServices;
using DataAccess.Repository.CommentReactionRepository;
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

    c.AddSecurityRequirement(new OpenApiSecurityRequirement()
    {
            {
                new OpenApiSecurityScheme{
                    Reference = new OpenApiReference{
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                new string[]{}
            }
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
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString), options =>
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
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
            ValidAudience = builder.Configuration["JwtSettings:Issuer"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:SecretKey"] ?? throw new InvalidOperationException("JWT Secret Key is not configured.")))
        };
    });

// Configure Storage Service (R2)
var storageSettings = builder.Configuration.GetSection("StorageSettings").Get<StorageSettings>();
if (storageSettings == null)
{
    throw new InvalidOperationException("StorageSettings is not configured in appsettings.json");
}
builder.Services.AddSingleton(storageSettings);
builder.Services.AddSingleton<IStorageService, R2StorageService>();

// Add Services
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
// Configure logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseSwagger();
app.UseSwaggerUI(
    c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Lab.API");
        c.RoutePrefix = string.Empty;
    }
);

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

