using GameStore.API.Dtos;
using System.Net;
using System.Net.Http.Json;

namespace GameStore.API.Tests;

public class GameEndpointsTests : IAsyncLifetime
{
    private readonly HttpClient _httpClient;
    private readonly WebApplicationFactory<Program> _factory;

    public GameEndpointsTests()
    {
        _factory = new WebApplicationFactory<Program>();
        _httpClient = _factory.CreateClient();
    }

    public async Task InitializeAsync()
    {
        await Task.CompletedTask;
    }

    public async Task DisposeAsync()
    {
        _httpClient.Dispose();
        await _factory.DisposeAsync();
    }

    #region GET Tests

    [Fact]
    public async Task GetAllGames_ReturnsOkStatus_WithListOfGames()
    {
        // Act
        var response = await _httpClient.GetAsync("/games");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var games = await response.Content.ReadFromJsonAsync<List<GameDto>>();
        Assert.NotEmpty(games!);
        Assert.True(games.Count >= 3);
    }

    [Fact]
    public async Task GetAllGames_ReturnsGameWithCorrectStructure()
    {
        // Act
        var response = await _httpClient.GetAsync("/games");
        var games = await response.Content.ReadFromJsonAsync<List<GameDto>>();

        // Assert
        Assert.NotNull(games);
        var game = games!.First();
        Assert.IsType<GameDto>(game);
        Assert.NotEmpty(game.Name);
        Assert.NotEmpty(game.Genre);
        Assert.True(game.Price > 0);
    }

    [Fact]
    public async Task GetGameById_WithValidId_ReturnsOkStatus()
    {
        // Act
        var response = await _httpClient.GetAsync("/games/1");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetGameById_WithValidId_ReturnsCorrectGame()
    {
        // Act
        var response = await _httpClient.GetAsync("/games/1");
        var game = await response.Content.ReadFromJsonAsync<GameDto>();

        // Assert
        Assert.NotNull(game);
        Assert.Equal(1, game.Id);
        Assert.NotEmpty(game.Name);
    }

    [Fact]
    public async Task GetGameById_WithInvalidId_ReturnsNotFound()
    {
        // Act
        var response = await _httpClient.GetAsync("/games/999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    #endregion

    #region POST Tests

    [Fact]
    public async Task CreateGame_WithValidData_ReturnsCreatedStatus()
    {
        // Arrange
        var newGame = new CreateGameDto(
            "Elden Ring",
            "Action RPG",
            59.99m,
            new DateOnly(2022, 2, 25)
        );

        // Act
        var response = await _httpClient.PostAsJsonAsync("/games", newGame);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task CreateGame_WithValidData_ReturnsGameWithNewId()
    {
        // Arrange
        var newGame = new CreateGameDto(
            "Dark Souls",
            "Action RPG",
            49.99m,
            new DateOnly(2011, 9, 22)
        );

        // Act
        var response = await _httpClient.PostAsJsonAsync("/games", newGame);
        var createdGame = await response.Content.ReadFromJsonAsync<GameDto>();

        // Assert
        Assert.NotNull(createdGame);
        Assert.True(createdGame.Id > 0);
        Assert.Equal(newGame.Name, createdGame.Name);
        Assert.Equal(newGame.Genre, createdGame.Genre);
    }

    [Fact]
    public async Task CreateGame_WithNullName_ReturnsBadRequest()
    {
        // Arrange
        var newGame = new CreateGameDto(
            null!,
            "Action",
            59.99m,
            new DateOnly(2022, 1, 1)
        );

        // Act
        var response = await _httpClient.PostAsJsonAsync("/games", newGame);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateGame_WithNegativePrice_ReturnsBadRequest()
    {
        // Arrange
        var newGame = new CreateGameDto(
            "Test Game",
            "Action",
            -10m,
            new DateOnly(2022, 1, 1)
        );

        // Act
        var response = await _httpClient.PostAsJsonAsync("/games", newGame);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateGame_WithZeroPrice_ReturnsBadRequest()
    {
        // Arrange
        var newGame = new CreateGameDto(
            "Test Game",
            "Action",
            0m,
            new DateOnly(2022, 1, 1)
        );

        // Act
        var response = await _httpClient.PostAsJsonAsync("/games", newGame);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    #endregion

    #region PUT Tests

    [Fact]
    public async Task UpdateGame_WithValidId_ReturnsOkStatus()
    {
        // Arrange - use a high ID that's unlikely to be deleted during tests
        var updatedGame = new UpdateGameDto(
            "Updated Name",
            "Action",
            39.99m,
            new DateOnly(2023, 1, 1)
        );

        // Act
        var response = await _httpClient.PutAsJsonAsync("/games/2", updatedGame);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task UpdateGame_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        var updatedGame = new UpdateGameDto(
            "Updated Name",
            "Action",
            39.99m,
            new DateOnly(2023, 1, 1)
        );

        // Act
        var response = await _httpClient.PutAsJsonAsync("/games/999", updatedGame);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UpdateGame_WithValidData_UpdatesGameCorrectly()
    {
        // Arrange
        var updatedGame = new UpdateGameDto(
            "Hogwarts Legacy",
            "Action RPG",
            29.99m,
            new DateOnly(2023, 2, 10)
        );

        // Act
        var updateResponse = await _httpClient.PutAsJsonAsync("/games/2", updatedGame);
        var getResponse = await _httpClient.GetAsync("/games/2");
        var retrievedGame = await getResponse.Content.ReadFromJsonAsync<GameDto>();

        // Assert
        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);
        Assert.NotNull(retrievedGame);
        Assert.Equal(updatedGame.Name, retrievedGame!.Name);
        Assert.Equal(updatedGame.Genre, retrievedGame.Genre);
        Assert.Equal(updatedGame.Price, retrievedGame.Price);
    }

    #endregion

    #region DELETE Tests

    [Fact]
    public async Task DeleteGame_WithValidId_ReturnsOkStatus()
    {
        // Act
        var response = await _httpClient.DeleteAsync("/games/1");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task DeleteGame_WithInvalidId_ReturnsNotFound()
    {
        // Act
        var response = await _httpClient.DeleteAsync("/games/999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task DeleteGame_AfterDeleting_GameIsNotFound()
    {
        // Arrange
        var deleteResponse = await _httpClient.DeleteAsync("/games/3");

        // Act
        var getResponse = await _httpClient.GetAsync("/games/3");

        // Assert
        Assert.Equal(HttpStatusCode.OK, deleteResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    #endregion
}
