using StockFlow.Application.Interfaces;
using StockFlow.Infrastructure.Data;
using StockFlow.Infrastructure.Repository;
using StockFlow.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace StockFlow.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"));
            options.ConfigureWarnings(w =>
                w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
        });

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ISecuenciaDocumentoService, SecuenciaDocumentoService>();
        services.AddScoped<IProductoRepository, ProductoRepository>();
        services.AddScoped<ITerceroRepository, TerceroRepository>();
        services.AddScoped<ICompraRepository, CompraRepository>();
        services.AddScoped<IVentaRepository, VentaRepository>();
        services.AddScoped<IKardexRepository, KardexRepository>();
        services.AddScoped<IDashboardQueryService, DashboardQueryService>();
        services.AddScoped<IDateRangeService, DateRangeService>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();

        return services;
    }
}
