using FXExchangeWebApp;
using FXExchangeWebApp.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Services
builder.Services.AddHttpClient<IExchangeRateProvider, ExternalExchangeRateProvider>(
    client =>
    {
        client.BaseAddress = new Uri("https://api.frankfurter.dev/");
    });
builder.Services.AddScoped<ICurrencyExchangeService, CurrencyExchangeService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
