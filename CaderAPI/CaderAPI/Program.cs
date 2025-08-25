using CaderAPI.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Register DbHelper as DI service
builder.Services.AddSingleton<DbHelper>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseAuthorization();

app.MapControllers();

app.Run();
