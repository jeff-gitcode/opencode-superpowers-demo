using System.Text.Json;
using WeatherApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(opts => opts.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase);

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var useLiveData = builder.Configuration.GetValue<bool>("Weather:UseLiveData");
if (useLiveData)
{
    builder.Services.AddHttpClient();
    builder.Services.AddScoped<IWeatherService, OpenMeteoWeatherService>();
}
else
{
    builder.Services.AddScoped<IWeatherService, MockWeatherService>();
}

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
