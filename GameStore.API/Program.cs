using GameStore.API.Dtos;
using GameStore.API.Endpoints;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGameEndpoints();
app.Run();

public partial class Program { }
