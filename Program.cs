using Elastic.Clients.Elasticsearch;
using Elastic.Transport;
using ElasticSearch.Services;
using Microsoft.OpenApi;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
//// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi();

builder.Services.AddSingleton(provider =>
{
    var config = builder.Configuration;

    var settings =
        new ElasticsearchClientSettings(
            new Uri(config["ElasticSearch:Url"]!))
        .Authentication(
            new BasicAuthentication(
                config["ElasticSearch:Username"]!,
                config["ElasticSearch:Password"]!));
    // Use client settings that match server compatibility (package downgraded to 8.x)
    return new ElasticsearchClient(settings);
});
builder.Services.AddScoped<EmployeeService>();
// Swagger
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Employee Elastic Search API",
        Version = "v1",
        Description = "CRUD operations using .NET 8 and Elasticsearch"
    });
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    //app.MapOpenApi();

    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Employee Elastic Search API V1");
        options.RoutePrefix = string.Empty; // Open Swagger at root URL
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
