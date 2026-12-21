using Almostengr.Common.Common.DomainServices.Interfaces;
using Almostengr.SystemAlert.Services.Domain;
using Almostengr.SystemAlert.Services.Resources;

namespace Almostengr.SystemAlert.Services.Interfaces;

public interface IQueryAlertService : IQueryService<AlertMessage, AlertResource>
{

    Task<List<AlertResource>> GetActiveAsync();
}