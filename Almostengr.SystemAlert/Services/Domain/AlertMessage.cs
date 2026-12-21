using System.ComponentModel.DataAnnotations;
using Almostengr.Common.Common.Domain;
using Almostengr.Common.Common.DomainServices.Results;

namespace Almostengr.SystemAlert.Services.Domain;

public class AlertMessage : Entity
{
    private AlertMessage()
    {
    }

    private AlertMessage(Guid publicId, string createdBy) : base(publicId, createdBy)
    {
    }

    [Required]
    public string Text { get; set; }

    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }

    public static Result<AlertMessage> Create(
        Guid publicId, DateOnly startDate, DateOnly endDate, string text, string createdBy)
    {

        AlertMessage alert = new(publicId, createdBy);
        return alert.Update(startDate, endDate, text, createdBy);
    }

    public Result<AlertMessage> Update(DateOnly startDate, DateOnly endDate, string text, string modifiedBy)
    {
        Result<AlertMessage> result = Result<AlertMessage>.Create();

        if (string.IsNullOrWhiteSpace(text))
        {
            result.AddError("Text is required.");
        }

        if (startDate > endDate)
        {
            result.AddError("Start date cannot be after end date.");
        }

        if (result.Succeeded)
        {
            Text = text;
            StartDate = startDate;
            EndDate = endDate;
            SetModified(modifiedBy);
            result.SetValue(this);
        }

        return result;
    }
}