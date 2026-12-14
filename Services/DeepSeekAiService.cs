using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using ProductCategoryMVC.Data;
using ProductCategoryMVC.Models;

namespace ProductCategoryMVC.Services
{
    public class DeepSeekAiService : IAiService
    {
        private readonly HttpClient _httpClient;
        private readonly AiGatewayOptions _options;
        private readonly ILogger<DeepSeekAiService> _logger;

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        public DeepSeekAiService(
            HttpClient httpClient,
            IOptions<AiGatewayOptions> options,
            ILogger<DeepSeekAiService> logger)
        {
            _httpClient = httpClient;
            _options = options.Value;
            _logger = logger;
        }

        public async Task<AiResponseDto> ChatAsync(
            string userMessage,
            IEnumerable<ChatMessageDto>? history = null,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(userMessage))
            {
                return new AiResponseDto
                {
                    Success = false,
                    Error = "Vui lòng nhập nội dung tin nhắn.",
                    Model = _options.Model
                };
            }

            var catalogContext = BuildCatalogContext();
            var systemPrompt =
                "Bạn là trợ lý AI thân thiện cho ứng dụng quản lý sản phẩm ProductCategoryMVC. " +
                "Trả lời ngắn gọn, súc tích, rõ ràng bằng tiếng Việt (hoặc ngôn ngữ người dùng sử dụng). " +
                "Bạn có thể tư vấn sản phẩm, so sánh giá và gợi ý mô tả sản phẩm dựa trên danh mục hiện có.\n\n" +
                $"Dữ liệu sản phẩm hiện tại:\n{catalogContext}";

            var messages = new List<object>
            {
                new { role = "system", content = systemPrompt }
            };

            if (history != null)
            {
                foreach (var item in history.TakeLast(10))
                {
                    if (string.IsNullOrWhiteSpace(item.Content))
                    {
                        continue;
                    }

                    var normalizedRole = item.Role?.Trim().ToLowerInvariant() == "assistant"
                        ? "assistant"
                        : "user";

                    messages.Add(new { role = normalizedRole, content = item.Content.Trim() });
                }
            }

            messages.Add(new { role = "user", content = userMessage.Trim() });

            return await SendCompletionAsync(messages, _options.MaxTokens, _options.Temperature, cancellationToken);
        }

        public async Task<AiResponseDto> SuggestProductDescriptionAsync(
            ProductDescriptionRequestDto request,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.ProductName))
            {
                return new AiResponseDto
                {
                    Success = false,
                    Error = "Vui lòng nhập tên sản phẩm trước khi gợi ý mô tả.",
                    Model = _options.Model
                };
            }

            var categoryName = request.CategoryName;
            if (string.IsNullOrWhiteSpace(categoryName) && request.CategoryId.HasValue)
            {
                categoryName = SeedData.Categories
                    .FirstOrDefault(c => c.CategoryId == request.CategoryId.Value)?
                    .CategoryName;
            }

            var userPromptBuilder = new StringBuilder();
            userPromptBuilder.AppendLine($"Hãy viết một mô tả sản phẩm ngắn gọn (2-4 câu), hấp dẫn, dễ hiểu cho sản phẩm sau:");
            userPromptBuilder.AppendLine($"- Tên sản phẩm: {request.ProductName.Trim()}");

            if (!string.IsNullOrWhiteSpace(categoryName))
            {
                userPromptBuilder.AppendLine($"- Danh mục: {categoryName.Trim()}");
            }

            if (request.ProductPrice.HasValue && request.ProductPrice.Value > 0)
            {
                userPromptBuilder.AppendLine($"- Giá bán: ${request.ProductPrice.Value:0.00}");
            }

            if (!string.IsNullOrWhiteSpace(request.Keywords))
            {
                userPromptBuilder.AppendLine($"- Điểm nổi bật / ghi chú: {request.Keywords.Trim()}");
            }

            userPromptBuilder.Append("Chỉ trả về đoạn văn mô tả sản phẩm, không thêm tiêu đề hay dấu ngoặc kép bao quanh.");

            var messages = new List<object>
            {
                new
                {
                    role = "system",
                    content = "Bạn là chuyên gia viết mô tả sản phẩm thương mại điện tử. Trả lời ngắn gọn, súc tích, tự nhiên và thu hút người mua."
                },
                new
                {
                    role = "user",
                    content = userPromptBuilder.ToString()
                }
            };

            return await SendCompletionAsync(messages, Math.Min(_options.MaxTokens, 300), _options.Temperature, cancellationToken);
        }

        private async Task<AiResponseDto> SendCompletionAsync(
            List<object> messages,
            int maxTokens,
            double temperature,
            CancellationToken cancellationToken)
        {
            var apiKey = Environment.GetEnvironmentVariable("GATEWAY_KEY");
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                apiKey = _options.ApiKey;
            }

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                return new AiResponseDto
                {
                    Success = false,
                    Error = "Chưa cấu hình API key (AiGateway:ApiKey hoặc biến môi trường GATEWAY_KEY).",
                    Model = _options.Model
                };
            }

            var payload = new
            {
                model = _options.Model,
                messages,
                max_tokens = maxTokens,
                temperature
            };

            try
            {
                using var httpRequest = new HttpRequestMessage(HttpMethod.Post, _options.Endpoint);
                httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
                httpRequest.Content = new StringContent(
                    JsonSerializer.Serialize(payload, JsonOptions),
                    Encoding.UTF8,
                    "application/json");

                using var response = await _httpClient.SendAsync(httpRequest, cancellationToken);
                var rawBody = await response.Content.ReadAsStringAsync(cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    var apiError = TryExtractErrorMessage(rawBody);
                    _logger.LogWarning(
                        "AI gateway returned {StatusCode}: {Error}",
                        (int)response.StatusCode,
                        apiError ?? rawBody);

                    return new AiResponseDto
                    {
                        Success = false,
                        Error = $"AI Gateway lỗi ({(int)response.StatusCode}): {apiError ?? "Không thể kết nối đến dịch vụ AI."}",
                        Model = _options.Model
                    };
                }

                var content = TryExtractMessageContent(rawBody);
                if (string.IsNullOrWhiteSpace(content))
                {
                    return new AiResponseDto
                    {
                        Success = false,
                        Error = "AI không trả về nội dung hợp lệ.",
                        Model = _options.Model
                    };
                }

                return new AiResponseDto
                {
                    Success = true,
                    Content = content.Trim(),
                    Model = _options.Model
                };
            }
            catch (TaskCanceledException)
            {
                return new AiResponseDto
                {
                    Success = false,
                    Error = "Yêu cầu tới AI bị hết thời gian chờ. Vui lòng thử lại.",
                    Model = _options.Model
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error calling AI gateway.");
                return new AiResponseDto
                {
                    Success = false,
                    Error = $"Không thể gọi AI API: {ex.Message}",
                    Model = _options.Model
                };
            }
        }

        private static string BuildCatalogContext()
        {
            if (SeedData.Products.Count == 0)
            {
                return "Chưa có sản phẩm nào.";
            }

            var categoryMap = SeedData.Categories.ToDictionary(c => c.CategoryId, c => c.CategoryName ?? "Khác");
            var sb = new StringBuilder();
            foreach (var p in SeedData.Products)
            {
                var catName = categoryMap.TryGetValue(p.CategoryId, out var name) ? name : "Khác";
                var desc = string.IsNullOrWhiteSpace(p.Description) ? "Chưa có mô tả" : p.Description;
                sb.AppendLine($"- #{p.ProductId}: {p.ProductName} | Danh mục: {catName} | Giá: ${p.ProductPrice:0.00} | Mô tả: {desc}");
            }
            return sb.ToString();
        }

        private static string? TryExtractMessageContent(string json)
        {
            try
            {
                using var doc = JsonDocument.Parse(json);
                if (doc.RootElement.TryGetProperty("choices", out var choices) &&
                    choices.ValueKind == JsonValueKind.Array &&
                    choices.GetArrayLength() > 0)
                {
                    var first = choices[0];
                    if (first.TryGetProperty("message", out var message) &&
                        message.TryGetProperty("content", out var content))
                    {
                        return content.GetString();
                    }
                }
            }
            catch
            {
                // Ignore JSON parsing errors and fall back to null
            }

            return null;
        }

        private static string? TryExtractErrorMessage(string json)
        {
            try
            {
                using var doc = JsonDocument.Parse(json);
                if (doc.RootElement.TryGetProperty("error", out var error))
                {
                    if (error.ValueKind == JsonValueKind.Object &&
                        error.TryGetProperty("message", out var msg))
                    {
                        return msg.GetString();
                    }
                    if (error.ValueKind == JsonValueKind.String)
                    {
                        return error.GetString();
                    }
                }
            }
            catch
            {
                // Ignore JSON parsing errors
            }

            return null;
        }
    }
}
