var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSingleton<Infrastructure.Persistence.GameRepository>();
builder.Services.AddScoped<Application.Features.Game.Commands.PlaceDisc.PlaceDiscCommandHandler>();
builder.Services.AddScoped<Application.Features.Game.Queries.GetCurrentTurn.GetCurrentTurnQueryHandler>();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
