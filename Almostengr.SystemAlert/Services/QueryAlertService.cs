using Almostengr.Common.Common.DomainServices;
using Almostengr.Common.Common.DomainServices.Interfaces;
using Almostengr.SystemAlert.Services.Domain;
using Almostengr.SystemAlert.Services.Interfaces;
using Almostengr.SystemAlert.Services.Resources;
using Almostengr.SystemAlert.Services.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace Almostengr.SystemAlert.Services;

public sealed class QueryAlertService : QueryService<AlertMessage, AlertResource>, IQueryAlertService
{
    private readonly IMemoryCache _memoryCache;

    public QueryAlertService(
        DbContext dbContext,
        IMapper<AlertMessage, AlertResource> mapper,
        IMemoryCache memoryCache
        ) : base(dbContext, mapper)
    {
        _memoryCache = memoryCache;
    }

    public async Task<List<AlertResource>> GetActiveAsync()
    {
        DateOnly currentDate = DateOnly.FromDateTime(DateTime.Now);

        var cache = _memoryCache.Get<List<AlertResource>>(AlertConstants.CacheName);
        if (cache != null)
        {
            return cache;
        }

        var entities = await _dbSet
            .Where(a => a.EndDate >= currentDate
                && a.StartDate <= currentDate)
            .ToListAsync();

        var resources = entities.Select(_mapper.ToResource).ToList();

        _memoryCache.Set(
            AlertConstants.CacheName,
            resources,
            TimeSpan.FromMinutes(10));

        return resources;
    }
}
