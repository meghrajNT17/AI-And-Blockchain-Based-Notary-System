using Microsoft.AspNetCore.Mvc;
using NotaryAPI.Models;
using NotaryAPI.Services;

namespace NotaryAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentController : ControllerBase
    {
        private readonly IDocumentService _documentService;

        public DocumentController(IDocumentService documentService)
        {
            _documentService = documentService;
        }

        [HttpPost("verify")]
        public async Task<ActionResult<DocumentVerificationResponse>> VerifyDocument([FromForm] DocumentVerificationRequest request)
        {
            var result = await _documentService.VerifyDocumentAsync(request.File);
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class ChatbotController : ControllerBase
    {
        private readonly IAIService _aiService;

        public ChatbotController(IAIService aiService)
        {
            _aiService = aiService;
        }

        [HttpPost]
        public async Task<ActionResult<ChatbotResponse>> ProcessMessage([FromBody] ChatbotRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Message))
                    return BadRequest(new ChatbotResponse { Error = "Message is required" });

                var response = await _aiService.GenerateNotaryTemplateAsync(request.Message);
                return Ok(new ChatbotResponse { Response = response });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ChatbotResponse { Error = ex.Message });
            }
        }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class BlockchainController : ControllerBase
    {
        private readonly IBlockchainService _blockchainService;

        public BlockchainController(IBlockchainService blockchainService)
        {
            _blockchainService = blockchainService;
        }

        [HttpPost("notarize")]
        public async Task<ActionResult> NotarizeDocument([FromBody] NotarizeRequest request)
        {
            try
            {
                var transactionHash = await _blockchainService.NotarizeDocumentAsync(
                    request.DocumentHash, request.ExpirationDuration, request.PrivateKey);
                return Ok(new { transactionHash, success = true });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message, success = false });
            }
        }

        [HttpGet("verify/{documentHash}")]
        public async Task<ActionResult> VerifyDocument(string documentHash)
        {
            try
            {
                var isNotarized = await _blockchainService.IsDocumentNotarizedAsync(documentHash);
                return Ok(new { isNotarized, documentHash });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpGet("details/{documentHash}")]
        public async Task<ActionResult> GetDocumentDetails(string documentHash)
        {
            try
            {
                var details = await _blockchainService.GetDocumentDetailsAsync(documentHash);
                return Ok(details);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}