using Almostengr.Common.Common.DomainServices.Interfaces;
using Almostengr.SystemAlert.Services.Domain;
using Almostengr.SystemAlert.Services.Resources;

namespace Almostengr.SystemAlert.Services;

internal sealed class AlertMapper : IMapper<AlertMessage, AlertResource>
{
    public AlertResource ToResource(AlertMessage entity)
    {
        if (entity == null)
        {
            return null;
        }

        return new AlertResource
        {
            PublicId = entity.PublicId,
            CreatedBy = entity.CreatedBy,
            CreatedDate = entity.CreatedDate,
            ModifiedDate = entity.ModifiedDate,
            ModifiedBy = entity.ModifiedBy,
            StartDate = entity.StartDate,
            EndDate = entity.EndDate,
            Text = entity.Text,
        };
    }
}