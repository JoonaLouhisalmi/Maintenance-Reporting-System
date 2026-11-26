using System.Security.Claims;
using System.Threading.RateLimiting;
using Backend.Data;
using Backend.Middleware;
using Backend.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

var builder =
    WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(
    options =>
    {
        options.Limits
            .MaxRequestBodySize =
                200L *
                1024 *
                1024;
    }
);

builder.Services
    .Configure<FormOptions>(
        options =>
        {
            options
                .MultipartBodyLengthLimit =
                    200L *
                    1024 *
                    1024;
        }
    );

builder.Services
    .AddControllers();

if (
    builder.Environment
        .IsDevelopment())
{
    builder.Services
        .AddCors(
            options =>
            {
                options.AddPolicy(
                    "Frontend",
                    policy =>
                    {
                        policy
                            .WithOrigins(
                                "http://localhost:4200"
                            )
                            .AllowAnyHeader()
                            .AllowAnyMethod()
                            .AllowCredentials();
                    }
                );
            }
        );
}

builder.Services
    .AddRateLimiter(
        options =>
        {
            options.RejectionStatusCode =
                StatusCodes
                    .Status429TooManyRequests;

            options.OnRejected =
                async (
                    context,
                    cancellationToken
                ) =>
                {
                    context.HttpContext
                        .Response
                        .ContentType =
                        "application/problem+json";

                    await context
                        .HttpContext
                        .Response
                        .WriteAsJsonAsync(
                            new
                            {
                                status =
                                    429,

                                title =
                                    "Liikaa pyyntöjä",

                                detail =
                                    "Pyyntöjä tehtiin liian monta. Yritä hetken kuluttua uudelleen."
                            },
                            cancellationToken
                        );
                };

            options.AddPolicy(
                "IssueCreation",
                httpContext =>
                    RateLimitPartition
                        .GetFixedWindowLimiter(
                            partitionKey:
                                httpContext
                                    .Connection
                                    .RemoteIpAddress?
                                    .ToString()
                                ?? "unknown",

                            factory:
                                _ =>
                                    new FixedWindowRateLimiterOptions
                                    {
                                        PermitLimit =
                                            10,

                                        Window =
                                            TimeSpan
                                                .FromMinutes(
                                                    1
                                                ),

                                        QueueLimit =
                                            0,

                                        AutoReplenishment =
                                            true
                                    }
                        )
            );

            options.AddPolicy(
                "Login",
                httpContext =>
                    RateLimitPartition
                        .GetFixedWindowLimiter(
                            partitionKey:
                                httpContext
                                    .Connection
                                    .RemoteIpAddress?
                                    .ToString()
                                ?? "unknown",

                            factory:
                                _ =>
                                    new FixedWindowRateLimiterOptions
                                    {
                                        PermitLimit =
                                            10,

                                        Window =
                                            TimeSpan
                                                .FromMinutes(
                                                    1
                                                ),

                                        QueueLimit =
                                            0,

                                        AutoReplenishment =
                                            true
                                    }
                        )
            );
        }
    );

builder.Services
    .AddOpenApi();

var connectionString =
    builder.Configuration
        .GetConnectionString(
            "DefaultConnection"
        )
    ?? throw new
        InvalidOperationException(
            "Database connection string 'DefaultConnection' is not configured."
        );

builder.Services
    .AddDbContext<AppDbContext>(
        options =>
            options.UseMySQL(
                connectionString
            )
    );

builder.Services
    .AddScoped<IssueService>();

builder.Services
    .AddScoped<
        AttachmentService
    >();

builder.Services
    .AddScoped<AuthService>();

builder.Services
    .AddScoped<
        UserAdminService
    >();

builder.Services
    .AddAuthentication(
        CookieAuthenticationDefaults
            .AuthenticationScheme
    )
    .AddCookie(
        options =>
        {
            options.Cookie.Name =
                "huolto_auth";

            options.Cookie.HttpOnly =
                true;

            options.Cookie.IsEssential =
                true;

            options.Cookie.SameSite =
                SameSiteMode.Lax;

            options.Cookie
                .SecurePolicy =
                builder.Environment
                    .IsDevelopment()
                    ? CookieSecurePolicy
                        .SameAsRequest
                    : CookieSecurePolicy
                        .Always;

            options.ExpireTimeSpan =
                TimeSpan.FromHours(
                    12
                );

            options.SlidingExpiration =
                true;

            options.Events
                .OnRedirectToLogin =
                context =>
                {
                    context.Response
                        .StatusCode =
                        StatusCodes
                            .Status401Unauthorized;

                    return Task
                        .CompletedTask;
                };

            options.Events
                .OnRedirectToAccessDenied =
                context =>
                {
                    context.Response
                        .StatusCode =
                        StatusCodes
                            .Status403Forbidden;

                    return Task
                        .CompletedTask;
                };

            options.Events
                .OnValidatePrincipal =
                async context =>
                {
                    var idText =
                        context
                            .Principal?
                            .FindFirstValue(
                                ClaimTypes
                                    .NameIdentifier
                            );

                    if (
                        !long.TryParse(
                            idText,
                            out var userId))
                    {
                        context
                            .RejectPrincipal();

                        await context
                            .HttpContext
                            .SignOutAsync();

                        return;
                    }

                    var dbContext =
                        context
                            .HttpContext
                            .RequestServices
                            .GetRequiredService<
                                AppDbContext
                            >();

                    var user =
                        await dbContext
                            .Users
                            .AsNoTracking()
                            .FirstOrDefaultAsync(
                                user =>
                                    user.Id ==
                                    userId
                            );

                    if (
                        user == null ||
                        !user.Active)
                    {
                        context
                            .RejectPrincipal();

                        await context
                            .HttpContext
                            .SignOutAsync();

                        return;
                    }

                    var claims =
                        new List<Claim>
                        {
                            new(
                                ClaimTypes
                                    .NameIdentifier,
                                user.Id
                                    .ToString()
                            ),

                            new(
                                ClaimTypes.Name,
                                user.Name
                            ),

                            new(
                                "username",
                                user.Username
                            ),

                            new(
                                ClaimTypes.Role,
                                user.Role
                            )
                        };

                    var identity =
                        new ClaimsIdentity(
                            claims,
                            CookieAuthenticationDefaults
                                .AuthenticationScheme
                        );

                    context
                        .ReplacePrincipal(
                            new ClaimsPrincipal(
                                identity
                            )
                        );

                    context.ShouldRenew =
                        true;
                };
        }
    );

builder.Services
    .Configure<ForwardedHeadersOptions>(
        options =>
        {
            options.ForwardedHeaders =
                ForwardedHeaders.XForwardedFor |
                ForwardedHeaders.XForwardedProto;

            if (
                !builder.Environment
                    .IsDevelopment())
            {
                options.KnownIPNetworks
                    .Clear();

                options.KnownProxies
                    .Clear();
            }
        }
    );

builder.Services
    .AddAuthorization();

var app =
    builder.Build();

if (
    app.Environment
        .IsDevelopment())
{
    app.MapOpenApi();
}

app.UseMiddleware<
    ExceptionHandlingMiddleware
>();

app.UseForwardedHeaders();

app.UseRouting();

if (
    app.Environment
        .IsDevelopment())
{
    app.UseCors(
        "Frontend"
    );
}

app.UseRateLimiter();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();