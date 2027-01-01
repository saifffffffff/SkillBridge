using System.Text.Json.Serialization;
using SkillBridge.Api;
using SkillBridge.Api.Filters;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(options =>
{
    options.Filters.Add<ValidateRequestFilter>();
})
.AddJsonOptions(options =>
{
    // Enums are sent as names ("Approved"), not numbers.
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.AddRepositories(builder.Configuration);
builder.Services.AddAuthenticationFeature(builder.Configuration);
builder.Services.AddFeatureServices();

var app = builder.Build();

app.UseFileServer(); // the pages in wwwroot

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
