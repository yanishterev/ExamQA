using System.Text.Json.Serialization;

namespace Exam.DTO
{
    internal class ApiResponseDTO
    {
        [JsonPropertyName("msg")]
        public string? msg { get; set; }

        [JsonPropertyName("storyId")]
        public string? StoryId { get; set; }
    }
}
