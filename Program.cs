using ExchangeRateApi.Configurations;
using ExchangeRateApi.Interfaces;
using ExchangeRateApi.Clients;
using ExchangeRateApi.Services;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpClient<IExchangeClient, ExchangeClient>(client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["ExchangeApi:BaseUrl"]!
    );
});

builder.Services.Configure<ExchangeApiOptions>(
    builder.Configuration.GetSection("ExchangeApi"));
builder.Services.AddScoped<IExchangeService, ExchangeService>();
builder.Services.AddControllers();

var app = builder.Build();

app.MapControllers();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.Run();

