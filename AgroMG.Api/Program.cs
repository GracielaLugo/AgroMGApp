
using AgroMG.Api.Authorization;
using AgroMG.Domain.Enums;
using AgroMG.Infrastructure;
using AgroMG.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

var portValue = Environment.GetEnvironmentVariable("PORT");
var portConfigured = !string.IsNullOrWhiteSpace(portValue);
if (portConfigured)
{
    if (!int.TryParse(portValue, out var port) || port is < 1 or > 65535)
    {
        throw new InvalidOperationException("La variable PORT debe contener un puerto TCP válido.");
    }

    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");
}

var supabaseUrl = builder.Configuration["Supabase:Url"]
    ?? throw new InvalidOperationException("Configura Supabase:Url en el backend.");

var connectionString = builder.Configuration.GetConnectionString("AgroMG")
    ?? throw new InvalidOperationException("Configura ConnectionStrings:AgroMG en el backend.");

var authority = $"{supabaseUrl.TrimEnd('/')}/auth/v1";

builder.Services.AddAgroPersistence(connectionString);
builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = authority;
        options.RequireHttpsMetadata = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = authority,
            ValidateAudience = true,
            ValidAudience = "authenticated",
            NameClaimType = "sub"
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("active-user", policy => policy
        .RequireAuthenticatedUser()
        .AddRequirements(new UserRoleRequirement(
            Enum.GetValues<UserRole>().ToHashSet())));

    options.AddPolicy("data-editor", policy => policy
        .RequireAuthenticatedUser()
        .AddRequirements(new UserRoleRequirement(
            new HashSet<UserRole>
            {
                UserRole.Administrador,
                UserRole.Capturista
            })));
});

builder.Services.AddScoped<IAuthorizationHandler, UserRoleAuthorizationHandler>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
else if (!portConfigured)
{
    app.UseHttpsRedirection();
}

// Comprobar que la API está funcionando
app.MapGet("/", () => Results.Ok(new
{
    status = "online",
    message = "API AgroMG funcionando correctamente"
}));

// Comprobar la conexión con la base de datos
app.MapGet("/health/database", async (
    AgroDbContext dbContext,
    CancellationToken cancellationToken) =>
{
    var canConnect = await dbContext.Database.CanConnectAsync(cancellationToken);

    var status = canConnect
        ? StatusCodes.Status200OK
        : StatusCodes.Status503ServiceUnavailable;

    var message = canConnect ? "connected" : "unavailable";

    return Results.Json(new { status = message }, statusCode: status);
});

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
