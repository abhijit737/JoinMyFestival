using CulturalFestivals.Application.Common.Interfaces;
using CulturalFestivals.Domain.Interfaces;
using CulturalFestivals.Infrastructure.Persistence;
using CulturalFestivals.Infrastructure.Persistence.Repositories;
using CulturalFestivals.Infrastructure.Services;
using CulturalFestivals.Infrastructure.Services.Auth;
using CulturalFestivals.Infrastructure.Services.Email;
using CulturalFestivals.Infrastructure.Services.Payments;
using CulturalFestivals.Infrastructure.Services.QrCode;
using CulturalFestivals.Infrastructure.Services.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CulturalFestivals.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(connectionString, sql =>
            {
                sql.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName);
                sql.EnableRetryOnFailure(maxRetryCount: 3, maxRetryDelay: TimeSpan.FromSeconds(5), errorNumbersToAdd: null);
            }));

        var jwtSection = configuration.GetSection(JwtSettings.SectionName);
        services.Configure<JwtSettings>(opts =>
        {
            opts.Issuer = jwtSection["Issuer"] ?? string.Empty;
            opts.Audience = jwtSection["Audience"] ?? string.Empty;
            opts.SecretKey = jwtSection["SecretKey"] ?? string.Empty;
            opts.AccessTokenExpiryMinutes = int.TryParse(jwtSection["AccessTokenExpiryMinutes"], out var accMin) ? accMin : 15;
            opts.RefreshTokenExpiryDays = int.TryParse(jwtSection["RefreshTokenExpiryDays"], out var refDays) ? refDays : 7;
        });

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IUserAuthRepository, UserAuthRepository>();
        services.AddScoped<IHostRepository, HostRepository>();
        services.AddScoped<IVisitorRepository, VisitorRepository>();
        services.AddScoped<IFestivalRepository, FestivalRepository>();
        services.AddScoped<IDiscoveryRepository, DiscoveryRepository>();
        services.AddScoped<IBookingRepository, BookingRepository>();
        services.AddScoped<IPaymentRepository, PaymentRepository>();
        services.AddScoped<IAdminRepository, AdminRepository>();
        services.AddScoped<IStorageService, BlobStorageService>();
        services.AddScoped<IEmailService, SmtpEmailService>();
        services.AddSingleton<HttpClient>();
        services.AddScoped<IPaymentGateway, StripePaymentGateway>();
        services.AddScoped<IPaymentGateway, RazorpayPaymentGateway>();
        services.AddScoped<IPaymentGatewayFactory, PaymentGatewayFactory>();
        services.AddSingleton<IQrCodeService, QrCodeService>();
        services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();
        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddSingleton<ITokenService, JwtTokenService>();

        return services;
    }
}
