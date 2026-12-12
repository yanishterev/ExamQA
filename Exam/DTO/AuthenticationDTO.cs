using System.Text.Json.Serialization;

namespace Exam.DTO
{
    internal class AuthenticationDTO
    {
        [JsonPropertyName("accesToken")]
        public string? AccessToken { get; set; }

        [JsonPropertyName("accessToken")]
        public string? AccessTokenCorrectlySpelled { get; set; }
    }
}
