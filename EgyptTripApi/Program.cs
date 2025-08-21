using System.Text;
using DataAccess.Context;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Models.Configurations;
using Models.Entities;
using Utility.Services;
using Utility.Profiles;
using Api.Seeders;
using Utility.Services.IService;
using DataAccess.Repository.IRepository;
using DataAccess.Repository;
using Utility.Middlewares;
using Microsoft.OpenApi.Models;
using Utility.Helpers;
using Stripe;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o =>
{
    o.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http, // <-- important: should be Http, not ApiKey
        Scheme = "bearer",               // <-- lowercase 'bearer'
        BearerFormat = "JWT",            // <-- optional but recommended
        In = ParameterLocation.Header,
        Description = "Enter 'Bearer' [space] and then your valid token."
    });

    o.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = JwtBearerDefaults.AuthenticationScheme
                }
            },
            Array.Empty<string>()
        }
    });
});

// Register JWT configuration from appsetting to our class
builder.Services.Configure<JWT>(builder.Configuration.GetSection("JWT"));

// Register the DbContext with SQL Server
builder.Services.AddDbContext<EgyptTripDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register Identity services
builder.Services.AddIdentity<ApplicationUser, ApplicationRole>()
    .AddEntityFrameworkStores<EgyptTripDbContext>()
    .AddDefaultTokenProviders();//for resset password and email confirmation

builder.Services.Configure<DataProtectionTokenProviderOptions>(o=>o.TokenLifespan=TimeSpan.FromHours(2));

builder.Services.AddHttpContextAccessor();

var emailConfi=builder.Configuration.GetSection("EmailConfiguration").Get<EmailConfiguration>();



StripeConfiguration.ApiKey = builder.Configuration["StripeSetting:SecretKey"];
// Register the Services
#region Regitered Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IHotelService, HotelService>();
builder.Services.AddScoped<ITourGuideService, TourGuideService>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<ITourPackageService, TourPackageService>();
builder.Services.AddScoped<IDestinationService, DestinationService>();
builder.Services.AddScoped<IRoomService, RoomService>();
builder.Services.AddScoped<IReviewService, Utility.Services.ReviewService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();

builder.Services.AddSingleton(emailConfi);
builder.Services.AddScoped<IEmailSender, EmailSender>();


//cloudinary settings
builder.Services.Configure<CloudinarySettings>(builder.Configuration.GetSection("CloudinarySettings"));
builder.Services.AddScoped<IPhotoService, PhotoService>();

//Register PaymentService
builder.Services.AddScoped<IPaymentService, PaymentService>();
#endregion
#region Regitered Repositories
// Register Repositories
builder.Services.AddScoped<IBookingRepository, BookingRepository>();
builder.Services.AddScoped<ITourPackageRepository, TourPackageRepository>();
builder.Services.AddScoped<IDestinationRepository, DestinationRepository>();
builder.Services.AddScoped<IRoomRepository, RoomRepository>();
builder.Services.AddScoped<IReviewRepository, ReviewRepository>();
#endregion
// Register DatabaseSeeder
builder.Services.AddScoped<DatabaseSeeder>();


// Configure Authentication using JWT authentication Defaults like bearer token
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(o =>{
    o.RequireHttpsMetadata = false;
    o.SaveToken = false;
    o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidIssuer = builder.Configuration["JWT:Issuer"],
        ValidAudience = builder.Configuration["JWT:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:Key"]))
    };
    o.Events = new JwtBearerEvents
    {
        OnChallenge = async context =>
        {
            // Prevent default 401 response
            context.HandleResponse();
            // Throw exception for error handling middleware
            throw new UnauthorizedAccessException("User not authenticated");
        }
    };
}).AddGoogle(options =>
{
    options.ClientId = builder.Configuration["Authentication:Google:ClientId"];
    options.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];
    options.CallbackPath = "/signin-google";
}); ;

builder.Services.AddCors(options =>
{
    options.AddPolicy("Any",
        policy =>
        {
            policy.AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();

        });

});


// Register AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));

// Add logging
builder.Services.AddLogging();

var app = builder.Build();

// Configure the HTTP request pipeline.

    app.UseSwagger();
    app.UseSwaggerUI();

app.UseCors("Any");

app.UseHttpsRedirection();

// Custom Middleware for Error Handling
app.UseErrorHandling();
// Custom Middleware for Rate Limiting
app.UseRateLimiting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Seed database
//using (var scope = app.Services.CreateScope())
//{
//    var seeder = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();
//    await seeder.SeedAsync();
//}

app.Run();
