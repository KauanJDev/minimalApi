using minimalApi.Domain.DTOs;
using System.Net;
using System.Net.Http.Json;
using minimalApi.Domain.ModelViews;
using minimalApi.Domain.DTOs;
using minimalApi.Domain.ModelViews;
using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class AdminRequestsTests
{
    private static IntegrationTestWebAppFactory _factory = default!;
    private HttpClient _client = default!;

    [ClassInitialize]
    public static void ClassInit(TestContext testContext)
    {
        _factory = new IntegrationTestWebAppFactory();
    }

    [TestInitialize]
    public void TestInit()
    {
        _client = _factory.CreateClient();
    }

    [TestMethod]
    public async Task Login_WithValidCredentials_ReturnsOkAndToken()
    {
        // Arrange
        var loginDto = new LoginDTO
        {
            Email = "admin@gmail.com",
            Password = "123456"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/login", loginDto);

        // Assert
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

        var loggedInAdmin = await response.Content.ReadFromJsonAsync<AdminLogged>();

        Assert.IsNotNull(loggedInAdmin);
        Assert.IsFalse(string.IsNullOrEmpty(loggedInAdmin.Email));
        Assert.IsFalse(string.IsNullOrEmpty(loggedInAdmin.Perfil));
        Assert.IsFalse(string.IsNullOrEmpty(loggedInAdmin.Token));

        System.Diagnostics.Debug.WriteLine($"Token Gerado: {loggedInAdmin.Token}");
    }

    [ClassCleanup]
    public static void ClassCleanup()
    {
        _factory.Dispose();
    }
}
