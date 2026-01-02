namespace NotaryAPI.Models
{
    public class DocumentVerificationRequest
    {
        public IFormFile File { get; set; } = null!;
    }

    public class DocumentVerificationResponse
    {
        public bool Success { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string UploadDate { get; set; } = string.Empty;
        public string UploadTime { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DocumentDetails? Details { get; set; }
        public string? Error { get; set; }
    }

    public class DocumentDetails
    {
        public List<string>? Warnings { get; set; }
        public DocumentAnalysis? DocumentAnalysis { get; set; }
        public List<string>? CriticalErrors { get; set; }
        public NotaryValidation? NotaryStatus { get; set; }
    }

    public class DocumentAnalysis
    {
        public List<string>? SpellingErrors { get; set; }
        public List<string>? FormatErrors { get; set; }
        public List<string>? CriticalErrors { get; set; }
        public NotaryValidation? NotaryValidation { get; set; }
    }

    public class NotaryValidation
    {
        public bool IsValid { get; set; }
        public NotaryChecks? Checks { get; set; }
    }

    public class NotaryChecks
    {
        public bool HasNotarySignature { get; set; }
        public bool HasNotarySeal { get; set; }
        public bool HasProperDate { get; set; }
        public bool HasWitnesses { get; set; }
    }

    public class ChatbotRequest
    {
        public string Message { get; set; } = string.Empty;
    }

    public class ChatbotResponse
    {
        public string Response { get; set; } = string.Empty;
        public string? Error { get; set; }
    }

    public class NotarizeRequest
    {
        public string DocumentHash { get; set; } = string.Empty;
        public int ExpirationDuration { get; set; }
        public string PrivateKey { get; set; } = string.Empty;
    }
}