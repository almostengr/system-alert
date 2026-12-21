using Almostengr.Common.Common.DomainServices.Resources;

namespace Almostengr.SystemAlert.Services.Resources;

public sealed class AlertResource : Resource
{
    public string Text { get; set; }
    public DateOnly EndDate { get; set; }
    public DateOnly StartDate { get; set; }
}