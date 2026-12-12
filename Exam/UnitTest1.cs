using Exam.DTO;
using RestSharp;
using RestSharp.Authenticators;
using System.Net;

namespace Exam
{
    [TestFixture]
    [NonParallelizable]
    public class Tests
    {
        private const string BaseUrl = "http://144.91.123.158:100";
        private const string Username = "yani007";
        private const string Password = "yani007";
        private static RestClient? client;
        public static string? StoryId { get; private set; }

        [OneTimeSetUp]
        public async Task Authenticate()
        {
            var accessToken = Environment.GetEnvironmentVariable("STORYSPOIL_ACCESS_TOKEN");
            if (string.IsNullOrWhiteSpace(accessToken))
            {
                var loginClient = new RestClient(BaseUrl);
                var loginRequest = new RestRequest("/api/User/Authentication", Method.Post);
                loginRequest.AddJsonBody(new
                {
                    username = Username,
                    password = Password,
                });

                RestResponse<AuthenticationDTO> loginResponse =
                    await loginClient.ExecuteAsync<AuthenticationDTO>(loginRequest);
                loginClient.Dispose();

                Assert.That(loginResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK),
                    $"Authentication failed. Response: {loginResponse.Content}");
                accessToken = loginResponse.Data?.AccessToken ??
                              loginResponse.Data?.AccessTokenCorrectlySpelled;
            }

            if (string.IsNullOrWhiteSpace(accessToken))
            {
                throw new InvalidOperationException(
                    "Authentication did not produce a valid access token.");
            }

            client = new RestClient(new RestClientOptions(BaseUrl)
            {
                Authenticator = new JwtAuthenticator(accessToken)
            });
        }

        [OneTimeTearDown]
        public void DisposeClient()
        {
            client?.Dispose();
        }

        [Test, Order(1)]
        public async Task CreateStory_ReturnsCreatedAndStoryId()
        {
            var request = new RestRequest("/api/Story/Create", Method.Post);
            request.AddJsonBody(new StoryDTO
            {
                Title = "Test story",
                Description = "A story created by the automated test.",
                Url = "https://example.com/story.png"
            });

            RestResponse<ApiResponseDTO> response = await client!.ExecuteAsync<ApiResponseDTO>(request);

            Assert.Multiple(() =>
            {
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created),
                    $"Response status was {response.StatusCode}. Content: {response.Content}");
                Assert.That(response.Data?.StoryId, Is.Not.Null.And.Not.Empty);
                Assert.That(response.Data?.msg, Is.EqualTo("Successfully created!"));
            });

            StoryId = response.Data!.StoryId;
        }

        [Test, Order(2)]
        public async Task EditCreatedStory_ReturnsOk()
        {
            Assert.That(StoryId, Is.Not.Null.And.Not.Empty, "CreateStory must run first.");

            var request = new RestRequest($"/api/Story/Edit/{StoryId}", Method.Put);
            request.AddJsonBody(new StoryDTO
            {
                Title = "Edited test story",
                Description = "An updated story from the automated test.",
                Url = "https://example.com/story.png"
            });

            RestResponse<ApiResponseDTO> response = await client!.ExecuteAsync<ApiResponseDTO>(request);

            Assert.Multiple(() =>
            {
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
                Assert.That(response.Data?.msg, Is.EqualTo("Successfully edited"));
            });
        }

        [Test, Order(3)]
        public async Task GetAllStories_ReturnsNonEmptyArray()
        {
            var request = new RestRequest("/api/Story/All", Method.Get);

            RestResponse<List<StoryDTO>> response = await client!.ExecuteAsync<List<StoryDTO>>(request);

            Assert.Multiple(() =>
            {
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
                Assert.That(response.Data, Is.Not.Null.And.Not.Empty);
            });
        }

        [Test, Order(4)]
        public async Task DeleteCreatedStory_ReturnsOk()
        {
            Assert.That(StoryId, Is.Not.Null.And.Not.Empty, "CreateStory must run first.");

            var request = new RestRequest($"/api/Story/Delete/{StoryId}", Method.Delete);
            RestResponse<ApiResponseDTO> response = await client!.ExecuteAsync<ApiResponseDTO>(request);

            Assert.Multiple(() =>
            {
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
                Assert.That(response.Data?.msg, Is.EqualTo("Deleted successfully!"));
            });
        }

        [Test, Order(5)]
        public async Task CreateStoryWithoutRequiredFields_ReturnsBadRequest()
        {
            var request = new RestRequest("/api/Story/Create", Method.Post);
            request.AddJsonBody(new StoryDTO());

            RestResponse<ApiResponseDTO> response = await client!.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test, Order(6)]
        public async Task EditNonExistingStory_ReturnsNotFound()
        {
            var request = new RestRequest("/api/Story/Edit/non-existing-story-id", Method.Put);
            request.AddJsonBody(new StoryDTO
            {
                Title = "Non-existing story",
                Description = "This story does not exist.",
                Url = "https://example.com/story.png"
            });

            RestResponse<ApiResponseDTO> response = await client!.ExecuteAsync<ApiResponseDTO>(request);

            Assert.Multiple(() =>
            {
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
                Assert.That(response.Data?.msg, Is.Not.Null.And.Contains("No spoilers"));
            });
        }

        [Test, Order(7)]
        public async Task DeleteNonExistingStory_ReturnsBadRequest()
        {
            var request = new RestRequest("/api/Story/Delete/non-existing-story-id", Method.Delete);
            RestResponse<ApiResponseDTO> response = await client!.ExecuteAsync<ApiResponseDTO>(request);

            Assert.Multiple(() =>
            {
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
                Assert.That(response.Data?.msg, Is.EqualTo("Unable to delete this story spoiler!"));
            });
        }
    }
}
