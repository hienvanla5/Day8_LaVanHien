using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using ProductCategoryMVC.Data;
using ProductCategoryMVC.Models;
using ProductCategoryMVC.Services;

namespace ProductCategoryMVC.Controllers
{
    public class AiController : Controller
    {
        private readonly IAiService _aiService;
        private readonly AiGatewayOptions _options;

        public AiController(IAiService aiService, IOptions<AiGatewayOptions> options)
        {
            _aiService = aiService;
            _options = options.Value;
        }

        // GET: /Ai
        public IActionResult Index()
        {
            ViewBag.ModelName = _options.Model;
            ViewBag.Categories = SeedData.Categories;
            ViewBag.Products = SeedData.Products;
            return View();
        }

        // POST: /Ai/Chat
        [HttpPost]
        public async Task<IActionResult> Chat([FromBody] ChatRequestDto? request, CancellationToken cancellationToken)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Message))
            {
                return BadRequest(new AiResponseDto
                {
                    Success = false,
                    Error = "Vui lòng nhập nội dung tin nhắn.",
                    Model = _options.Model
                });
            }

            var result = await _aiService.ChatAsync(request.Message, request.History, cancellationToken);
            if (!result.Success)
            {
                return StatusCode(StatusCodes.Status502BadGateway, result);
            }

            return Ok(result);
        }

        // POST: /Ai/SuggestDescription
        [HttpPost]
        public async Task<IActionResult> SuggestDescription(
            [FromBody] ProductDescriptionRequestDto? request,
            CancellationToken cancellationToken)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.ProductName))
            {
                return BadRequest(new AiResponseDto
                {
                    Success = false,
                    Error = "Vui lòng nhập tên sản phẩm.",
                    Model = _options.Model
                });
            }

            var result = await _aiService.SuggestProductDescriptionAsync(request, cancellationToken);
            if (!result.Success)
            {
                return StatusCode(StatusCodes.Status502BadGateway, result);
            }

            return Ok(result);
        }
    }
}
