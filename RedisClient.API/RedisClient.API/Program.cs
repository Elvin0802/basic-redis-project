using RedisClient.API;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// add open api
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// add redis instance
builder.Services.AddStackExchangeRedisCache(options =>
{
	options.Configuration = builder.Configuration["Redis:ConnectionString"];
	options.InstanceName =  builder.Configuration["Redis:InstanceName"];
});

builder.Services.AddSingleton<ProductService>();

var app = builder.Build();

// connect scalar
if (app.Environment.IsDevelopment())
{
	app.MapSwagger("/openapi/{documentName}.json");
	app.MapScalarApiReference();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
