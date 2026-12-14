using ProductCategoryMVC.Models;

namespace ProductCategoryMVC.Services
{
    public interface IAiService
    {
        Task<AiResponseDto> ChatAsync(string userMessage, IEnumerable<ChatMessageDto>? history = null, CancellationToken cancellationToken = default);
        Task<AiResponseDto> SuggestProductDescriptionAsync(ProductDescriptionRequestDto request, CancellationToken cancellationToken = default);
    }
}
