using Xunit;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net.Http;
using System.Threading.Tasks;

namespace AuthX.Tests
{
    public class AuthFlowTests : IClassFixture<WebApplicationFactory<AuthX.Api.Program>>
    {
        private readonly HttpClient _client;

        public AuthFlowTests(WebApplicationFactory<AuthX.Api.Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Register_And_Login_Succeeds()
        {
            var register = new { Email = "testuser@example.com", Password = "Test123!" };
            var response = await _client.PostAsJsonAsync("/api/account/register", register);
            response.EnsureSuccessStatusCode();

            var login = new { Email = "testuser@example.com", Password = "Test123!" };
            var loginResponse = await _client.PostAsJsonAsync("/api/account/login", login);
            loginResponse.EnsureSuccessStatusCode();
        }
    }
}
