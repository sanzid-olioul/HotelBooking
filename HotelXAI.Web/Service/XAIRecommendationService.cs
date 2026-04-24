using DataAccess.Data;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace HotelXAI.Web.Services
{
    public class XAIRecommendationService
    {
        private readonly ApplicationDbContext _context;
        private readonly HttpClient _httpClient;

        private const string OllamaUrl = "http://27.147.159.197:11434";
        private const string ModelName = "llama3.2";

        public XAIRecommendationService(
            ApplicationDbContext context,
            IHttpClientFactory factory)
        {
            _context = context;
            _httpClient = factory.CreateClient();
            _httpClient.Timeout = TimeSpan.FromMinutes(3);
        }

        public async Task<List<(HotelRoom Room, double Score, ExplanationData Explanation)>> GetRecommendationsAsync(
            string userRequirement)
        {
            var result = new List<(HotelRoom, double, ExplanationData)>();

            var rooms = await _context.HotelRooms
                .Include(r => r.RoomAmenities)
                    .ThenInclude(x => x.HotelAmenity)
                .Include(r => r.RoomServices)
                    .ThenInclude(x => x.HotelService)
                .Where(x => x.IsAvailable)
                .ToListAsync();

            foreach (var room in rooms)
            {
                var roomText = BuildRoomDescription(room);

                var aiResult = await GetMatchFromOllama(userRequirement, roomText);

                if (aiResult.MatchPercentage >= 40)
                {
                    result.Add((
                        room,
                        aiResult.MatchPercentage / 100.0,
                        new ExplanationData
                        {
                            HumanReadableText = aiResult.Explanation,
                            ConfidenceScore = aiResult.MatchPercentage,
                            GeneratedAt = DateTime.Now
                        }));
                }
            }

            return result
            .OrderByDescending(x => x.Item2)
            .Take(20)
            .ToList();
        }

        private async Task<OllamaMatchResult> GetMatchFromOllama(
            string userRequirement,
            string roomDetails)
        {
            var prompt = $@"
You are hotel recommendation AI.

Compare USER REQUIREMENT with HOTEL ROOM.

Return ONLY valid JSON.

Format:
{{
  ""matchPercentage"": 0-100,
  ""explanation"": ""short reason""
}}

USER REQUIREMENT:
{userRequirement}

HOTEL ROOM:
{roomDetails}
";

            var request = new
            {
                model = ModelName,
                prompt = prompt,
                stream = false
            };

            var response = await _httpClient.PostAsJsonAsync(
                $"{OllamaUrl}/api/generate",
                request);

            response.EnsureSuccessStatusCode();

            var raw = await response.Content.ReadAsStringAsync();

            var ollama = JsonSerializer.Deserialize<OllamaResponse>(raw,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            if (ollama == null || string.IsNullOrWhiteSpace(ollama.Response))
                return new OllamaMatchResult();

            try
            {
                var cleanJson = ExtractJson(ollama.Response);

                var finalResult = JsonSerializer.Deserialize<OllamaMatchResult>(
                    cleanJson,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                return finalResult ?? new OllamaMatchResult();
            }
            catch
            {
                return new OllamaMatchResult
                {
                    MatchPercentage = 0,
                    Explanation = "AI parsing failed."
                };
            }
        }

        private string BuildRoomDescription(HotelRoom room)
        {
            var amenities = room.RoomAmenities?
                .Where(x => x.HotelAmenity != null)
                .Select(x => x.HotelAmenity.Name)
                .ToList() ?? new List<string>();

            var services = room.RoomServices?
                .Where(x => x.HotelService != null)
                .Select(x => x.HotelService!.Name)
                .ToList() ?? new List<string>();

            return $@"
Room Name: {room.Name}
Price: {room.MinNightlyRate} - {room.MaxNightlyRate}
Guests: {room.MaxGuestCount}
Adults: {room.MaxAdultCount}
Children: {room.MaxChildCount}
Beds: {room.BedCount}
Floor: {room.FloorNumber}
Room Size: {room.RoomSize}
Rating: {room.CustomerRating}
Description: {room.Description}

Amenities:
{string.Join(", ", amenities)}

Services:
{string.Join(", ", services)}
";
        }

        private string ExtractJson(string text)
        {
            var start = text.IndexOf('{');
            var end = text.LastIndexOf('}');

            if (start >= 0 && end > start)
                return text.Substring(start, end - start + 1);

            return @"{ ""matchPercentage"":0,""explanation"":""No result"" }";
        }
    }

    public class OllamaResponse
    {
        public string Response { get; set; } = "";
    }

    public class OllamaMatchResult
    {
        public double MatchPercentage { get; set; }
        public string Explanation { get; set; } = "";
    }

    public class ExplanationData
    {
        public string? HumanReadableText { get; set; }
        public double ConfidenceScore { get; set; }
        public DateTime GeneratedAt { get; set; }
    }
}