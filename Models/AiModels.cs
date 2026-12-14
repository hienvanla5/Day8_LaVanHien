namespace ProductCategoryMVC.Models
{
    public class AiGatewayOptions
    {
        public const string SectionName = "AiGateway";

        public string Endpoint { get; set; } = "https://api.x-apikey.com/v1/chat/completions";
        public string Model { get; set; } = "deepseek-v4.1-flash-1017";
        public string ApiKey { get; set; } = string.Empty;
        public int MaxTokens { get; set; } = 512;
        public double Temperature { get; set; } = 0.7;
    }

    public class ChatMessageDto
    {
        public string Role { get; set; } = "user";
        public string Content { get; set; } = string.Empty;
    }

    public class ChatRequestDto
    {
        public string Message { get; set; } = string.Empty;
        public List<ChatMessageDto>? History { get; set; }
    }

    public class ProductDescriptionRequestDto
    {
        public string ProductName { get; set; } = string.Empty;
        public decimal? ProductPrice { get; set; }
        public int? CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public string? Keywords { get; set; }
    }

    public class AiResponseDto
    {
        public bool Success { get; set; }
        public string? Content { get; set; }
        public string? Error { get; set; }
        public string? Model { get; set; }
    }
}
