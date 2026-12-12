var builder = WebApplication.CreateBuilder(args);
builder.Services.Configure<CVSite.Service.GitHubIntegrationOptions>(builder.Configuration);
builder.Services.AddMemoryCache();
builder.Services.AddScoped<CVSite.Service.IGitHubService, CVSite.Service.GitHubService>();
builder.Services.Decorate<CVSite.Service.IGitHubService, CVSite.Service.CachedGitHubService>();
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
