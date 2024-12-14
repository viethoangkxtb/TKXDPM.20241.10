using Aims.Application.DTO.Media;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Aims.Application.Services.Media
{
    public class CachedMediaService : IMediaService
    {
        private readonly IMediaService _mediaService;
        private readonly IDistributedCache _cache;
        private readonly ILogger<CachedMediaService> _logger;
        private readonly DistributedCacheEntryOptions _options;

        public CachedMediaService(
            IMediaService mediaService,
            IDistributedCache cache,
            ILogger<CachedMediaService> logger)
        {
            _mediaService = mediaService;
            _cache = cache;
            _logger = logger;
            _options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10) // Cache 10 phút
            };
        }

        public async Task<MediaDto?> GetMediaById(Guid id)
        {
            var cachedMedia = await _cache.GetStringAsync(id.ToString());
            if (!string.IsNullOrEmpty(cachedMedia))
            {
                _logger.LogInformation("Media with id {MediaId} found in cache", id);
                return JsonSerializer.Deserialize<MediaDto>(cachedMedia);
            }

            _logger.LogInformation("{MediaId} not found in cache", id);
            var media = await _mediaService.GetMediaById(id);
            if (media != null)
            {
                await _cache.SetStringAsync(
                    id.ToString(),
                    JsonSerializer.Serialize(media),
                    _options
                );
            }

            return media;
        }

        public async Task<List<MediaDto>> GetMediaByIds(IEnumerable<Guid> ids)
        {
            var result = new List<MediaDto>();
            var missingIds = new List<Guid>();

            foreach (var id in ids)
            {
                var cachedMedia = await _cache.GetStringAsync(id.ToString());
                if (!string.IsNullOrEmpty(cachedMedia))
                {
                    result.Add(JsonSerializer.Deserialize<MediaDto>(cachedMedia)!);
                }
                else
                {
                    missingIds.Add(id);
                }
            }

            if (missingIds.Any())
            {
                var medias = await _mediaService.GetMediaByIds(missingIds);
                foreach (var media in medias)
                {
                    await _cache.SetStringAsync(
                        media.Id.ToString(),
                        JsonSerializer.Serialize(media),
                        _options
                    );
                    result.Add(media);
                }
            }

            return result;
        }

        public async Task<MediaSearchResponse> SearchMedia(MediaSearchRequest request)
        {
            var cacheKey = $"search_{request.SearchTerm}_{request.MediaType}_{request.Author}_{request.Publisher}_{request.Page}_{request.PageSize}";
            var cachedResult = await _cache.GetStringAsync(cacheKey);

            if (!string.IsNullOrEmpty(cachedResult))
            {
                _logger.LogInformation("Search result found in cache for key {CacheKey}", cacheKey);
                return JsonSerializer.Deserialize<MediaSearchResponse>(cachedResult)!;
            }

            _logger.LogInformation("Search result not found in cache for key {CacheKey}", cacheKey);
            var searchResult = await _mediaService.SearchMedia(request);

            await _cache.SetStringAsync(
                cacheKey,
                JsonSerializer.Serialize(searchResult),
                _options
            );

            return searchResult;
        }
    }
}
