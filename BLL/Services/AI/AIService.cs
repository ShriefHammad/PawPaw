using Core.Dtos.AI;
using Core.Interfaces;
using Core.Result;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text;
using System.Text.Json;

namespace BLL.Services.AI
{
    public class AIService : IAIService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AIService> _logger;

        private readonly string _analyzeUrl;
        private readonly string _chatUrl;

        public AIService(HttpClient httpClient, IConfiguration configuration, ILogger<AIService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;

            var baseUrl = "https://maghanem-pawpaw-owner-api.hf.space";
            _analyzeUrl = $"{baseUrl}/analyze";
            _chatUrl = $"{baseUrl}/chat";
        }

        public async Task<Service_Result<PetAdviceResponseDto>> GetTextAdviceAsync(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return Service_Result<PetAdviceResponseDto>.Failure("Message cannot be empty.", 400);

            var chatRequest = new ChatRequestDto { message = message };
            var content = new StringContent(JsonSerializer.Serialize(chatRequest), Encoding.UTF8, "application/json");

            try
            {
                var response = await _httpClient.PostAsync(_chatUrl, content);
                var jsonString = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Chat API error: {StatusCode} - {Response}", response.StatusCode, jsonString);
                    return Service_Result<PetAdviceResponseDto>.Failure("AI service returned an error.", (int)response.StatusCode);
                }

                var jsonDoc = JsonDocument.Parse(jsonString);
                var root = jsonDoc.RootElement;
                string reply = null;

                if (root.TryGetProperty("status", out var status) && status.GetString() == "success")
                {
                    if (root.TryGetProperty("data", out var data) && data.TryGetProperty("reply", out var replyElem))
                        reply = replyElem.GetString();
                }

                if (string.IsNullOrWhiteSpace(reply))
                {
                    _logger.LogError("Could not extract 'reply' from chat response: {Response}", jsonString);
                    return Service_Result<PetAdviceResponseDto>.Failure("AI returned an empty response.", 500);
                }

                return Service_Result<PetAdviceResponseDto>.Success(new PetAdviceResponseDto { Advice = reply });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling Chat API");
                return Service_Result<PetAdviceResponseDto>.Failure("Internal error contacting AI service.", 500);
            }
        }

        public async Task<Service_Result<PetAdviceResponseDto>> GetImageAdviceAsync(string? text, IFormFile? photo)
        {
            if (photo == null || photo.Length == 0)
                return Service_Result<PetAdviceResponseDto>.Failure("Photo is required.", 400);

            using var formData = new MultipartFormDataContent();
            using var stream = photo.OpenReadStream();
            var fileContent = new StreamContent(stream);
            fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(photo.ContentType);
            formData.Add(fileContent, "file", photo.FileName);

            if (!string.IsNullOrWhiteSpace(text))
                formData.Add(new StringContent(text), "text");

            try
            {
                var response = await _httpClient.PostAsync(_analyzeUrl, formData);
                var jsonString = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Analyze API error: {StatusCode} - {Response}", response.StatusCode, jsonString);
                    return Service_Result<PetAdviceResponseDto>.Failure("AI service returned an error.", (int)response.StatusCode);
                }

                // Parse JSON and extract ai_recommendation
                var jsonDoc = JsonDocument.Parse(jsonString);
                var root = jsonDoc.RootElement;
                string advice = null;

                if (root.TryGetProperty("status", out var status) && status.GetString() == "success")
                {
                    if (root.TryGetProperty("data", out var data))
                    {
                        if (data.TryGetProperty("ai_recommendation", out var rec))
                            advice = rec.GetString();
                    }
                }

                if (string.IsNullOrWhiteSpace(advice))
                {
                    // If still empty, return the whole JSON as a fallback (for debugging)
                    advice = jsonString;
                }

                return Service_Result<PetAdviceResponseDto>.Success(new PetAdviceResponseDto { Advice = advice });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling Analyze API");
                return Service_Result<PetAdviceResponseDto>.Failure("Internal error contacting AI service.", 500);
            }
        }
    }
}