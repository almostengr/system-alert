using Almostengr.Common.Common.DomainServices.Interfaces;
using Almostengr.SystemAlert.Services.Domain;
using Almostengr.SystemAlert.Services.Interfaces;
using Almostengr.SystemAlert.Services.Resources;
using Microsoft.Extensions.DependencyInjection;

namespace Almostengr.SystemAlert.Services.Shared;

public static class AlertExtensions
{
    public static void AddAlertServies(this IServiceCollection services)
    {
        services.AddMemoryCache();
        services.AddTransient<IAddService<AlertResource>, AddAlertService>();
        services.AddTransient<IMapper<AlertMessage, AlertResource>, AlertMapper>();
        services.AddTransient<IQueryAlertService, QueryAlertService>();
        services.AddTransient<IUpdateService<AlertResource>, UpdateAlertService>();
    }
}
