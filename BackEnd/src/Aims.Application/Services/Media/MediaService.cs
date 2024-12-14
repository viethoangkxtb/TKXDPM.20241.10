using Aims.Application.Data;
using Aims.Application.DTO.Media;
using Aims.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;


namespace Aims.Application.Services.Media
{
    public class MediaService : IMediaService
    {
        private readonly IApplicationDbContext _context;
        private readonly ILogger<MediaService> _logger;

        public MediaService(IApplicationDbContext context, ILogger<MediaService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<MediaSearchResponse> SearchMedia(MediaSearchRequest request)
        {
            try
            {
                var query = _context.Medias.AsQueryable();

                // Apply filters
                if (!string.IsNullOrWhiteSpace(request.SearchTerm))
                {
                    var searchTerm = request.SearchTerm.ToLower();
                    query = query.Where(m =>
                        m.Name.ToLower().Contains(searchTerm) ||
                        m.Author.ToLower().Contains(searchTerm) ||
                        m.PublisherName.ToLower().Contains(searchTerm));
                }

                if (!string.IsNullOrWhiteSpace(request.MediaType))
                {
                    query = request.MediaType.ToLower() switch
                    {
                        "book" => query.OfType<Book>(),
                        "cd" => query.OfType<CD>(),
                        "dvd" => query.OfType<DVD>(),
                        _ => query
                    };
                }

                if (!string.IsNullOrWhiteSpace(request.Author))
                {
                    query = query.Where(m => m.Author.ToLower().Contains(request.Author.ToLower()));
                }

                if (!string.IsNullOrWhiteSpace(request.Publisher))
                {
                    query = query.Where(m => m.PublisherName.ToLower().Contains(request.Publisher.ToLower()));
                }

                // Get total count
                var totalItems = await query.CountAsync();
                var totalPages = (int)Math.Ceiling(totalItems / (double)request.PageSize);

                // Apply pagination
                var items = await query
                    .Skip((request.Page - 1) * request.PageSize)
                    .Take(request.PageSize)
                    .Select(m => new MediaDto(
                        m.Id,
                        m.Name,
                        m.Author,
                        m.PublisherName,
                        m.ImageUrl,
                        m.InventoryQuantity,
                        m.Price, // TODO: Add price to Media entity
                        m.GetType().Name
                    ))
                    .ToListAsync();

                return new MediaSearchResponse(items, totalItems, request.Page, totalPages);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching media with request: {@Request}", request);
                throw;
            }
        }

        public async Task<MediaDto?> GetMediaById(Guid id)
        {
            var media = await _context.Medias.FindAsync(id);
            if (media == null) return null;

            return new MediaDto(
                media.Id,
                media.Name,
                media.Author,
                media.PublisherName,
                media.ImageUrl,
                media.InventoryQuantity,
                media.Price, // TODO: Add price to Media entity
                media.GetType().Name
            );
        }

        public async Task<List<MediaDto>> GetMediaByIds(IEnumerable<Guid> ids)
        {
            return await _context.Medias
                .Where(m => ids.Contains(m.Id))
                .Select(m => new MediaDto(
                    m.Id,
                    m.Name,
                    m.Author,
                    m.PublisherName,
                    m.ImageUrl,
                    m.InventoryQuantity,
                    m.Price, // TODO: Add price to Media entity
                    m.GetType().Name
                ))
                .ToListAsync();
        }
    }
}
