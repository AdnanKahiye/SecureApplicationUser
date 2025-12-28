namespace SecureApplicationUser.Tests
{
    public class SecurityTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public SecurityTests(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Login_ShouldReject_SQLInjectionLikeEmail()
        {
            var res = await _client.PostAsJsonAsync("/api/auth/login", new
            {
                email = "' OR 1=1 --",
                password = "anything"
            });

            Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
        }

        [Fact]
        public async Task AdminEndpoint_ShouldRequireAuth()
        {
            var res = await _client.GetAsync("/api/secrets/all");
            Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
        }
    }
