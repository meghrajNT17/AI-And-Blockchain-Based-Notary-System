using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using NotaryAPI.Models;
using System.Text.RegularExpressions;

namespace NotaryAPI.Services
{
    public interface IDocumentService
    {
        Task<DocumentVerificationResponse> VerifyDocumentAsync(IFormFile file);
    }

    public interface IAIService
    {
        Task<string> GenerateNotaryTemplateAsync(string userInput);
    }

    public interface IBlockchainService
    {
        Task<string> NotarizeDocumentAsync(string documentHash, int expirationDuration, string privateKey);
        Task<bool> IsDocumentNotarizedAsync(string documentHash);
        Task<object> GetDocumentDetailsAsync(string documentHash);
    }

    public class DocumentService : IDocumentService
    {
        private readonly ILogger<DocumentService> _logger;

        public DocumentService(ILogger<DocumentService> logger)
        {
            _logger = logger;
        }

        public async Task<DocumentVerificationResponse> VerifyDocumentAsync(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return new DocumentVerificationResponse { Success = false, Error = "No file uploaded" };

                if (!Path.GetExtension(file.FileName).Equals(".docx", StringComparison.OrdinalIgnoreCase))
                    return new DocumentVerificationResponse { Success = false, Error = "Only .docx files are allowed" };

                var timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                var fileName = $"{timestamp}-{file.FileName}";
                var uploadsDir = Path.Combine(Directory.GetCurrentDirectory(), "uploads");
                Directory.CreateDirectory(uploadsDir);
                var filePath = Path.Combine(uploadsDir, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                var documentContent = await ReadWordDocumentAsync(filePath);
                var verificationResult = await VerifyDocumentContent(documentContent);
                File.Delete(filePath);

                return new DocumentVerificationResponse
                {
                    Success = verificationResult.Verified,
                    FileName = file.FileName,
                    UploadDate = DateTime.Now.ToString("yyyy-MM-dd"),
                    UploadTime = DateTime.Now.ToString("HH:mm:ss"),
                    Status = verificationResult.Verified ? "Verified" : "Rejected",
                    Details = verificationResult.Details,
                    Message = verificationResult.Message
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing document");
                return new DocumentVerificationResponse { Success = false, Error = ex.Message };
            }
        }

        private async Task<string> ReadWordDocumentAsync(string filePath)
        {
            using var document = WordprocessingDocument.Open(filePath, false);
            var body = document.MainDocumentPart?.Document?.Body;
            return body?.InnerText ?? string.Empty;
        }

        private async Task<(bool Verified, string Message, DocumentDetails Details)> VerifyDocumentContent(string documentContent)
        {
            var analysis = await CheckDocumentCharacteristics(documentContent);
            var hasCriticalErrors = analysis.CriticalErrors?.Any() == true;

            if (hasCriticalErrors)
            {
                return (false, "Document rejected: Critical issues detected", new DocumentDetails
                {
                    CriticalErrors = analysis.CriticalErrors,
                    NotaryStatus = analysis.NotaryValidation
                });
            }

            var warnings = new List<string>();
            if (analysis.SpellingErrors?.Any() == true) warnings.Add("Potential spelling issues found");
            if (analysis.FormatErrors?.Any() == true) warnings.Add("Minor format issues detected");

            return (true, warnings.Any() ? "Document verified with warnings" : "Document verified successfully", 
                new DocumentDetails { Warnings = warnings.Any() ? warnings : null, DocumentAnalysis = analysis });
        }

        private async Task<DocumentAnalysis> CheckDocumentCharacteristics(string text)
        {
            return new DocumentAnalysis
            {
                SpellingErrors = DetectSpellingErrors(text),
                FormatErrors = DetectFormatErrors(text),
                CriticalErrors = DetectCriticalErrors(text),
                NotaryValidation = ValidateNotaryElements(text)
            };
        }

        private List<string> DetectSpellingErrors(string text)
        {
            var legalTerms = new HashSet<string> { "hereby", "whereas", "notary", "jurisdiction", "affidavit" };
            var words = text.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            var errors = new List<string>();

            foreach (var word in words)
            {
                var cleanWord = Regex.Replace(word, @"[^a-zA-Z]", "");
                if (cleanWord.Length < 5 || legalTerms.Contains(cleanWord.ToLower())) continue;
                if (Regex.IsMatch(cleanWord, @"[aeiou]{4,}|[bcdfghjklmnpqrstvwxyz]{5,}"))
                    errors.Add(word);
            }
            return errors;
        }

        private List<string> DetectFormatErrors(string text)
        {
            var errors = new List<string>();
            var dateMatches = Regex.Matches(text, @"\b\d{1,2}\/\d{1,2}\/(?:\d{2}|\d{3}|\d{5})\b");
            errors.AddRange(dateMatches.Cast<Match>().Select(m => m.Value));
            return errors;
        }

        private List<string> DetectCriticalErrors(string text)
        {
            var errors = new List<string>();
            if (Regex.IsMatch(text, @"notary.*(?:completely missing|entirely absent)", RegexOptions.IgnoreCase))
                errors.Add("Missing notary");
            return errors;
        }

        private NotaryValidation ValidateNotaryElements(string text)
        {
            var checks = new NotaryChecks
            {
                HasNotarySignature = Regex.IsMatch(text, @"notary|signature", RegexOptions.IgnoreCase),
                HasNotarySeal = Regex.IsMatch(text, @"seal|stamp", RegexOptions.IgnoreCase),
                HasProperDate = Regex.IsMatch(text, @"\d{1,2}[-\/]\d{1,2}[-\/]\d{2,4}", RegexOptions.IgnoreCase),
                HasWitnesses = Regex.IsMatch(text, @"witness|attestation", RegexOptions.IgnoreCase)
            };

            return new NotaryValidation
            {
                IsValid = checks.HasNotarySignature || checks.HasNotarySeal,
                Checks = checks
            };
        }
    }

    public class AIService : IAIService
    {
        private readonly ILogger<AIService> _logger;
        private readonly IConfiguration _configuration;

        public AIService(ILogger<AIService> logger, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
        }

        public async Task<string> GenerateNotaryTemplateAsync(string userInput)
        {
            try
            {
                var apiKey = _configuration["GoogleAI:ApiKey"] ?? "AIzaSyDJC9ud_712OLT-MhiUCcQuPDHzsSixdwE";
                var prompt = $"Create a notary document template based on: {userInput}. Include standard notary elements.";

                using var httpClient = new HttpClient();
                var requestBody = new
                {
                    contents = new[] { new { role = "user", parts = new[] { new { text = prompt } } } },
                    generationConfig = new { temperature = 0.7, maxOutputTokens = 8192 }
                };

                var json = System.Text.Json.JsonSerializer.Serialize(requestBody);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                var response = await httpClient.PostAsync(
                    $"https://generativelanguage.googleapis.com/v1beta/models/gemini-1.5-pro:generateContent?key={apiKey}",
                    content);

                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var jsonDoc = System.Text.Json.JsonDocument.Parse(responseContent);
                    
                    if (jsonDoc.RootElement.TryGetProperty("candidates", out var candidates) &&
                        candidates.GetArrayLength() > 0)
                    {
                        var firstCandidate = candidates[0];
                        if (firstCandidate.TryGetProperty("content", out var contentProp) &&
                            contentProp.TryGetProperty("parts", out var parts) &&
                            parts.GetArrayLength() > 0)
                        {
                            var firstPart = parts[0];
                            if (firstPart.TryGetProperty("text", out var textProp))
                                return textProp.GetString() ?? "Unable to generate template";
                        }
                    }
                }

                throw new Exception($"API call failed with status: {response.StatusCode}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating template");
                throw new Exception($"Error generating template: {ex.Message}");
            }
        }
    }

    public class BlockchainService : IBlockchainService
    {
        private readonly ILogger<BlockchainService> _logger;

        public BlockchainService(ILogger<BlockchainService> logger)
        {
            _logger = logger;
        }

        public async Task<string> NotarizeDocumentAsync(string documentHash, int expirationDuration, string privateKey)
        {
            // Placeholder - actual blockchain integration would go here
            _logger.LogInformation($"Notarizing document: {documentHash}");
            return "0x" + Guid.NewGuid().ToString("N");
        }

        public async Task<bool> IsDocumentNotarizedAsync(string documentHash)
        {
            // Placeholder - actual blockchain check would go here
            return await Task.FromResult(true);
        }

        public async Task<object> GetDocumentDetailsAsync(string documentHash)
        {
            // Placeholder - actual blockchain query would go here
            return await Task.FromResult(new { notary = "0x123", notarizationTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds() });
        }
    }
}