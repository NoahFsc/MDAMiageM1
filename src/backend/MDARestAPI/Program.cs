using System.Text;
using System.Text.Json.Serialization;
using Resend;
using MDADataProviders.Data;
using MDADataProviders.Entities;
using MDADataProviders.RepositoryFactories;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.JDD;
using MDADomain.Services;
using MDARestAPI.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);



builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddSignalR();
builder.Services.AddOptions();

// Chargement des services Swagger
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "MDApi", Version = "v1" });

    // Inclusion des commentaires XML pour la documentation
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }

    // Gestion du Token JWT dans Swagger
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your token."
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddLogging(options =>
{
    options.ClearProviders();
    options.AddConsole();
});

String connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<MDADbContext>(options =>options.UseMySQL(connectionString));
builder.Services.AddScoped<IRepositoryFactory, RepositoryFactory>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IImageService, ImageService>();
builder.Services.AddScoped<IAuthorizationService, AuthorizationService>();
builder.Services.AddScoped<IDistanceCalculatorService, DistanceCalculatorService>();
builder.Services.AddScoped<IGeoCodingService, GeoCodingService>();
builder.Services.AddScoped<IFileService, FileService>();
builder.Services.AddHttpClient("Nominatim", client =>
{
    // L'API Nominatim exige un User-Agent identifiant l'application
    client.DefaultRequestHeaders.UserAgent.ParseAdd("MDABackend/1.0 (contact@mda.local)");
    client.Timeout = TimeSpan.FromSeconds(10);
});

builder.Services.AddHttpClient<ResendClient>();
builder.Services.Configure<ResendClientOptions>(options =>
{
    options.ApiToken = builder.Configuration["RESEND_API_KEY"]?.Trim() ?? string.Empty;

    if (string.IsNullOrWhiteSpace(options.ApiToken))
    {
        throw new InvalidOperationException("Resend API key non configurée. Définir RESEND_API_KEY.");
    }
});
builder.Services.AddTransient<IResend, ResendClient>();
builder.Services.AddTransient<IEmailService, ResendEmailService>();

builder.Services.AddScoped<IAvailabilityService, AvailabilityService>();
builder.Services.AddHostedService<BookingStatusCronService>();

builder.Services.AddIdentityCore<MDAUser>(options=>
    {
        options.Password.RequiredLength = 8;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireLowercase = false;
        options.Password.RequireDigit = false;
        options.User.RequireUniqueEmail = true;
        options.SignIn.RequireConfirmedAccount = false;
        options.SignIn.RequireConfirmedEmail = false;
        options.SignIn.RequireConfirmedPhoneNumber = false;
    })
    .AddEntityFrameworkStores<MDADbContext>()
    .AddApiEndpoints()
    .AddDefaultTokenProviders();

builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];
                var path = context.HttpContext.Request.Path;

                if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/chatHub"))
                {
                    context.Token = accessToken;
                }

                return Task.CompletedTask;
            }
        };
    });

// Ajouter le service CORS
var allowedOrigins = builder.Configuration
    .GetValue<string>("CORS_ALLOWED_ORIGINS")
    ?.Split(',')
    ?? new[] { "http://localhost:10002" };

builder.Services.AddCors(options =>
{
    options.AddPolicy("AppPolicy",
        policy =>
        {
            policy.WithOrigins(allowedOrigins)
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials();
        });
});

var app = builder.Build();

// S'assurer que le dossier wwwroot (public) existe
var wwwrootPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot");
if (!Directory.Exists(wwwrootPath))
{
    Directory.CreateDirectory(wwwrootPath);
    app.Logger.LogInformation("Dossier wwwroot créé : {Path}", wwwrootPath);
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseCors("AppPolicy");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<MDARestAPI.Hubs.ChatHub>("/chatHub");

ILogger logger = app.Services.GetRequiredService<ILogger<BdBuilder>>();
logger.LogInformation("Chargement des données de test");
using(var scope = app.Services.CreateScope())
{
    MDADbContext context = scope.ServiceProvider.GetRequiredService<MDADbContext>();
    IRepositoryFactory repositoryFactory = scope.ServiceProvider.GetRequiredService<IRepositoryFactory>();
    UserManager<MDAUser>? userManager=scope.ServiceProvider.GetService<UserManager<MDAUser>>();

    //BdBuilder seedBD = new TestBdBuilder(repositoryFactory);
    BdBuilder seedBD = new BasicBdBuilder(repositoryFactory);
    await seedBD.BuildMdaBdAsync();
}

app.Run();
