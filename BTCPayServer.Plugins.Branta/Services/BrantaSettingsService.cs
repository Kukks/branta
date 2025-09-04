#nullable enable
using System;
using BTCPayServer.Plugins.Branta.Interfaces;
using BTCPayServer.Plugins.Branta.Models;
using BTCPayServer.Services.Stores;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;

namespace BTCPayServer.Plugins.Branta.Services;

public class BrantaSettingsService(StoreRepository storeRepository, IMemoryCache memoryCache) : IBrantaSettingsService
{
    private readonly string SettingsKey = "branta";

    private string CacheKey(string storeId) => $"branta:{storeId}";
    public async Task<BrantaSettings> GetAsync(string storeId)
    {
        return (await memoryCache.GetOrCreateAsync(CacheKey(storeId), async entry =>
        {
            entry.SlidingExpiration = TimeSpan.FromHours(1);
            return await storeRepository.GetSettingAsync<BrantaSettings>(storeId, SettingsKey) ?? new BrantaSettings();
        }))!;
        
    }

    public async Task SetAsync(string storeId, BrantaSettings? settings)
    {
        await storeRepository.UpdateSetting(storeId, SettingsKey, settings);
        memoryCache.Remove(CacheKey(storeId));
        
    }
}
