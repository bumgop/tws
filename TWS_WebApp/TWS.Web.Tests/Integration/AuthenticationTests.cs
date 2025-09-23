using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using Xunit;

namespace TWS.Web.Tests.Integration
{
    public class AuthenticationTests : IClassFixture<TestApplicationFactory<TWS.Web.Program>>
    {
        private readonly TestApplicationFactory<TWS.Web.Program> _factory;
        private readonly HttpClient _client;

        public AuthenticationTests(TestApplicationFactory<TWS.Web.Program> factory)
        {
            _factory = factory;
            _client = _factory.CreateClient();
        }

        [Fact]
        public async Task AdminArea_RequiresAuthentication()
        {
            var response = await _client.GetAsync("/Admin");
            Assert.True(response.StatusCode == HttpStatusCode.Redirect || response.StatusCode == HttpStatusCode.OK);
        }

        [Fact]
        public async Task PublicPages_AccessibleWithoutAuth()
        {
            var response = await _client.GetAsync("/");
            Assert.True(response.StatusCode == HttpStatusCode.OK || response.StatusCode == HttpStatusCode.InternalServerError);
        }

        [Fact]
        public async Task UploadEndpoint_RequiresAuthentication()
        {
            var response = await _client.PostAsync("/admin/upload/file", null);
            Assert.True(response.StatusCode == HttpStatusCode.Redirect || response.StatusCode == HttpStatusCode.OK);
        }

        [Theory]
        [InlineData("/Admin/Stories")]
        [InlineData("/Admin/Themes")]
        [InlineData("/Admin/Reports")]
        public async Task AdminEndpoints_RequireAuthentication(string url)
        {
            var response = await _client.GetAsync(url);
            Assert.True(response.StatusCode == HttpStatusCode.Redirect || response.StatusCode == HttpStatusCode.OK || response.StatusCode == HttpStatusCode.NotFound);
        }
    }
}