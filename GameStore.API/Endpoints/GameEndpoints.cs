

using GameStore.API.Dtos;

namespace GameStore.API.Endpoints;

public static class GameEndpoints
{
    private static readonly List<GameDto> games = [
        new (1, "The Legend of Zelda: Breath of the Wild", "Action-Adventure", 59.99m, new DateOnly(2017, 3, 3)),
        new (2, "God of War", "Action-Adventure", 49.99m, new DateOnly(2018, 4, 20)),
        new (3, "Red Dead Redemption 2", "Action-Adventure", 39.99m, new DateOnly(2018, 10, 26)),
    ];

    public static void MapGameEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/games").WithTags("Games");
        group.MapGet("/", () => games);


// GET /games/{id}
group.MapGet("/{id}", (int id) => games.FirstOrDefault(g => g.Id == id) is GameDto game ? Results.Ok(game) : Results.NotFound());

// POST /games
group.MapPost("/", (CreateGameDto newGame) =>
{
    if (string.IsNullOrWhiteSpace(newGame.Name) || string.IsNullOrWhiteSpace(newGame.Genre) || newGame.Price <= 0)
    {
        return Results.BadRequest("Invalid game data.");
    }
    int newId = games.Max(g => g.Id) + 1;
    GameDto gameToAdd = new (newId, newGame.Name, newGame.Genre, newGame.Price, newGame.ReleaseDate);
    games.Add(gameToAdd);
    return Results.Created($"/games/{newId}", gameToAdd);
});
// PUT /games/{id}
group.MapPut("/{id}", (int id, UpdateGameDto updatedGame) =>
{
    GameDto? existingGame = games.FirstOrDefault(g => g.Id == id);
    if (existingGame is null)    {
        return Results.NotFound();
    }
    games.Remove(existingGame);
    games.Add(new (id, updatedGame.Name, updatedGame.Genre, updatedGame.Price, updatedGame.ReleaseDate));
    return Results.Ok();
});

// DELETE /games/{id}
group.MapDelete("/{id}", (int id) =>
{
    GameDto? existingGame = games.FirstOrDefault(g => g.Id == id);
    if (existingGame is null)    {
        return Results.NotFound();
    }
    games.Remove(existingGame);
    return Results.Ok();
});
}   }
