using Aims.Application.DTO.Media;


namespace Aims.Application.Services.Media
{
    public interface IMediaService
    {
        Task<MediaSearchResponse> SearchMedia(MediaSearchRequest request);
        Task<MediaDto?> GetMediaById(Guid id);
        Task<List<MediaDto>> GetMediaByIds(IEnumerable<Guid> ids);
    }
}
