using Almostengr.Common.Common.DomainServices.Interfaces;
using Almostengr.Common.Common.DomainServices.Results;
using Almostengr.SystemAlert.Services.Domain;
using Almostengr.SystemAlert.Services.Resources;
using Almostengr.SystemAlert.Services.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace Almostengr.SystemAlert.Services;

public sealed class AddAlertService : IAddService<AlertResource>
{
    private readonly DbContext _dbContext;
    private readonly ILogger<AddAlertService> _logger;
    private readonly IMapper<AlertMessage, AlertResource> _mapper;
    private readonly IMemoryCache _memoryCache;

    public AddAlertService(
        DbContext dbContext,
        ILogger<AddAlertService> logger,
        IMapper<AlertMessage, AlertResource> mapper,
        IMemoryCache memoryCache
    )
    {
        _dbContext = dbContext;
        _logger = logger;
        _mapper = mapper;
        _memoryCache = memoryCache;
    }

    public async Task<Result<AlertResource>> ExecuteAsync(AlertResource resource, bool commitTransaction = true)
    {
        try
        {
            ArgumentNullException.ThrowIfNull(resource, nameof(resource));

            var result = AlertMessage.Create(
                resource.PublicId, resource.StartDate, resource.EndDate, resource.Text, resource.ModifiedBy);
            if (result.Failed)
            {
                return Result<AlertResource>.Failure(result.Errors);
            }

            await _dbContext.AddAsync(result.Value);

            if (commitTransaction)
            {
                await _dbContext.SaveChangesAsync();
                _memoryCache.Remove(AlertConstants.CacheName);
            }

            resource = _mapper.ToResource(result.Value);
            return Result<AlertResource>.Success(resource);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            return Result<AlertResource>.Failure(ex.Message);
        }
    }
}
